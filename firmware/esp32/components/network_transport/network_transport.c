#include "network_transport.h"

#include <inttypes.h>
#include <stdio.h>
#include <string.h>

#include "esp_log.h"
#include "esp_timer.h"
#include "freertos/FreeRTOS.h"
#include "freertos/task.h"
#include "lwip/netdb.h"
#include "lwip/sockets.h"

#define OM_UDP_TASK_STACK_SIZE 4096
#define OM_UDP_TASK_PRIORITY 5
#define OM_UDP_SEND_INTERVAL_MS 20

static const char *TAG = "om_udp";

static om_device_config_t s_config;
static om_normalized_input_t s_latest_input = {
    .input_kind = OM_INPUT_KIND_ABSOLUTE_AXIS,
};
static uint32_t s_sequence;
static TaskHandle_t s_udp_task_handle;

void om_network_transport_update_input(const om_normalized_input_t *input)
{
    if (input == NULL) {
        return;
    }

    /*
     * TODO(concurrency): guard this state with a spinlock or queue once the
     * Bluetooth capture task updates it from another core/task.
     */
    s_latest_input = *input;
}

static void om_udp_sender_task(void *arg)
{
    (void)arg;

    uint8_t packet[OM_PROTOCOL_FRAME_SIZE];

    while (true) {
        /*
         * TODO(wifi): wait for a real Wi-Fi connected event before opening the
         * socket. The current task logs and sleeps until provisioning/networking
         * are implemented.
         */
        ESP_LOGI(TAG, "UDP sender stub active; target=%s:%u device_id=%" PRIu32,
            s_config.pc_host,
            (unsigned)s_config.udp_port,
            s_config.device_id);

        struct addrinfo hints = {
            .ai_family = AF_INET,
            .ai_socktype = SOCK_DGRAM,
        };
        struct addrinfo *resolved = NULL;
        char port_text[8];
        snprintf(port_text, sizeof(port_text), "%u", (unsigned)s_config.udp_port);

        int gai_err = getaddrinfo(s_config.pc_host, port_text, &hints, &resolved);
        if (gai_err != 0 || resolved == NULL) {
            ESP_LOGW(TAG, "PC host is not resolvable yet: %s", s_config.pc_host);
            vTaskDelay(pdMS_TO_TICKS(1000));
            continue;
        }

        int sock = socket(resolved->ai_family, resolved->ai_socktype, resolved->ai_protocol);
        if (sock < 0) {
            ESP_LOGW(TAG, "Failed to create UDP socket");
            freeaddrinfo(resolved);
            vTaskDelay(pdMS_TO_TICKS(1000));
            continue;
        }

        while (true) {
            om_udp_frame_t frame;
            om_normalized_input_t snapshot = s_latest_input;
            snapshot.flags |= OM_FRAME_FLAG_WIFI_CONNECTED;

            om_protocol_make_frame(
                &frame,
                s_config.device_id,
                s_sequence++,
                (uint32_t)(esp_timer_get_time() / 1000),
                OM_MESSAGE_TYPE_STATUS,
                &snapshot);

            if (om_protocol_pack(&frame, packet, sizeof(packet)) == ESP_OK) {
                int sent = sendto(sock, packet, sizeof(packet), 0, resolved->ai_addr, resolved->ai_addrlen);
                if (sent < 0) {
                    ESP_LOGW(TAG, "UDP send failed; socket will be reopened");
                    break;
                }
            }

            vTaskDelay(pdMS_TO_TICKS(OM_UDP_SEND_INTERVAL_MS));
        }

        closesocket(sock);
        freeaddrinfo(resolved);
        vTaskDelay(pdMS_TO_TICKS(1000));
    }
}

esp_err_t om_network_transport_start(const om_device_config_t *config)
{
    if (config == NULL) {
        return ESP_ERR_INVALID_ARG;
    }
    if (s_udp_task_handle != NULL) {
        return ESP_ERR_INVALID_STATE;
    }

    s_config = *config;

    BaseType_t created = xTaskCreate(
        om_udp_sender_task,
        "om_udp_sender",
        OM_UDP_TASK_STACK_SIZE,
        NULL,
        OM_UDP_TASK_PRIORITY,
        &s_udp_task_handle);

    return created == pdPASS ? ESP_OK : ESP_ERR_NO_MEM;
}
