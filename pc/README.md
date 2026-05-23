# PC application

Windows용 OmniMapper 앱 초기 구현이다. 현재는 실기기와 드라이버 없이 검증 가능한 수신기/매핑 코어와 Stub 출력 백엔드까지 포함한다.

## 프로젝트

- `src/OmniMapper.App`: 콘솔 부트스트랩. 설정을 로드하고 마우스와 선택 게임패드 Stub 출력 백엔드만 초기화한다.
- `src/OmniMapper.Protocol`: 32바이트 UDP 프레임 모델, 파서, UDP 수신 루프.
- `src/OmniMapper.Core`: 입력 상태 저장소, 연결 상태 계산, 프로필 모델, 단순 매핑 엔진, JSON 설정 저장소.
- `src/OmniMapper.Drivers`: 실제 ViGEmBus/Interception 의존성이 없는 Null/Stub 출력 백엔드.
- `tests/*`: 외부 테스트 프레임워크 없이 `dotnet run`으로 실행하는 단위 테스트 러너.

## 실행

```powershell
dotnet restore .\OmniMapper.Pc.slnx --configfile .\NuGet.Config
dotnet build .\OmniMapper.Pc.slnx --no-restore
dotnet run --project .\src\OmniMapper.App\OmniMapper.App.csproj --no-build
```

기본 설정 파일은 `%LOCALAPPDATA%\OmniMapper\settings.json`에 생성된다. 임시 경로를 쓰려면 아래처럼 실행한다.

```powershell
dotnet run --project .\src\OmniMapper.App\OmniMapper.App.csproj -- --settings=C:\tmp\omnimapper-settings.json
```

## 테스트

```powershell
dotnet run --project .\tests\OmniMapper.Protocol.Tests\OmniMapper.Protocol.Tests.csproj --no-build
dotnet run --project .\tests\OmniMapper.Core.Tests\OmniMapper.Core.Tests.csproj --no-build
```

## 남은 작업

- 트레이 상주 앱과 설정/모니터링 UI 구현.
- 실제 UDP 수신 루프를 앱 생명주기에 연결하고 종료/재시작 정책 추가.
- ViGEmBus, Interception 실제 백엔드와 드라이버 설치 감지 구현.
- 실제 백엔드에서도 상시 활성 장치는 마우스와 선택 게임패드 1개, 총 2개로 유지.
- 프로필 전환 입력 조합 처리와 UI 수동 전환 구현.
- 실기기 도착 후 UDP 프레임 endian/필드값, sequence 증가, device ID, stale/disconnected 타임아웃 수동 검증.
- 마우스와 선택 게임패드 1개만 앱 시작 직후 생성되고 프로필 전환 중 재생성되지 않는지 수동 검증.
