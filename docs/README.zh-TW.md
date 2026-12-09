# tb-vol-scroll-2 — Multilingual

在 Windows 上靜默調整音量最簡單、快捷的方式，不會發出「叮」的提示音。

[English](../README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-TW.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Русский](README.ru.md)

這是 [dvingerh/tb-vol-scroll](https://github.com/dvingerh/tb-vol-scroll) 的非官方多語言延續版本。在 Windows 工作列上捲動滑鼠滾輪即可調整音量。

## 下載與需求

**[下載](https://github.com/shrill3713/tb-vol-scroll-2/releases)** · [Windows 驗收清單（英文）](ACCEPTANCE.md) · [4.2.0 發行說明](RELEASE-NOTES-4.2.0.md)

已確認可在執行 64 位元 Windows 11 的 Intel/AMD 電腦（x86 架構）上使用。不支援 ARM，但在某些設定下可能可以執行。如果您嘗試在 ARM 上使用，請透過 [GitHub Issues](https://github.com/shrill3713/tb-vol-scroll-2/issues) 分享使用體驗。

需要 **Windows 11 與 .NET Framework 4.8.1**。下載可攜式 ZIP，完整解壓縮至可寫入的資料夾，執行 **`tb-vol-scroll-2.exe`**。請保留所有隨附檔案，並先結束原版程式。無須安裝。

## 使用方式

- 在工作列上捲動滑鼠滾輪調整音量。
- **Alt + 滾輪**以 1% 為單位調整音量，預設啟用。可在設定中啟用 **Ctrl** 靜音/取消靜音及 **Shift** 切換裝置。保留已儲存的偏好；若先前停用了 Alt，請手動啟用一次。
- 在系統匣圖示按右鍵，可開啟播放裝置、Windows 音量混音程式、音量滑桿及外觀與行為設定。
- 若要登入時啟動，開啟「選項 → 開啟啟動資料夾」，為已解壓縮的程式建立捷徑。`trayless` 參數可隱藏系統匣圖示。

## 語言

開啟「選項 → 設定 → 語言」，選擇 English、简体中文、繁體中文、日本語、한국어 或 Русский，再按「套用」。介面立即更新，並儲存選擇。關閉設定時會捨棄未套用的變更；還原預設值並套用後會選擇英語。缺漏、空白或不支援的翻譯會回退為英語。

裝置名稱、字型名稱及 Windows 系統對話方塊由 Windows 決定。翻譯為草稿，歡迎提供措辭修正。

## 設定與更新

此分支使用獨立設定，首次啟動採用預設值，不匯入或修改原版偏好設定。使用者按下檢查更新時，只會存取此分支的 GitHub 穩定版本。更新須手動進行：開啟發行頁面、結束程式，再替換解壓縮檔案。程式不會下載或替換執行檔。離線檢查不影響正常使用。

## 致謝

原作者：**Dirk Vingerhoeds**。保留上游歷史與 [MIT 授權](../LICENSE)。另感謝 Franz Alex Gaisie-Essilfie 的 Taskbar.cs、umaranis 的 CustomFontDialog，以及 AudioSwitcher 和 MouseKeyHook 專案。隨附元件的聲明保留於發行套件。

[建置與翻譯貢獻說明（英文）](DEVELOPMENT.md)。
