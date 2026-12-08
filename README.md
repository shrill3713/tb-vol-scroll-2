# tb-vol-scroll-2 — Multilingual

[English](README.md) · [简体中文](docs/README.zh-CN.md) · [繁體中文](docs/README.zh-TW.md) · [日本語](docs/README.ja.md) · [한국어](docs/README.ko.md) · [Русский](docs/README.ru.md)

An unofficial multilingual continuation of [dvingerh/tb-vol-scroll](https://github.com/dvingerh/tb-vol-scroll). Control audio by scrolling over the Windows taskbar.

## Download and requirements

**[Downloads and candidate builds](https://github.com/shrill3713/tb-vol-scroll-2/releases)** · [Windows acceptance checklist](docs/ACCEPTANCE.md) · [4.2.0 release notes](docs/RELEASE-NOTES-4.2.0.md)

Version 4.2.0 is a candidate until Intel and ARM acceptance testing passes. Native x64 and ARM64 are release targets; compilation alone does not verify support.

Requires **Windows 11 and .NET Framework 4.8.1**. Download the portable ZIP, extract all files to a writable folder, and run **`tb-vol-scroll-2.exe`**. Keep its companion files together. Close the original app before running this fork. No installer is needed.

## Use

- Scroll over the taskbar to adjust volume.
- **Alt + scroll** adjusts volume in 1% steps and is enabled by default. Enable optional **Ctrl** mute/unmute and **Shift** device switching in Configuration. Saved preferences are preserved; enable Alt once if it was previously saved as disabled.
- Right-click the tray icon for playback devices, Windows volume mixer, volume slider, and appearance/behavior settings.
- For launch at sign-in, use **Options → Open Startup Directory** and create a shortcut to the extracted executable. The `trayless` argument hides the tray icon.

## Languages

Open **Options → Configuration → Language**, select **English, 简体中文, 繁體中文, 日本語, 한국어, or Русский**, then click **Apply**. Open application controls refresh immediately and the choice is saved. Unapplied changes are discarded when closing; Restore defaults selects English after Apply. Missing, blank, or unsupported translations fall back to English.

Device/font names and Windows-owned dialogs follow Windows. Translations are drafts; wording corrections are welcome.

## Settings and updates

This fork uses separate settings and starts with defaults. It does not import or alter the original app’s preferences. **Check For Updates** contacts only this fork’s GitHub stable releases when requested. Updates are manual: open the release page, close the app, and replace the extracted files. No executable is downloaded or replaced by the app. Offline checks leave normal operation available.

## Credits

Original application: **Dirk Vingerhoeds**. Retains the [MIT license](LICENSE) and upstream history. Thanks to [Taskbar.cs by Franz Alex Gaisie-Essilfie](https://gist.github.com/franzalex/e747e6b318ab8f328aa02301f25ec534) and [CustomFontDialog by umaranis](https://github.com/umaranis/CustomFontDialog). Bundled AudioSwitcher and MouseKeyHook retain their respective notices in the distribution.

[Build and translation contribution instructions](docs/DEVELOPMENT.md).
