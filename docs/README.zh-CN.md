# tb-vol-scroll-2

[English](../README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-TW.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Русский](README.ru.md)

在 Windows 上静默调节音量的最简单、快捷方式，不会发出“叮”的提示音。

一款简单、可自定义的工具，将鼠标指针移到 Windows 任务栏上，滚动鼠标滚轮即可调节音量。

### 功能

将鼠标指针移到任务栏上：

- **向上/向下滚动：** 以 5% 为单位调节音量。
- **ALT + 向上/向下滚动：** 以 1% 为单位调节音量。
- **CTRL + 向下/向上滚动：** 静音/取消静音。
- **SHIFT + 向上/向下滚动：** 切换播放设备。

ALT 默认启用。可在设置中启用 CTRL 和 SHIFT。音量步长可自定义；默认情况下，音量低于 10% 时，滚轮以 1% 为单位调节。

已确认可在运行 64 位 Windows 11 的 Intel/AMD 电脑（x86 架构）上，通过 HDMI 调节电视音量。

### 音量控制

![原版音量控制动画](https://raw.githubusercontent.com/dvingerh/tb-vol-scroll/master/Images/gif_volumebar.gif)

### 设置

右键点击托盘图标，可访问播放设备、音量混音器、音量滑块及外观设置。

在 **选项 → 设置 → 语言** 中选择六种界面语言之一，然后点击 **应用**。翻译仍待人工审核。

### 下载与要求

[下载便携 ZIP](https://github.com/shrill3713/tb-vol-scroll-2/releases)。

需要 **64 位 Windows 11 和 .NET Framework 4.8.1**。

已确认可在运行 64 位 Windows 11 的 Intel/AMD 电脑（x86 架构）上使用。不支持 ARM，但在某些配置上可能可以运行。如果您尝试在 ARM 上使用，请通过 [GitHub Issues](https://github.com/shrill3713/tb-vol-scroll-2/issues) 分享使用体验。

音量控制可离线使用。仅在手动检查更新时需要互联网连接。

解压 ZIP 并运行 `tb-vol-scroll-2.exe`。请先退出原版程序。无需安装。

### 致谢

这是 **Dirk Vingerhoeds** 开发的 [tb-vol-scroll](https://github.com/dvingerh/tb-vol-scroll) 的非官方多语言延续版本，采用 [MIT 许可证](../LICENSE)。

感谢 Franz Alex Gaisie-Essilfie 提供 [Taskbar.cs](https://gist.github.com/franzalex/e747e6b318ab8f328aa02301f25ec534)，以及 umaranis 提供 [CustomFontDialog](https://github.com/umaranis/CustomFontDialog)。
