# tb-vol-scroll-2

[English](../README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-TW.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Русский](README.ru.md)

Windowsで「ポン」という通知音を鳴らさず、静かに音量を調整する最も簡単で素早い方法です。

Windowsのタスクバーにカーソルを合わせてマウスホイールを回すだけで音量を調整できる、シンプルでカスタマイズ可能なツールです。

### 機能

カーソルをタスクバーに合わせて操作します：

- **上/下にスクロール：** 音量を5%ずつ調整します。
- **ALT + 上/下にスクロール：** 音量を1%ずつ調整します。
- **CTRL + 下/上にスクロール：** ミュート/ミュート解除。
- **SHIFT + 上/下にスクロール：** 再生デバイスを切り替えます。

ALTは既定で有効です。CTRLとSHIFTは設定で有効にできます。音量の調整幅は変更可能です。既定では、音量が10%未満になると1%ずつ調整します。

64ビット版Windows 11を搭載したIntel/AMD PC（x86系）で、HDMI接続したテレビの音量調整を確認しています。

### 音量調整

![オリジナル版の音量調整アニメーション](https://raw.githubusercontent.com/dvingerh/tb-vol-scroll/master/Images/gif_volumebar.gif)

### 設定

トレイアイコンを右クリックすると、再生デバイス、音量ミキサー、音量スライダー、外観設定を開けます。

**オプション → 設定 → 言語** で6つの表示言語から選び、**適用** をクリックします。翻訳は人による確認待ちです。

### ダウンロードと要件

[ポータブルZIPをダウンロード](https://github.com/shrill3713/tb-vol-scroll-2/releases)。

**64ビット版Windows 11と.NET Framework 4.8.1** が必要です。

64ビット版Windows 11を搭載したIntel/AMD PC（x86系）で動作を確認しています。ARMはサポート対象外ですが、環境によっては動作する場合があります。ARMで試した方は、[GitHub Issues](https://github.com/shrill3713/tb-vol-scroll-2/issues)で使用状況をお知らせください。

音量調整はオフラインで使用できます。インターネット接続は、手動で更新を確認するときだけ必要です。

ZIPを展開し、`tb-vol-scroll-2.exe` を実行します。元のアプリは先に終了してください。インストールは不要です。

### 謝辞

**Dirk Vingerhoeds** による [tb-vol-scroll](https://github.com/dvingerh/tb-vol-scroll) を引き継ぐ非公式の多言語版です。[MITライセンス](../LICENSE)で提供されています。

[Taskbar.cs](https://gist.github.com/franzalex/e747e6b318ab8f328aa02301f25ec534)のFranz Alex Gaisie-Essilfieと、[CustomFontDialog](https://github.com/umaranis/CustomFontDialog)のumaranisに感謝します。
