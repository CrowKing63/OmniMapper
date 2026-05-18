# 저장소 구조

## 1. 목표

저장소는 펌웨어, PC 앱, 공통 문서와 테스트를 분리해, 작은 작업 단위로 병렬 개발하기 쉽게 유지한다.

## 2. 권장 구조

```text
OmniMapper/
├─ docs/
│  ├─ system-spec.md
│  ├─ firmware-spec.md
│  ├─ protocol-spec.md
│  ├─ pc-app-spec.md
│  ├─ validation-plan.md
│  ├─ development-roadmap.md
│  ├─ repo-layout.md
│  └─ hid-capture-draft.md
├─ firmware/
│  └─ esp32/
│     ├─ README.md
│     ├─ main/
│     ├─ components/
│     │  ├─ bluetooth_input/
│     │  ├─ hid_capture/
│     │  ├─ network_transport/
│     │  └─ provisioning/
│     └─ tests/
├─ pc/
│  ├─ README.md
│  ├─ OmniMapper.sln
│  ├─ src/
│  │  ├─ OmniMapper.App/
│  │  ├─ OmniMapper.Core/
│  │  ├─ OmniMapper.Protocol/
│  │  └─ OmniMapper.Drivers/
│  └─ tests/
│     ├─ OmniMapper.Protocol.Tests/
│     └─ OmniMapper.Core.Tests/
├─ samples/
│  ├─ packets/
│  └─ profiles/
└─ tools/
   └─ analysis/
```

## 3. 폴더 책임

### `docs/`

- 제품 기준 문서
- 구현 전에 합의해야 할 사실
- 테스트와 검증 기준

### `firmware/esp32/`

- ESP-IDF 프로젝트 루트
- Bluetooth 입력
- 초기 설정 웹 페이지
- UDP 송신
- HID 캡처 기능

### `pc/src/OmniMapper.App/`

- 트레이 앱
- 설정 창
- 모니터링 UI
- 자동 실행 설정

### `pc/src/OmniMapper.Core/`

- 입력 상태
- 프로필 엔진
- 매핑 로직
- 연결 상태 계산

### `pc/src/OmniMapper.Protocol/`

- UDP 프레임 모델
- 직렬화/역직렬화
- 버전 검증

### `pc/src/OmniMapper.Drivers/`

- ViGEmBus 연동
- Interception 연동
- 드라이버 상태 감지

### `samples/`

- 캡처된 패킷 예시
- 기본 프로필 예시

### `tools/analysis/`

- HID 로그 분석 스크립트
- 패킷 비교 도구

## 4. 의존 방향

```mermaid
flowchart TD
    A["OmniMapper.App"] --> B["OmniMapper.Core"]
    A --> C["OmniMapper.Drivers"]
    B --> D["OmniMapper.Protocol"]
    C --> D
```

- `Protocol`은 가장 아래 계층이다.
- `Core`는 UI나 드라이버 세부 구현을 몰라야 한다.
- `Drivers`는 실제 출력 장치 구현을 감싼다.
- `App`은 조립과 사용자 상호작용만 담당한다.

## 5. 작은 작업 단위와 구조의 관계

- 프로토콜 작업은 `OmniMapper.Protocol`과 `samples/packets` 안에서 끝난다.
- UI 없는 프로필 로직은 `OmniMapper.Core` 안에서 끝난다.
- 드라이버 실험은 `OmniMapper.Drivers` 안에서 격리된다.
- ESP32 탐색은 `firmware/esp32/components/hid_capture`에 먼저 모은다.

이 구조는 한 세션이 끝났을 때 변경 범위가 작고 리뷰 가능한 상태로 남도록 설계한다.

