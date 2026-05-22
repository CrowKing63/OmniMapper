#include "bluetooth_input.h"

#include "esp_log.h"
#include "network_transport.h"
#include "om_protocol.h"

static const char *TAG = "om_bt_input";

esp_err_t om_bluetooth_input_init(void)
{
    /*
     * TODO(bt-hid): implement Bluetooth Classic HID host pairing, reconnect,
     * report reception, and disconnect detection after the wheelchair mouse
     * report descriptor and raw reports are captured.
     */
    om_normalized_input_t neutral = {
        .input_kind = OM_INPUT_KIND_ABSOLUTE_AXIS,
        .axis_x = 0,
        .axis_y = 0,
        .axis_z = 0,
        .axis_rz = 0,
        .buttons = 0,
        .flags = 0,
    };
    om_network_transport_update_input(&neutral);
    ESP_LOGW(TAG, "Bluetooth HID capture is a TODO stub; publishing neutral input");
    return ESP_OK;
}
