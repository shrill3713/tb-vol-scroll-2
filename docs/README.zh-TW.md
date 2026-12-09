# tb-vol-scroll-2

[English](../README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-TW.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Русский](README.ru.md)

在 Windows 上靜默調整音量最簡單、快捷的方式，不會發出「叮」的提示音。

一款簡單、可自訂的工具，將滑鼠游標移到 Windows 工作列上，捲動滑鼠滾輪即可調整音量。

### 功能

將滑鼠游標移到工作列上：

- **向上/向下捲動：** 以 5% 為單位調整音量。
- **ALT + 向上/向下捲動：** 以 1% 為單位調整音量。
- **CTRL + 向下/向上捲動：** 靜音/取消靜音。
- **SHIFT + 向上/向下捲動：** 切換播放裝置。

ALT 預設啟用。可在設定中啟用 CTRL 和 SHIFT。音量步進值可自訂；預設情況下，音量低於 10% 時，滾輪以 1% 為單位調整。

已確認可在執行 64 位元 Windows 11 的 Intel/AMD 電腦（x86 架構）上，透過 HDMI 調整電視音量。

### 音量控制

![原版音量控制動畫](https://raw.githubusercontent.com/dvingerh/tb-vol-scroll/master/Images/gif_volumebar.gif)

### 設定

在系統匣圖示按右鍵，可存取播放裝置、音量混音程式、音量滑桿及外觀設定。

在 **選項 → 設定 → 語言** 中選擇六種介面語言之一，再按 **套用**。翻譯仍待人工審閱。

### 下載與需求

[下載可攜式 ZIP](https://github.com/shrill3713/tb-vol-scroll-2/releases)。

需要 **64 位元 Windows 11 與 .NET Framework 4.8.1**。

已確認可在執行 64 位元 Windows 11 的 Intel/AMD 電腦（x86 架構）上使用。不支援 ARM，但在某些設定下可能可以執行。如果您嘗試在 ARM 上使用，請透過 [GitHub Issues](https://github.com/shrill3713/tb-vol-scroll-2/issues) 分享使用體驗。

音量控制可離線使用。只有手動檢查更新時才需要網際網路連線。

解壓縮 ZIP 並執行 `tb-vol-scroll-2.exe`。請先結束原版程式。無須安裝。

### 致謝

這是 **Dirk Vingerhoeds** 開發的 [tb-vol-scroll](https://github.com/dvingerh/tb-vol-scroll) 的非官方多語言延續版本，採用 [MIT 授權](../LICENSE)。

感謝 Franz Alex Gaisie-Essilfie 提供 [Taskbar.cs](https://gist.github.com/franzalex/e747e6b318ab8f328aa02301f25ec534)，以及 umaranis 提供 [CustomFontDialog](https://github.com/umaranis/CustomFontDialog)。
