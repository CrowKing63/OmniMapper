#pragma once

#include <stddef.h>
#include <stdint.h>

#include "esp_err.h"

#ifdef __cplusplus
extern "C" {
#endif

esp_err_t om_hid_capture_init(void);
void om_hid_capture_log_report(const uint8_t *report, size_t report_len);

#ifdef __cplusplus
}
#endif
