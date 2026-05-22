#include "om_protocol.h"

#include <string.h>

_Static_assert(sizeof(om_udp_frame_t) == OM_PROTOCOL_FRAME_SIZE, "UDP frame must stay 32 bytes");

void om_protocol_make_frame(
    om_udp_frame_t *frame,
    uint32_t device_id,
    uint32_t sequence,
    uint32_t timestamp_ms,
    om_message_type_t message_type,
    const om_normalized_input_t *input)
{
    memset(frame, 0, sizeof(*frame));
    frame->magic = OM_PROTOCOL_MAGIC;
    frame->version = OM_PROTOCOL_VERSION;
    frame->message_type = (uint8_t)message_type;
    frame->device_id = device_id;
    frame->sequence = sequence;
    frame->timestamp_ms = timestamp_ms;

    if (input == NULL) {
        frame->input_kind = OM_INPUT_KIND_ABSOLUTE_AXIS;
        return;
    }

    frame->input_kind = (uint8_t)input->input_kind;
    frame->flags = input->flags;
    frame->axis_x = input->axis_x;
    frame->axis_y = input->axis_y;
    frame->axis_z = input->axis_z;
    frame->axis_rz = input->axis_rz;
    frame->buttons = input->buttons;
}

esp_err_t om_protocol_pack(
    const om_udp_frame_t *frame,
    uint8_t *buffer,
    size_t buffer_len)
{
    if (frame == NULL || buffer == NULL) {
        return ESP_ERR_INVALID_ARG;
    }
    if (buffer_len < OM_PROTOCOL_FRAME_SIZE) {
        return ESP_ERR_INVALID_SIZE;
    }

    memcpy(buffer, frame, OM_PROTOCOL_FRAME_SIZE);
    return ESP_OK;
}
