# tb-vol-scroll-2

[English](../README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-TW.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Русский](README.ru.md)

Windows에서 “딩” 알림음 없이 조용하게 음량을 조절하는 가장 간단하고 빠른 방법입니다.

Windows 작업 표시줄 위에 커서를 놓고 마우스 휠을 굴려 음량을 조절하는, 간단하고 사용자 지정이 가능한 도구입니다.

### 기능

작업 표시줄 위에 커서를 놓고 사용하세요:

- **위/아래로 스크롤:** 음량을 5%씩 조절합니다.
- **ALT + 위/아래로 스크롤:** 음량을 1%씩 조절합니다.
- **CTRL + 아래/위로 스크롤:** 음소거/음소거 해제.
- **SHIFT + 위/아래로 스크롤:** 재생 장치를 전환합니다.

ALT는 기본으로 켜져 있습니다. 설정에서 CTRL과 SHIFT를 켤 수 있습니다. 음량 조절 간격은 변경할 수 있으며, 기본적으로 음량이 10% 미만이면 1%씩 조절합니다.

64비트 Windows 11을 실행하는 Intel/AMD PC(x86 계열)에서 HDMI로 연결한 TV의 음량 조절을 확인했습니다.

### 음량 조절

![원본 앱의 음량 조절 애니메이션](https://raw.githubusercontent.com/dvingerh/tb-vol-scroll/master/Images/gif_volumebar.gif)

### 설정

트레이 아이콘을 오른쪽 클릭하면 재생 장치, 음량 믹서, 음량 슬라이더 및 모양 설정을 열 수 있습니다.

**옵션 → 설정 → 언어**에서 6개 인터페이스 언어 중 하나를 선택하고 **적용**을 클릭하세요. 번역은 사람의 검토를 기다리고 있습니다.

### 다운로드 및 요구 사항

[포터블 ZIP 다운로드](https://github.com/shrill3713/tb-vol-scroll-2/releases).

**64비트 Windows 11 및 .NET Framework 4.8.1**이 필요합니다.

64비트 Windows 11을 실행하는 Intel/AMD PC(x86 계열)에서 작동을 확인했습니다. ARM은 지원하지 않지만 일부 환경에서는 작동할 수 있습니다. ARM에서 사용해 보셨다면 [GitHub Issues](https://github.com/shrill3713/tb-vol-scroll-2/issues)를 통해 경험을 공유해 주세요.

음량 조절은 오프라인에서도 작동합니다. 수동으로 업데이트를 확인할 때만 인터넷 연결이 필요합니다.

ZIP의 압축을 풀고 `tb-vol-scroll-2.exe`를 실행하세요. 원본 앱을 먼저 종료하세요. 설치는 필요하지 않습니다.

### 감사의 말

**Dirk Vingerhoeds**가 만든 [tb-vol-scroll](https://github.com/dvingerh/tb-vol-scroll)을 이어가는 비공식 다국어 버전이며, [MIT 라이선스](../LICENSE)를 따릅니다.

[Taskbar.cs](https://gist.github.com/franzalex/e747e6b318ab8f328aa02301f25ec534)의 Franz Alex Gaisie-Essilfie와 [CustomFontDialog](https://github.com/umaranis/CustomFontDialog)의 umaranis에게 감사드립니다.
