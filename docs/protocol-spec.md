# UDP 프로토콜 사양서

## 1. 목적

ESP32와 PC 앱 사이의 입력 데이터를 단순하고 빠르게 전달하기 위한 고정 길이 이진 프로토콜을 정의한다.

## 2. 설계 원칙

- 고정 길이 프레임
- 최신 상태 우선
- 순서 보장보다 지연 최소화 우선
- 장치 ID 검증
- 원본 입력 형식 확정 전까지 두 입력 타입 모두 표현 가능

## 3. 프레임 구조

모든 다중 바이트 필드는 **little-endian**으로 직렬화한다.

### 3.0 상수

| 이름 | 값 | 설명 |
| --- | --- | --- |
| `magic` | `0x4F4D` | ASCII `OM` |
| `version` | `1` | v1 프로토콜 |
| `message_type=input` | `1` | 입력 프레임 |
| `message_type=status` | `2` | 상태/생존 확인 프레임 |
| `input_kind=relative_delta` | `1` | 상대 이동량 |
| `input_kind=absolute_axis` | `2` | 절대 축 |

v1 입력 프레임은 아래 필드를 포함한다.

| 필드 | 타입 | 설명 |
| --- | --- | --- |
| magic | `u16` | 프로토콜 식별값 |
| version | `u8` | 프로토콜 버전 |
| message_type | `u8` | 입력 프레임 / 상태 프레임 |
| device_id | `u32` | ESP32 논리 장치 ID |
| sequence | `u32` | 송신 순번 |
| timestamp_ms | `u32` | 부팅 후 밀리초 또는 프레임 시각 |
| input_kind | `u8` | `relative_delta` 또는 `absolute_axis` |
| flags | `u8` | 연결 상태, 진단 상태 등 |
| reserved | `u16` | 정렬 및 향후 확장 |
| axis_x | `i16` | X 입력 |
| axis_y | `i16` | Y 입력 |
| axis_z | `i16` | 예약 또는 확장 축 |
| axis_rz | `i16` | 예약 또는 확장 축 |
| buttons | `u32` | 버튼 비트필드 |

### 3.1 권장 총 길이

- 32바이트 고정 길이

### 3.2 바이트 오프셋

| Offset | Size | 필드 | 타입 |
| ---: | ---: | --- | --- |
| 0 | 2 | `magic` | `u16` |
| 2 | 1 | `version` | `u8` |
| 3 | 1 | `message_type` | `u8` |
| 4 | 4 | `device_id` | `u32` |
| 8 | 4 | `sequence` | `u32` |
| 12 | 4 | `timestamp_ms` | `u32` |
| 16 | 1 | `input_kind` | `u8` |
| 17 | 1 | `flags` | `u8` |
| 18 | 2 | `reserved` | `u16` |
| 20 | 2 | `axis_x` | `i16` |
| 22 | 2 | `axis_y` | `i16` |
| 24 | 2 | `axis_z` | `i16` |
| 26 | 2 | `axis_rz` | `i16` |
| 28 | 4 | `buttons` | `u32` |

## 4. 입력 타입

### 4.1 `relative_delta`

- `axis_x`, `axis_y`는 직전 프레임 이후 이동량을 의미한다.
- PC는 이를 마우스 델타 또는 누적/변환 로직에 사용할 수 있다.

### 4.2 `absolute_axis`

- `axis_x`, `axis_y`는 현재 축 위치를 의미한다.
- 권장 범위는 `-32768..32767`
- 중립은 0

## 5. 메시지 타입

### 5.1 입력 프레임

- 실제 입력값 포함
- 정상 동작 중 기본 송신 프레임

### 5.2 상태 프레임

- 입력 변화가 없어도 연결 생존 확인을 위해 송신
- 축 값은 최근 상태 또는 중립값 사용

## 6. 수신 처리 규칙

- `magic`과 `version`이 맞지 않으면 폐기
- 등록되지 않은 `device_id`는 폐기
- `sequence`가 이전보다 오래된 프레임이면 폐기
- 중복 프레임은 무시
- 일정 시간 동안 새 프레임이 없으면 장치를 `stale` 상태로 표시
- 더 오래 수신이 없으면 장치를 `disconnected` 상태로 표시

## 7. 네트워크 정책

- 전송 수단: UDP
- 재전송 없음
- 순서 보장 없음
- 최신 프레임 우선
- v1 보안 수준: 신뢰 가능한 로컬망

## 8. 향후 확장

- HMAC
- 장치 메타데이터 프레임
- 배터리 상태
- 펌웨어 버전
- 자동 발견 메시지

## 9. 프로토콜 테스트 항목

- 정상 프레임 파싱
- 잘못된 magic/version 거부
- 등록되지 않은 device ID 거부
- 시퀀스 역전 처리
- 중복 프레임 처리
- `relative_delta` 파싱
- `absolute_axis` 파싱
- 상태 프레임 처리

## 10. 테스트 벡터

### 10.1 상대 입력 프레임

- `device_id`: `1`
- `sequence`: `42`
- `timestamp_ms`: `1000`
- `input_kind`: `relative_delta`
- `axis_x`: `12`
- `axis_y`: `-3`
- `buttons`: `0x00000005`

```text
4D 4F 01 01 01 00 00 00 2A 00 00 00 E8 03 00 00
01 00 00 00 0C 00 FD FF 00 00 00 00 05 00 00 00
```

### 10.2 절대 상태 프레임

- `device_id`: `1`
- `sequence`: `43`
- `timestamp_ms`: `1020`
- `message_type`: `status`
- `input_kind`: `absolute_axis`
- `axis_x`: `0`
- `axis_y`: `0`
- `buttons`: `0`

```text
4D 4F 01 02 01 00 00 00 2B 00 00 00 FC 03 00 00
02 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00
```
