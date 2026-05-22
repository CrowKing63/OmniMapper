#pragma once

#include "esp_err.h"
#include "om_config.h"
#include "om_protocol.h"

#ifdef __cplusplus
extern "C" {
#endif

esp_err_t om_network_transport_start(const om_device_config_t *config);
void om_network_transport_update_input(const om_normalized_input_t *input);

#ifdef __cplusplus
}
#endif
