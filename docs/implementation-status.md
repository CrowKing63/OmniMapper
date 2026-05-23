# 구현 상태

이 문서는 실제 장치 배송 전까지 진행 가능한 작업과, 장치 도착 후 반드시 확인해야 하는 작업을 구분한다.

## 현재 완료 범위

- 프로토콜 v1 32바이트 프레임의 상수, 엔디언, 바이트 오프셋, 테스트 벡터를 문서화했다.
- 샘플 패킷 hex 파일을 추가했다.
- 기본 프로필 JSON 예시를 추가했다.
- 수동 검증 체크리스트를 추가했다.
- 패킷 hex를 사람이 읽을 수 있는 필드로 디코딩하는 PowerShell 도구를 추가했다.
- PC 앱 초기 골격을 추가했다.
  - UDP 프레임 파서
  - UDP 수신 루프
  - 입력 상태 저장소와 stale/disconnected 계산
  - 프로필/매핑/설정 모델
  - 실제 드라이버 대신 stub 출력 백엔드
  - 상시 활성 출력 장치 정책: 마우스 + 선택 게임패드 1개
  - 게임패드 선택 설정: Xbox 360 기본값, DualShock 4 선택 가능
  - 외부 NuGet 없는 콘솔형 테스트
- ESP32 ESP-IDF 초기 골격을 추가했다.
  - 32바이트 프레임 구조체와 패킹 함수
  - NVS 설정 저장/로드 골격
  - Wi-Fi, UDP 송신, Bluetooth HID, HID 캡처 stub 모듈

## 장치 없이 구현 가능한 다음 작업

- PC 앱 설정 UI 또는 콘솔 진단 모드
- PC 앱 bootstrap에 UDP 수신 루프 연결
- Stub 출력 백엔드를 실제 ViGEmBus/Interception 백엔드로 교체하기 전의 인터페이스 정리
- 실제 백엔드에서도 키보드 제외와 선택 게임패드 1개 생성 정책 유지
- ESP32 설정 저장, Wi-Fi 접속, UDP 송신 루프 빌드 검증
- HID 캡처 로그 분석 스크립트 작성

## 이번 검증 결과

- 통과: `dotnet run --project pc\tests\OmniMapper.Protocol.Tests\OmniMapper.Protocol.Tests.csproj`
- 통과: `dotnet run --project pc\tests\OmniMapper.Core.Tests\OmniMapper.Core.Tests.csproj`
- 통과: `dotnet build pc\src\OmniMapper.App\OmniMapper.App.csproj -v minimal`
- 통과: ESP-IDF `idf.py set-target esp32`
- 통과: ESP-IDF `idf.py build`
  - ESP-IDF: `C:\Users\UITAEK\Espressif\esp-idf-v5.5`
  - IDF tools: `C:\Users\UITAEK\Espressif\tools`

## 실기기 도착 후 막힌 작업

- Bluetooth Classic HID 연결 방식 확정
- 원본 HID 보고서 구조 확인
- 상대 입력/절대 축 판정
- 축 스케일, 데드존, 버튼 의미 확정
- 실제 지연 시간과 보고 주기 측정
- 접근성 시나리오 수동 검증

## 권장 기록 위치

- HID 원본 로그: `samples/hid-captures/`
- UDP 캡처: `samples/packets/`
- 수동 검증 결과: `docs/validation-results/`
