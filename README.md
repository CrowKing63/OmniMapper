# OmniMapper

OmniMapper는 휠체어 마우스 입력을 ESP32에서 수신해 로컬 Wi-Fi로 PC에 전달하고, PC에서 이를 가상 입력 장치로 변환하는 개인용 접근성 프로젝트다.

## v1 목표

- Bluetooth Classic 기반 휠체어 입력 수신
- ESP32 → PC UDP 전송
- PC에서 항상 활성 상태를 유지하는 출력 장치 2개
  - 저수준 마우스
  - 선택된 가상 게임패드 1개
    - 기본값: Xbox 360
    - 선택 가능: DualShock 4
- 수동 기능 프로필 전환
  - 마우스
  - Xbox 360
  - DualShock 4
- 포터블 PC 앱 배포와 명확한 제거 절차

## 문서

- [전체 시스템 사양서](docs/system-spec.md)
- [ESP32 펌웨어 사양서](docs/firmware-spec.md)
- [UDP 프로토콜 사양서](docs/protocol-spec.md)
- [PC 앱 사양서](docs/pc-app-spec.md)
- [검증 및 테스트 계획](docs/validation-plan.md)
- [ESP-IDF 환경 준비 가이드](docs/esp-idf-setup-guide.md)
- [개발 로드맵](docs/development-roadmap.md)
- [저장소 구조](docs/repo-layout.md)
- [HID 캡처 탐색 펌웨어 초안](docs/hid-capture-draft.md)

## 현재 전제

- 개인용 프로젝트이며, v1은 ESP32 1대와 하나의 논리 입력 스트림을 기준으로 한다.
- 실제 휠체어 장치의 Bluetooth HID 보고서 형식은 아직 확인되지 않았다.
- 구현 전에 반드시 HID 보고서를 캡처해 원본 입력이 `relative_delta`인지 `absolute_axis`인지 확정해야 한다.
- v1 게임패드 출력 대상은 Xbox 360과 DualShock 4 중 사용자가 선택한 한 종류이며, Xbox 360을 기본값으로 둔다.
- PC 앱이 상시 활성화하는 출력 장치는 마우스와 선택 게임패드 1개, 총 2개다.
- 키보드 출력 백엔드는 v1 범위에서 제외한다.
- 실제 DualSense 가상화는 후속 연구 대상으로 둔다.
- PC 앱 본체는 포터블 배포를 지향하지만, 저수준 출력 요구 때문에 가상 장치 드라이버 의존성은 허용한다.
