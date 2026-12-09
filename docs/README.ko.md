# tb-vol-scroll-2 — Multilingual

Windows에서 “딩” 알림음 없이 조용하게 음량을 조절하는 가장 간단하고 빠른 방법입니다.

[English](../README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-TW.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Русский](README.ru.md)

[dvingerh/tb-vol-scroll](https://github.com/dvingerh/tb-vol-scroll)을 이어가는 비공식 다국어 버전입니다. Windows 작업 표시줄 위에서 마우스 휠을 굴려 음량을 조절합니다.

## 다운로드 및 요구 사항

**[다운로드](https://github.com/shrill3713/tb-vol-scroll-2/releases)** · [Windows 검증 목록(영문)](ACCEPTANCE.md) · [4.2.0 릴리스 노트](RELEASE-NOTES-4.2.0.md)

64비트 Windows 11을 실행하는 Intel/AMD PC(x86 계열)에서 작동을 확인했습니다. ARM은 지원하지 않지만 일부 환경에서는 작동할 수 있습니다. ARM에서 사용해 보셨다면 [GitHub Issues](https://github.com/shrill3713/tb-vol-scroll-2/issues)를 통해 경험을 공유해 주세요.

**Windows 11 및 .NET Framework 4.8.1**이 필요합니다. 포터블 ZIP 전체를 쓰기 가능한 폴더에 풀고 **`tb-vol-scroll-2.exe`**를 실행하세요. 동봉 파일을 함께 보관하고 기존 앱을 먼저 종료하세요. 설치 프로그램은 필요하지 않습니다.

## 사용 방법

- 작업 표시줄 위에서 휠을 굴리면 음량이 바뀝니다.
- **Alt + 스크롤**은 음량을 1%씩 조절하며 기본으로 켜져 있습니다. 설정에서 **Ctrl** 음소거 전환과 **Shift** 장치 전환을 켤 수 있습니다. 저장된 설정은 유지되므로 이전에 Alt를 껐다면 한 번 직접 켜세요.
- 트레이 아이콘을 오른쪽 클릭하면 재생 장치, Windows 믹서, 음량 슬라이더, 모양 및 동작 설정을 열 수 있습니다.
- 로그인 시 실행하려면 옵션에서 시작프로그램 폴더를 열고 압축을 푼 실행 파일의 바로 가기를 만드세요. `trayless` 인수는 트레이 아이콘을 숨깁니다.

## 언어

“옵션 → 설정 → 언어”에서 English, 简体中文, 繁體中文, 日本語, 한국어, Русский 중 하나를 고른 뒤 “적용”을 누르세요. 화면이 즉시 바뀌고 선택이 저장됩니다. 적용하지 않고 닫으면 변경 사항이 취소됩니다. 기본값 복원 후 적용하면 영어가 선택됩니다. 누락되거나 빈 번역, 지원하지 않는 언어는 영어로 표시됩니다.

장치 이름, 글꼴 이름 및 Windows 대화 상자는 시스템 언어를 따릅니다. 번역은 초안이며 표현 수정 제안을 환영합니다.

## 설정 및 업데이트

기존 앱과 별도의 설정을 사용하며 처음에는 기본값으로 시작합니다. 기존 설정을 가져오거나 변경하지 않습니다. 사용자가 업데이트 확인을 실행할 때만 이 포크의 GitHub 정식 릴리스를 확인합니다. 릴리스 페이지를 열고 앱을 종료한 뒤 압축을 푼 파일을 수동으로 교체하세요. 앱 자체는 실행 파일을 다운로드하거나 교체하지 않습니다. 오프라인에서도 일반 기능을 계속 사용할 수 있습니다.

## 감사의 말

원작자: **Dirk Vingerhoeds**. 원본 이력 및 [MIT 라이선스](../LICENSE)를 유지합니다. Taskbar.cs의 Franz Alex Gaisie-Essilfie, CustomFontDialog의 umaranis, AudioSwitcher 및 MouseKeyHook에도 감사드립니다. 동봉 구성 요소의 고지는 배포 파일에 포함됩니다.

[빌드 및 번역 기여 안내(영문)](DEVELOPMENT.md).
