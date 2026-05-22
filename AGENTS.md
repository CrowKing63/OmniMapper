# OmniMapper 작업 메모

## 프로젝트 요지

휠체어 마우스의 Bluetooth Classic(BR/EDR) HID 입력을 ESP32 WROOM-32D가 받아 Wi-Fi UDP로 PC에 보내고, PC 앱이 이를 키보드/마우스/Xbox 360/DualShock 4 가상 입력으로 매핑하는 접근성 프로젝트다.

## 현재 구조

- `firmware/esp32`: ESP-IDF 펌웨어. 현재 Wi-Fi/BT/HID는 stub이고, 프로토콜/NVS/UDP 송신 골격은 있음.
- `pc`: .NET PC 앱. 현재 콘솔 bootstrap, UDP 프레임 파서, 상태 저장소, 프로필/매핑, Stub 출력 백엔드, 콘솔 테스트가 있음.
- `docs`: 사양, 로드맵, 수동 검증, ESP-IDF 환경 문서.
- `samples`: 패킷/profiles 예시.
- `tools`: 분석/보조 스크립트.

## 로컬 ESP-IDF 환경

- ESP-IDF: `C:\Users\UITAEK\Espressif\esp-idf-v5.5`
- IDF tools: `C:\Users\UITAEK\Espressif\tools`
- Python: `C:\Users\UITAEK\AppData\Local\Programs\Python\Python312\python.exe`
- 확인된 IDF: `ESP-IDF v5.5.4-791-gf4c8b79059`

PowerShell에서 ESP-IDF 명령을 실행할 때:

```powershell
$env:IDF_TOOLS_PATH='C:\Users\UITAEK\Espressif\tools'
$env:Path='C:\Users\UITAEK\AppData\Local\Programs\Python\Python312;C:\Users\UITAEK\AppData\Local\Programs\Python\Python312\Scripts;' + $env:Path
. C:\Users\UITAEK\Espressif\esp-idf-v5.5\export.ps1
```

펌웨어 빌드:

```powershell
cd C:\Users\UITAEK\OmniMapper\firmware\esp32
idf.py build
```

2026-05-22 기준 `idf.py set-target esp32`와 `idf.py build` 성공 확인됨.

## PC 앱 검증

```powershell
dotnet build C:\Users\UITAEK\OmniMapper\pc\src\OmniMapper.App\OmniMapper.App.csproj -v minimal
dotnet run --project C:\Users\UITAEK\OmniMapper\pc\tests\OmniMapper.Protocol.Tests\OmniMapper.Protocol.Tests.csproj
dotnet run --project C:\Users\UITAEK\OmniMapper\pc\tests\OmniMapper.Core.Tests\OmniMapper.Core.Tests.csproj
```

## 작업 가이드

- 한글 `MD`, `C#`, `XAML` 파일은 `Get-Content`보다 `[System.IO.File]::ReadAllText(path)`로 확인한다.
- 터미널 한글 출력이 깨져도 파일 손상으로 단정하지 않는다. 필요하면 `[System.IO.File]::ReadAllBytes(path)`로 UTF-8 바이트를 먼저 확인한다.
- 깨진 터미널 출력만 보고 본문을 추측 수정하지 않는다.
- `apply_patch`로 필요한 최소 구간만 수정하고, 수정 후 `.NET UTF-8 읽기` 기준으로 확인한다.
- 실제 장치 도착 전에는 HID report 형식, 축/버튼 의미, 입력 타입을 확정하지 않는다.
- ESP32 대상은 WROOM-32D/Classic Bluetooth 기준이다. ESP32-C3/S3로 바꾸지 않는다.
- 빌드 산출물 `firmware/esp32/build`, `sdkconfig`, `bin/`, `obj/`는 커밋하지 않는다.
