#pragma once

#include <stdint.h>

#include "esp_err.h"

#ifdef __cplusplus
extern "C" {
#endif

#define OM_CONFIG_WIFI_SSID_MAX_LEN 32
#define OM_CONFIG_WIFI_PASSWORD_MAX_LEN 64
#define OM_CONFIG_PC_HOST_MAX_LEN 64
#define OM_CONFIG_DEFAULT_UDP_PORT 40000u
#define OM_CONFIG_DEFAULT_DEVICE_ID 1u

typedef struct {
    char wifi_ssid[OM_CONFIG_WIFI_SSID_MAX_LEN + 1];
    char wifi_password[OM_CONFIG_WIFI_PASSWORD_MAX_LEN + 1];
    char pc_host[OM_CONFIG_PC_HOST_MAX_LEN + 1];
    uint16_t udp_port;
    uint32_t device_id;
} om_device_config_t;

void om_config_set_defaults(om_device_config_t *config);
esp_err_t om_config_load(om_device_config_t *config);
esp_err_t om_config_save(const om_device_config_t *config);

#ifdef __cplusplus
}
#endif
