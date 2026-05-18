# 휠체어 마우스 블루투스 패드 리매핑 프로젝트

클래식 블루투스(BR/EDR) 기반의 휠체어 마우스 신호를 수신하여, 로컬 와이파이(Wi-Fi) 네트워크를 통해 PC의 백그라운드 수신기로 전송한 뒤, 최종적으로 윈도우 시스템에 독립된 가상 게임 패드 신호로 변환·리매핑해 주는 저비용·고효율 무선 배포 프로젝트

## 시스템 아키텍처 (System Architecture)

- Input (Wireless): 휠체어 마우스 ➡️ [Bluetooth BR/EDR (Classic)] ➡️ ESP32 (WROOM-32D)

- Transmission (Wireless): ESP32 (WROOM-32D) ➡️ [Wi-Fi UDP Packet (Raw Data)] ➡️ 로컬 공유기(AP) ➡️ PC

- Output & Emulation: PC 백그라운드 스크립트가 패킷 수신 ➡️ [ViGEmBus 드라이버] 호출 ➡️ 가상 게임 패드로 최종 맵핑 및 윈도우 주입