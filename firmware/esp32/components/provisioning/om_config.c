#include "om_config.h"

#include <string.h>

#include "nvs.h"
#include "nvs_flash.h"

#define OM_CONFIG_NAMESPACE "om_cfg"
#define OM_CONFIG_KEY_SSID "ssid"
#define OM_CONFIG_KEY_PASSWORD "pass"
#define OM_CONFIG_KEY_PC_HOST "pc_host"
#define OM_CONFIG_KEY_UDP_PORT "udp_port"
#define OM_CONFIG_KEY_DEVICE_ID "device_id"

void om_config_set_defaults(om_device_config_t *config)
{
    memset(config, 0, sizeof(*config));
    strlcpy(config->pc_host, "192.168.0.2", sizeof(config->pc_host));
    config->udp_port = OM_CONFIG_DEFAULT_UDP_PORT;
    config->device_id = OM_CONFIG_DEFAULT_DEVICE_ID;
}

esp_err_t om_config_load(om_device_config_t *config)
{
    if (config == NULL) {
        return ESP_ERR_INVALID_ARG;
    }

    om_config_set_defaults(config);

    nvs_handle_t handle;
    esp_err_t err = nvs_open(OM_CONFIG_NAMESPACE, NVS_READONLY, &handle);
    if (err == ESP_ERR_NVS_NOT_FOUND) {
        return ESP_ERR_NOT_FOUND;
    }
    if (err != ESP_OK) {
        return err;
    }

    size_t ssid_len = sizeof(config->wifi_ssid);
    err = nvs_get_str(handle, OM_CONFIG_KEY_SSID, config->wifi_ssid, &ssid_len);
    if (err == ESP_ERR_NVS_NOT_FOUND) {
        nvs_close(handle);
        return ESP_ERR_NOT_FOUND;
    }
    if (err != ESP_OK) {
        nvs_close(handle);
        return err;
    }

    size_t password_len = sizeof(config->wifi_password);
    err = nvs_get_str(handle, OM_CONFIG_KEY_PASSWORD, config->wifi_password, &password_len);
    if (err != ESP_OK && err != ESP_ERR_NVS_NOT_FOUND) {
        nvs_close(handle);
        return err;
    }

    size_t pc_host_len = sizeof(config->pc_host);
    err = nvs_get_str(handle, OM_CONFIG_KEY_PC_HOST, config->pc_host, &pc_host_len);
    if (err == ESP_ERR_NVS_NOT_FOUND) {
        nvs_close(handle);
        return ESP_ERR_NOT_FOUND;
    }
    if (err != ESP_OK) {
        nvs_close(handle);
        return err;
    }

    err = nvs_get_u16(handle, OM_CONFIG_KEY_UDP_PORT, &config->udp_port);
    if (err == ESP_ERR_NVS_NOT_FOUND) {
        nvs_close(handle);
        return ESP_ERR_NOT_FOUND;
    }
    if (err != ESP_OK) {
        nvs_close(handle);
        return err;
    }

    err = nvs_get_u32(handle, OM_CONFIG_KEY_DEVICE_ID, &config->device_id);
    if (err == ESP_ERR_NVS_NOT_FOUND) {
        nvs_close(handle);
        return ESP_ERR_NOT_FOUND;
    }
    nvs_close(handle);
    return err;
}

esp_err_t om_config_save(const om_device_config_t *config)
{
    if (config == NULL || config->wifi_ssid[0] == '\0' || config->pc_host[0] == '\0' || config->udp_port == 0) {
        return ESP_ERR_INVALID_ARG;
    }

    nvs_handle_t handle;
    esp_err_t err = nvs_open(OM_CONFIG_NAMESPACE, NVS_READWRITE, &handle);
    if (err != ESP_OK) {
        return err;
    }

    err = nvs_set_str(handle, OM_CONFIG_KEY_SSID, config->wifi_ssid);
    if (err == ESP_OK) {
        err = nvs_set_str(handle, OM_CONFIG_KEY_PASSWORD, config->wifi_password);
    }
    if (err == ESP_OK) {
        err = nvs_set_str(handle, OM_CONFIG_KEY_PC_HOST, config->pc_host);
    }
    if (err == ESP_OK) {
        err = nvs_set_u16(handle, OM_CONFIG_KEY_UDP_PORT, config->udp_port);
    }
    if (err == ESP_OK) {
        err = nvs_set_u32(handle, OM_CONFIG_KEY_DEVICE_ID, config->device_id);
    }
    if (err == ESP_OK) {
        err = nvs_commit(handle);
    }

    nvs_close(handle);
    return err;
}
