# tb-vol-scroll-2

[English](README.md) · [简体中文](docs/README.zh-CN.md) · [繁體中文](docs/README.zh-TW.md) · [日本語](docs/README.ja.md) · [한국어](docs/README.ko.md) · [Русский](docs/README.ru.md)

The simplest and quickest way to adjust volume silently on Windows, without the “ding” notification sound.

A simple, customizable utility that lets you adjust volume by scrolling the mouse wheel while your cursor is over the Windows taskbar.

### Functionality

With your cursor over the taskbar:

- **Scroll up/down:** Adjust volume in 5% steps.
- **ALT + scroll up/down:** Adjust volume in 1% steps.
- **CTRL + scroll down/up:** Mute/unmute.
- **SHIFT + scroll up/down:** Switch playback devices.

ALT is enabled by default. Enable CTRL and SHIFT in Configuration. Volume steps are customizable; below 10%, scrolling uses 1% steps by default.

HDMI TV volume adjustment has been confirmed on Intel/AMD PCs (x86-based) running 64-bit Windows 11.

### Volume control

![Original volume-control animation](https://raw.githubusercontent.com/dvingerh/tb-vol-scroll/master/Images/gif_volumebar.gif)

### Settings

Right-click the tray icon for playback devices, volume mixer, volume slider, and appearance settings.

Choose from six interface languages in **Options → Configuration → Language**, then click **Apply**. Translations are awaiting human review.

### Download and requirements

[Download the portable ZIP](https://github.com/shrill3713/tb-vol-scroll-2/releases).

Requires **64-bit Windows 11 and .NET Framework 4.8.1**.

Confirmed on Intel/AMD PCs (x86-based) running 64-bit Windows 11. ARM is not supported, but the app may work on some setups. If you try it on ARM, please share your experience through [GitHub Issues](https://github.com/shrill3713/tb-vol-scroll-2/issues).

Volume control works offline. An internet connection is only needed when you manually check for updates.

Extract the ZIP and run `tb-vol-scroll-2.exe`. Close the original app first. No installation needed.

### Credits

Unofficial multilingual continuation of [tb-vol-scroll](https://github.com/dvingerh/tb-vol-scroll) by **Dirk Vingerhoeds**, under the [MIT license](LICENSE).

Thanks to Franz Alex Gaisie-Essilfie for [Taskbar.cs](https://gist.github.com/franzalex/e747e6b318ab8f328aa02301f25ec534) and umaranis for [CustomFontDialog](https://github.com/umaranis/CustomFontDialog).
