# tb-vol-scroll-2 — Multilingual 4.2.0

Candidate: native Windows acceptance on Intel and ARM is pending. This is an unofficial continuation of [dvingerh/tb-vol-scroll](https://github.com/dvingerh/tb-vol-scroll).

## English

- RC2: Alt + scroll fine tuning (1% steps) is enabled by default and by Restore defaults. Existing saved preferences are preserved.
- Adds English, Simplified Chinese, Traditional Chinese, Japanese, Korean, and Russian UI choices with saved selection and English fallback. Draft translations welcome corrections.
- Targets native x64 and ARM64 on Windows 11 with .NET Framework 4.8.1. Fixes pointer-sized Windows interop; native execution requires acceptance results.
- Preserves taskbar volume scrolling, optional Ctrl/Alt/Shift actions, device selection, tray icon, and appearance settings.
- Download the portable ZIP, extract all files, and run `tb-vol-scroll-2.exe`. Close the original app first. Settings are separate and start with defaults.
- Update checks use this fork’s stable GitHub releases. Open the release page, close the app, and replace files manually; there is no self-updater.
- Preserves original-author credit, upstream history, and MIT licensing. See the README for usage and component notices.

## 简体中文

- RC2：Alt + 滚轮以 1% 为单位精细调节，默认启用，恢复默认值时也启用。保留已保存的偏好设置。
- 提供英语、简体中文、繁体中文、日语、韩语和俄语界面，保存语言选择，缺失翻译回退为英语。翻译为草稿，欢迎修正。
- 目标为 Windows 11 上的原生 x64 和 ARM64，需要 .NET Framework 4.8.1。修复指针大小相关的 Windows 调用；原生运行仍需验收。
- 保留任务栏音量滚动、可选 Ctrl/Alt/Shift 操作、设备选择、托盘图标和外观设置。
- 下载并完整解压便携 ZIP，先退出原版，再运行 `tb-vol-scroll-2.exe`。使用独立设置，首次启动采用默认值。
- 更新检查仅查询此分支的 GitHub 稳定版本。打开发行页面、退出程序并手动替换文件；不自动更新。
- 保留原作者署名、上游历史及 MIT 许可证。使用方法与组件声明请参阅 README。

## 繁體中文

- RC2：Alt + 滾輪以 1% 為單位精細調整，預設啟用，還原預設值時也啟用。保留已儲存的偏好設定。
- 提供英語、簡體中文、繁體中文、日語、韓語與俄語介面，儲存語言選擇，缺漏翻譯回退為英語。翻譯為草稿，歡迎修正。
- 目標為 Windows 11 上的原生 x64 與 ARM64，需要 .NET Framework 4.8.1。修正指標大小相關的 Windows 呼叫；原生執行仍須驗收。
- 保留工作列音量捲動、選用 Ctrl/Alt/Shift 操作、裝置選擇、系統匣圖示及外觀設定。
- 下載並完整解壓縮可攜式 ZIP，先結束原版，再執行 `tb-vol-scroll-2.exe`。使用獨立設定，首次啟動採用預設值。
- 更新檢查只查詢此分支的 GitHub 穩定版本。開啟發行頁面、結束程式並手動替換檔案；不自動更新。
- 保留原作者署名、上游歷史及 MIT 授權。使用方式與元件聲明請參閱 README。

## 日本語

- RC2: Alt + ホイールの 1% 刻み調整を既定で有効にしました。既定値への復元でも有効になります。保存済みの設定は維持されます。
- 英語、簡体字中国語、繁体字中国語、日本語、韓国語、ロシア語に対応。選択を保存し、翻訳がない場合は英語を使います。翻訳は草案で、修正を歓迎します。
- Windows 11 のネイティブ x64・ARM64 を対象とし、.NET Framework 4.8.1 が必要です。ポインターサイズに関する Windows 呼び出しを修正しました。ネイティブ実行は動作確認待ちです。
- 音量スクロール、任意の Ctrl/Alt/Shift 操作、デバイス選択、トレイアイコン、外観設定を維持します。
- ポータブル ZIP をすべて展開し、元のアプリを終了して `tb-vol-scroll-2.exe` を実行します。設定は別に保存され、初回は既定値です。
- このフォークの GitHub 安定版だけを確認します。リリースページを開き、アプリを終了してファイルを手動で置換します。自動更新はありません。
- 原作者への謝辞、上流の履歴、MIT ライセンスを保持します。使い方と部品の通知は README を参照してください。

## 한국어

- RC2: Alt + 스크롤의 1% 단위 조절을 기본으로 켰습니다. 기본값 복원 시에도 켜집니다. 저장된 설정은 유지됩니다.
- 영어, 간체 중국어, 번체 중국어, 일본어, 한국어, 러시아어를 제공합니다. 선택을 저장하며 누락된 번역은 영어로 표시합니다. 번역은 초안이며 수정을 환영합니다.
- Windows 11의 네이티브 x64 및 ARM64를 목표로 하며 .NET Framework 4.8.1이 필요합니다. 포인터 크기 관련 Windows 호출을 수정했습니다. 네이티브 실행은 검증 대기 중입니다.
- 음량 스크롤, 선택적 Ctrl/Alt/Shift 동작, 장치 선택, 트레이 아이콘 및 모양 설정을 유지합니다.
- 포터블 ZIP 전체를 풀고 기존 앱을 종료한 뒤 `tb-vol-scroll-2.exe`를 실행하세요. 별도 설정을 사용하며 처음에는 기본값으로 시작합니다.
- 이 포크의 GitHub 정식 릴리스만 확인합니다. 릴리스 페이지를 열고 앱을 종료한 뒤 파일을 수동으로 교체하세요. 자동 업데이트는 없습니다.
- 원작자 표시, 원본 이력 및 MIT 라이선스를 유지합니다. 사용법과 구성 요소 고지는 README를 참조하세요.

## Русский

- RC2: точная регулировка Alt + прокрутка с шагом 1% включена по умолчанию и при сбросе настроек. Сохранённые предпочтения сохраняются.
- Добавлены английский, упрощённый и традиционный китайский, японский, корейский и русский языки. Выбор сохраняется; отсутствующие переводы заменяются английским. Переводы предварительные, исправления приветствуются.
- Цель — нативное выполнение x64 и ARM64 на Windows 11 с .NET Framework 4.8.1. Исправлены вызовы Windows с неверным размером указателей; нативная работа ожидает проверки.
- Сохранены регулировка колёсиком, необязательные действия Ctrl/Alt/Shift, выбор устройств, значок в трее и оформление.
- Распакуйте переносимый ZIP целиком, закройте оригинал и запустите `tb-vol-scroll-2.exe`. Настройки отдельные, при первом запуске используются значения по умолчанию.
- Проверяются только стабильные выпуски этого форка на GitHub. Откройте страницу выпусков, закройте приложение и замените файлы вручную. Автоматической замены нет.
- Сохранены сведения об авторе, исходная история и лицензия MIT. Инструкции и уведомления о компонентах приведены в README.
