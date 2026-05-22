#include "hid_capture.h"

#include <inttypes.h>

#include "esp_log.h"
#include "esp_timer.h"

static const char *TAG = "om_hid_capture";

esp_err_t om_hid_capture_init(void)
{
    /*
     * TODO(capture): add a diagnostic mode switch and persist bounded raw HID
     * samples once the real device is available.
     */
    ESP_LOGI(TAG, "HID capture diagnostic hooks initialized");
    return ESP_OK;
}

void om_hid_capture_log_report(const uint8_t *report, size_t report_len)
{
    if (report == NULL || report_len == 0) {
        return;
    }

    ESP_LOG_BUFFER_HEXDUMP(TAG, report, report_len, ESP_LOG_INFO);
    ESP_LOGI(TAG, "Captured HID report: len=%u timestamp_ms=%" PRIu64,
        (unsigned)report_len,
        (uint64_t)(esp_timer_get_time() / 1000));
}
