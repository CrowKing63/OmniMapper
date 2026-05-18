# ESP32 firmware

이 폴더는 OmniMapper의 ESP-IDF 펌웨어 프로젝트가 들어갈 위치다.

## 예정 구성

- `main/`: 앱 진입점
- `components/bluetooth_input/`: Bluetooth Classic 입력 수신
- `components/hid_capture/`: 탐색 단계 원본 HID 로깅
- `components/network_transport/`: UDP 전송
- `components/provisioning/`: 초기 AP 설정 페이지
- `tests/`: 펌웨어 테스트

첫 구현 작업은 `hid_capture` 중심의 탐색 펌웨어다.

