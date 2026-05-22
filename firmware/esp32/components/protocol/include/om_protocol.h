#pragma once

#include <stdint.h>
#include <stddef.h>

#include "esp_err.h"

#ifdef __cplusplus
extern "C" {
#endif

#define OM_PROTOCOL_MAGIC 0x4F4Du
#define OM_PROTOCOL_VERSION 1u
#define OM_PROTOCOL_FRAME_SIZE 32u

typedef enum {
    OM_MESSAGE_TYPE_INPUT = 1,
    OM_MESSAGE_TYPE_STATUS = 2,
} om_message_type_t;

typedef enum {
    OM_INPUT_KIND_RELATIVE_DELTA = 1,
    OM_INPUT_KIND_ABSOLUTE_AXIS = 2,
} om_input_kind_t;

typedef enum {
    OM_FRAME_FLAG_WIFI_CONNECTED = 1u << 0,
    OM_FRAME_FLAG_BT_CONNECTED = 1u << 1,
    OM_FRAME_FLAG_CAPTURE_MODE = 1u << 2,
} om_frame_flags_t;

typedef struct __attribute__((packed)) {
    uint16_t magic;
    uint8_t version;
    uint8_t message_type;
    uint32_t device_id;
    uint32_t sequence;
    uint32_t timestamp_ms;
    uint8_t input_kind;
    uint8_t flags;
    uint16_t reserved;
    int16_t axis_x;
    int16_t axis_y;
    int16_t axis_z;
    int16_t axis_rz;
    uint32_t buttons;
} om_udp_frame_t;

typedef struct {
    om_input_kind_t input_kind;
    int16_t axis_x;
    int16_t axis_y;
    int16_t axis_z;
    int16_t axis_rz;
    uint32_t buttons;
    uint8_t flags;
} om_normalized_input_t;

void om_protocol_make_frame(
    om_udp_frame_t *frame,
    uint32_t device_id,
    uint32_t sequence,
    uint32_t timestamp_ms,
    om_message_type_t message_type,
    const om_normalized_input_t *input);

esp_err_t om_protocol_pack(
    const om_udp_frame_t *frame,
    uint8_t *buffer,
    size_t buffer_len);

#ifdef __cplusplus
}
#endif
