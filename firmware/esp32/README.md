# ESP32 firmware

OmniMapper ESP32 WROOM-32D용 ESP-IDF 펌웨어 초기 골격이다.

## 빌드 전제

- ESP-IDF 5.x 계열
- 대상 칩: `esp32`
- 로컬 환경에서 `IDF_PATH`와 ESP-IDF export 스크립트가 적용되어 있어야 한다.

처음 환경을 준비한다면 [ESP-IDF 환경 준비 가이드](../../docs/esp-idf-setup-guide.md)를 먼저 따른다.

```powershell
cd firmware\esp32
idf.py set-target esp32
idf.py build
```

## 현재 구현 범위

- ESP-IDF 프로젝트 구조
- 32바이트 UDP v1 프레임 구조체 및 패킹 함수
- NVS 기반 설정 모델 골격
  - Wi-Fi SSID
  - Wi-Fi password
  - PC host/IP
  - UDP port
  - device_id
- UDP 송신 태스크 골격
- Wi-Fi 초기화 stub
- Bluetooth Classic HID 입력 stub
- HID 캡처/진단 로그 hook stub

## 아직 실기기 캡처 후 확정할 부분

- Bluetooth Classic HID host 구현 방식과 페어링/재연결 정책
- 실제 HID report descriptor와 raw report 형식
- 입력 타입(`relative_delta` 또는 `absolute_axis`)
- 축/버튼 개수와 버튼 의미
- 중립값, 데드존, 스케일링 규칙
- 실제 송신 주기와 상태 프레임 정책
- 설정 모드 AP 및 모바일 설정 웹 페이지

현재 UDP 태스크는 PC 주소가 해석되고 네트워크가 연결되면 32바이트 상태 프레임을 주기적으로 보내도록 작성되어 있지만, Wi-Fi 연결 이벤트 대기와 설정 웹 UI는 TODO stub 상태다.
