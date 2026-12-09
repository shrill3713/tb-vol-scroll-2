# tb-vol-scroll-2 — Multilingual

在 Windows 上静默调节音量的最简单、快捷方式，不会发出“叮”的提示音。

[English](../README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-TW.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Русский](README.ru.md)

这是 [dvingerh/tb-vol-scroll](https://github.com/dvingerh/tb-vol-scroll) 的非官方多语言延续版本。在 Windows 任务栏上滚动鼠标滚轮即可调节音量。

## 下载与要求

**[下载](https://github.com/shrill3713/tb-vol-scroll-2/releases)** · [Windows 验收清单（英文）](ACCEPTANCE.md) · [4.2.0 发行说明](RELEASE-NOTES-4.2.0.md)

已确认可在运行 64 位 Windows 11 的 Intel/AMD 电脑（x86 架构）上使用。不支持 ARM，但在某些配置上可能可以运行。如果您尝试在 ARM 上使用，请通过 [GitHub Issues](https://github.com/shrill3713/tb-vol-scroll-2/issues) 分享使用体验。

需要 **Windows 11 和 .NET Framework 4.8.1**。下载便携 ZIP，完整解压到可写文件夹，运行 **`tb-vol-scroll-2.exe`**。请保留所有随附文件，并先退出原版程序。无需安装。

## 使用方法

- 在任务栏上滚动鼠标滚轮调节音量。
- **Alt + 滚轮**以 1% 为单位调节音量，默认启用。可在设置中启用 **Ctrl** 静音/取消静音及 **Shift** 切换设备。保留已保存的偏好；若之前禁用了 Alt，请手动启用一次。
- 右键点击托盘图标，可打开播放设备、Windows 音量混音器、音量滑块及外观和行为设置。
- 如需登录时启动，打开“选项 → 打开启动目录”，为已解压的程序创建快捷方式。`trayless` 参数可隐藏托盘图标。

## 语言

打开“选项 → 设置 → 语言”，选择 English、简体中文、繁體中文、日本語、한국어 或 Русский，然后点击“应用”。界面立即更新，并保存选择。关闭设置时未应用的更改会丢弃；恢复默认值后应用会切换为英语。缺失、空白或不支持的翻译回退为英语。

设备名称、字体名称和 Windows 系统对话框由 Windows 决定。翻译为草稿，欢迎反馈措辞。

## 设置与更新

此分支使用独立设置，首次启动使用默认值，不导入或修改原版偏好设置。用户点击检查更新时，仅访问此分支的 GitHub 稳定版本。更新需手动进行：打开发行页面、退出程序并替换解压文件。程序不会下载或替换可执行文件。离线检查不影响正常使用。

## 致谢

原作者：**Dirk Vingerhoeds**。保留上游历史和 [MIT 许可证](../LICENSE)。另感谢 Franz Alex Gaisie-Essilfie 的 Taskbar.cs、umaranis 的 CustomFontDialog，以及 AudioSwitcher 和 MouseKeyHook 项目。随附组件的声明保留在发行包中。

[构建与翻译贡献说明（英文）](DEVELOPMENT.md)。
