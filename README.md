# YouTube 音樂下載 Portable（繁體中文版）

[繁體中文](README.md) | [English](README.en.md)

免安裝的 Windows 圖形介面工具：貼上 YouTube 影片網址，即可取得最佳可用音訊，
並轉換成相容性良好的 192 kbps MP3。

[下載最新版 Portable ZIP](https://github.com/whyren0324/YouTube-Music-Downloader-Portable-ZH/releases/latest/download/Portable_win-x64.zip)

## 解決什麼問題

使用 yt-dlp 下載 YouTube 音訊通常需要自行安裝並設定命令列工具、FFmpeg、
JavaScript runtime 與輸出參數。YouTube 的播放與驗證方式改變時，使用者也必須
知道如何更新 yt-dlp。

本工具將這些元件放進單一 Portable 資料夾，並提供繁體中文 Windows 介面：

- 不需另外安裝 .NET、Python、yt-dlp、Deno 或 FFmpeg；
- 優先取得 YouTube 當下可提供的最佳來源音訊；
- 統一輸出為實用且相容性高的 192 kbps MP3；
- 可在介面內檢查並更新 yt-dlp；
- 永遠只處理目前這一支影片，不會意外下載整份播放清單。

## 操作示範

以下為實際操作介面：

![YouTube 音樂下載 Portable 操作畫面](docs/app-ui.png)

## Before / After

| Before：手動工具鏈 | After：Portable 圖形介面 |
|---|---|
| 分別安裝與設定 yt-dlp、Deno、FFmpeg 和執行環境 | 解壓縮後直接執行 `Music_Download.exe` |
| 記住命令列參數與輸出格式 | 貼上網址、選擇資料夾、按下下載 |
| yt-dlp 過期時手動尋找並替換檔案 | 在程式內檢查版本並更新 |
| 播放清單網址可能意外下載多支影片 | 固定使用單支影片模式 |

## 安裝方式

1. 從 [Releases](https://github.com/whyren0324/YouTube-Music-Downloader-Portable-ZH/releases/latest)
   下載 `Portable_win-x64.zip`。
2. 將 ZIP 完整解壓縮到一般可寫入的資料夾或 USB 隨身碟。
3. 確認下列檔案位於同一資料夾：
   - `Music_Download.exe`
   - `yt-dlp.exe`
   - `deno.exe`
   - `ffmpeg.exe`
4. 執行 `Music_Download.exe`。

這是 Windows x64 Portable 版本，不需要安裝程序。

## 使用方式

### 下載 MP3

1. 按下 **瀏覽…**，選擇 MP3 儲存目錄。
2. 貼上單支 YouTube 影片網址。
3. 按下 **下載 MP3**。
4. 等待完成訊息，再到指定資料夾取得 MP3。

### 檢查及更新 yt-dlp

1. 啟動後確認畫面上的目前版本。
2. 按下 **檢查最新版**；此動作只會查詢版本，不會修改檔案。
3. 如果顯示有新版，按下 **更新 yt-dlp**。
4. 更新完成後，程式會重新顯示目前版本。

更新期間需要網路連線，而且 Portable 資料夾必須可寫入。

### 為什麼是 192 kbps，而不是 320 kbps？

程式先下載 YouTube 可提供的最佳來源音訊，再轉換成固定 192 kbps MP3。
將已經過壓縮的來源重新編碼成 320 kbps，不會補回不存在的聲音細節，通常只會
增加檔案大小。若有特殊需求，可在 [`Form1.vb`](Form1.vb) 修改
`--audio-quality` 參數。

## 從原始碼建置

需求：

- Windows
- .NET 8 SDK
- PowerShell

```powershell
git clone https://github.com/whyren0324/YouTube-Music-Downloader-Portable-ZH.git
cd YouTube-Music-Downloader-Portable-ZH
powershell -ExecutionPolicy Bypass -File .\build_portable.ps1
```

腳本會建立 self-contained Windows x64 主程式，並下載官方 yt-dlp、Deno 與
FFmpeg，成品位於 `Portable` 資料夾。進階選項請參考
[`PORTABLE_README.md`](PORTABLE_README.md)。

## Roadmap

- 持續因應 YouTube 與 yt-dlp 的相容性變更。
- 改善常見下載失敗的診斷與復原提示。
- 增加 Portable 發行檔的自動化 smoke test 與 checksum 驗證。
- 評估可選的輸出格式與品質設定，同時避免誤導來源音質。
- 改善鍵盤操作、螢幕閱讀器標籤與高 DPI 顯示。

Roadmap 是規劃方向，不代表已承諾發行日期。

## Todo

- [ ] 在 CI 中驗證 Portable 資料夾的必要檔案。
- [ ] 為版本檢查與更新失敗增加可重試提示。
- [ ] 增加更多無效網址與受限制影片的錯誤處理測試。
- [ ] 將常見問題與 yt-dlp 疑難排解移至獨立文件。

## 使用與授權提醒

本工具僅供下載你有權保存的內容。使用者應自行確認內容授權，並遵守 YouTube
服務條款與所在地著作權法律。本專案與 YouTube、Google 或 yt-dlp 專案沒有
隸屬或官方合作關係。

本專案採用 [MIT License](LICENSE)。
