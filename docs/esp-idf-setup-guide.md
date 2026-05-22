# ESP-IDF 환경 준비 가이드

Windows에서 OmniMapper ESP32 펌웨어를 빌드하기 위한 최소 절차다. 처음이면 **Espressif Installation Manager(EIM) GUI 설치**를 권장한다.

공식 문서:

- [ESP-IDF Windows 설치](https://docs.espressif.com/projects/esp-idf/en/latest/get-started/windows-setup.html)
- [ESP-IDF Installation Manager](https://docs.espressif.com/projects/idf-im-ui/en/latest/general_info.html)

## 1. 설치 방식 선택

### 권장: EIM GUI

PowerShell에서 아래 명령으로 설치한다.

```powershell
winget install Espressif.EIM
```

설치 후 시작 메뉴에서 **ESP-IDF Installation Manager**를 실행한다.

EIM 안에서는 아래처럼 선택한다.

- Target: `ESP32`
- ESP-IDF version: 안정 버전 5.x 또는 최신 stable
- Install path: 공백/한글이 없는 짧은 경로 권장
  - 예: `C:\Espressif`

설치가 끝나면 시작 메뉴에 ESP-IDF용 PowerShell/Command Prompt 바로가기가 생성된다. 이후 펌웨어 빌드는 일반 PowerShell보다 이 바로가기를 쓰는 편이 가장 쉽다.

### CLI만 쓰고 싶을 때

```powershell
winget install Espressif.EIM-CLI
```

CLI 버전은 `.exe`를 더블클릭하지 말고 PowerShell에서 실행한다.

## 2. 설치 확인

시작 메뉴에서 ESP-IDF PowerShell을 연 뒤 확인한다.

```powershell
idf.py --version
python --version
git --version
cmake --version
ninja --version
```

정상이라면 `idf.py --version`이 ESP-IDF 버전을 출력한다.

일반 PowerShell에서 `idf.py`가 안 잡히는 것은 흔한 상황이다. 이 경우 환경이 망가진 것이 아니라 ESP-IDF export가 적용되지 않은 셸일 가능성이 크다. 시작 메뉴의 ESP-IDF PowerShell을 다시 열어 확인한다.

## 3. OmniMapper 펌웨어 빌드

ESP-IDF PowerShell에서 저장소로 이동한다.

```powershell
cd C:\Users\UITAEK\OmniMapper\firmware\esp32
idf.py set-target esp32
idf.py build
```

첫 빌드는 도구 캐시와 CMake 설정 때문에 시간이 걸릴 수 있다.

이 로컬 환경에서는 아래 스크립트로도 빌드할 수 있다.

```powershell
powershell -ExecutionPolicy Bypass -File C:\Users\UITAEK\OmniMapper\tools\firmware\Build-Esp32.ps1
```

빌드 성공 시 대략 아래 산출물이 생긴다.

```text
firmware/esp32/build/
```

## 4. 보드 연결 확인

ESP32 보드를 USB로 연결한 뒤 포트를 확인한다.

```powershell
idf.py -p COM3 flash monitor
```

`COM3`는 예시다. 실제 포트는 장치 관리자에서 확인한다.

자주 쓰는 흐름:

```powershell
idf.py build
idf.py -p COM3 flash
idf.py -p COM3 monitor
```

모니터 종료는 보통 `Ctrl+]`다.

## 5. 흔한 문제

### `idf.py`를 찾을 수 없음

ESP-IDF 전용 PowerShell/Command Prompt를 열었는지 확인한다.

일반 PowerShell에서 직접 활성화해야 한다면 설치 경로의 export 스크립트를 실행한다. 설치 버전/경로에 따라 위치가 다르므로, 시작 메뉴 바로가기가 가장 안전하다.

### 포트 접근 실패

- 장치 관리자에서 COM 포트를 확인한다.
- 다른 시리얼 모니터가 포트를 잡고 있으면 닫는다.
- USB 케이블이 충전 전용이면 데이터 케이블로 바꾼다.
- 드라이버가 필요할 수 있다.
  - CP210x
  - CH340/CH341

### 빌드 중 Python/Git/CMake 오류

EIM이 설치한 ESP-IDF PowerShell에서 다시 실행한다. 시스템에 원래 있던 Python/Git이 먼저 잡히면 꼬일 수 있다.

확인은 아래 명령으로 한다.

```powershell
where python
where git
where idf.py
```

### 경로 문제

ESP-IDF와 프로젝트 경로에는 공백, 괄호, 한글을 피하는 편이 안전하다. 현재 저장소 경로 `C:\Users\UITAEK\OmniMapper`는 괜찮다.

### Bluetooth 관련 빌드 옵션

이 프로젝트 대상은 ESP32 WROOM-32D이며 Bluetooth Classic을 사용한다. ESP32-C3/S3 계열은 Classic Bluetooth 지원 여부가 다르므로 v1 대상 보드로 쓰지 않는다.

## 6. 현재 프로젝트에서 기대할 수 있는 것

현재 펌웨어는 실제 휠체어 HID 입력까지 완성된 상태가 아니다.

지금 빌드로 확인할 수 있는 것:

- ESP-IDF 프로젝트 구조가 맞는지
- 프로토콜 구조체가 32바이트로 유지되는지
- NVS 설정 모듈이 링크되는지
- Wi-Fi/Bluetooth/UDP 모듈 stub가 함께 빌드되는지

실기기 도착 후 확인할 것:

- Bluetooth Classic HID 페어링과 재연결
- 원본 HID report 로그
- `relative_delta`/`absolute_axis` 판정
- UDP 송신 주기와 상태 프레임
- PC 수신기와 end-to-end 입력 확인

## 7. 작업 기록 권장

환경 문제가 생기면 아래 내용을 같이 기록한다.

```powershell
idf.py --version
python --version
where idf.py
where python
idf.py build
```

빌드 로그는 `docs/validation-results/` 아래 날짜별 파일로 남기면 이후 재현이 쉽다.
