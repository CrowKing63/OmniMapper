#include "bluetooth_input.h"
#include "esp_err.h"
#include "esp_log.h"
#include "esp_netif.h"
#include "esp_wifi.h"
#include "hid_capture.h"
#include "network_transport.h"
#include "nvs_flash.h"
#include "om_config.h"

static const char *TAG = "om_app";

static esp_err_t app_init_nvs(void)
{
    esp_err_t err = nvs_flash_init();
    if (err == ESP_ERR_NVS_NO_FREE_PAGES || err == ESP_ERR_NVS_NEW_VERSION_FOUND) {
        ESP_ERROR_CHECK(nvs_flash_erase());
        err = nvs_flash_init();
    }
    return err;
}

static esp_err_t app_init_wifi_stack(void)
{
    ESP_ERROR_CHECK(esp_netif_init());
    ESP_ERROR_CHECK(esp_event_loop_create_default());

    wifi_init_config_t init_config = WIFI_INIT_CONFIG_DEFAULT();
    ESP_ERROR_CHECK(esp_wifi_init(&init_config));

    /*
     * TODO(wifi): create station/AP setup flows after provisioning UX is built.
     * Current skeleton initializes the Wi-Fi driver only, so ESP-IDF link and
     * component dependencies are validated before hardware-specific work begins.
     */
    ESP_LOGI(TAG, "Wi-Fi stack initialized; connection flow is a TODO stub");
    return ESP_OK;
}

void app_main(void)
{
    ESP_ERROR_CHECK(app_init_nvs());

    om_device_config_t config;
    esp_err_t config_err = om_config_load(&config);
    if (config_err == ESP_ERR_NOT_FOUND) {
        ESP_LOGW(TAG, "No saved config found; using development defaults");
        om_config_set_defaults(&config);
    } else {
        ESP_ERROR_CHECK(config_err);
    }

    ESP_ERROR_CHECK(app_init_wifi_stack());
    ESP_ERROR_CHECK(om_hid_capture_init());
    ESP_ERROR_CHECK(om_bluetooth_input_init());
    ESP_ERROR_CHECK(om_network_transport_start(&config));
}
