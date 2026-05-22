idf_component_register(
    SRCS "network_transport.c"
    INCLUDE_DIRS "include"
    REQUIRES esp_timer protocol provisioning
    PRIV_REQUIRES lwip
)
