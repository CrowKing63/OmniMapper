idf_component_register(
    SRCS "app_main.c"
    INCLUDE_DIRS "."
    REQUIRES
        bluetooth_input
        esp_event
        esp_netif
        esp_wifi
        hid_capture
        network_transport
        nvs_flash
        protocol
        provisioning
)
