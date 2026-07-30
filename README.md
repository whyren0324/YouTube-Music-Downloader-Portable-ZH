# YouTube 音樂下載 Portable（繁體中文版）

一個簡單、免安裝的 Windows YouTube 音樂下載工具。貼上影片網址後，即可下載最佳可取得音訊並轉換成相容性良好的 192 kbps MP3。

[下載最新版 Portable ZIP](https://github.com/whyren0324/YouTube-Music-Downloader-Portable-ZH/releases/latest/download/Portable_win-x64.zip)

![YouTube 音樂下載 Portable 操作畫面](docs/app-ui.png)

## 主要特色

- **完全 Portable**：解壓縮後直接執行，不需要安裝 .NET、Python、yt-dlp、Deno 或 FFmpeg。
- **繁體中文介面**：原始碼完整公開，可依需求修改成其他語言。
- **最佳來源音訊**：優先下載 YouTube 當下可取得的最佳音訊格式。
- **輸出 192 kbps MP3**：兼顧音質、容量與播放器相容性。
- **內建 yt-dlp 版本檢查與更新**：不需要手動尋找或替換 `yt-dlp.exe`。
- **單支影片模式**：YouTube Music Radio 或播放清單網址只下載目前這一支影片，不會意外下載整份清單。

## 為什麼輸出 192 kbps MP3，而不是 320 kbps？

程式會先透過 `bestaudio/best` 取得 YouTube 可提供的最佳來源音訊，再轉換成固定 192 kbps MP3。

YouTube 提供的來源音訊通常沒有真正的 320 kbps MP3 資訊。將已經過壓縮的 YouTube 音訊重新編碼成 320 kbps：

- 不會把原本不存在的聲音細節補回來；
- 不會讓實際音質變成真正的 320 kbps；
- 通常只會增加檔案大小。

因此 192 kbps 是音質、容量與裝置相容性之間較實際的選擇。若有特殊需求，可以在 [`Form1.vb`](Form1.vb) 中修改 `--audio-quality` 參數。

## yt-dlp 是什麼？為什麼需要更新？

[yt-dlp](https://github.com/yt-dlp/yt-dlp) 是本程式用來解析 YouTube 頁面、尋找可下載音訊格式的開源工具。

YouTube 會不定期修改播放器、JavaScript 驗證方式與串流格式。當 yt-dlp 太舊時，常見症狀包括：

- `Requested format is not available`
- 找不到可用音訊格式
- JavaScript runtime 警告
- 原本可以下載的影片突然失敗

這通常不代表 MP3 或 FFmpeg 壞掉，而是 yt-dlp 需要更新以配合 YouTube 的新格式。

### 如何檢查與更新

1. 啟動程式後查看「目前版本」。
2. 按下「檢查最新版」；這個動作只查詢版本，不會修改檔案。
3. 如果畫面顯示有新版，按下「更新 yt-dlp」。
4. 更新完成後，畫面會重新讀取並顯示目前版本。

更新時需要網路連線，而且 Portable 資料夾必須可寫入。程式執行下載或更新期間會暫時停用其他操作按鈕，避免同時修改或使用 `yt-dlp.exe`。

## 使用方式

1. 從 [Releases](https://github.com/whyren0324/YouTube-Music-Downloader-Portable-ZH/releases/latest) 下載 `Portable_win-x64.zip`。
2. 將 ZIP 完整解壓縮到一般可寫入的資料夾或 USB 隨身碟。
3. 執行 `Music_Download.exe`。
4. 按「瀏覽…」選擇 MP3 儲存目錄。
5. 貼上 YouTube 影片網址。
6. 按「下載 MP3」。

Portable 資料夾內的下列檔案必須放在一起：

- `Music_Download.exe`
- `yt-dlp.exe`
- `deno.exe`
- `ffmpeg.exe`

## 原始碼與語系修改

這是 VB.NET WinForms、.NET 8 的繁體中文版。歡迎依需求修改介面文字、預設下載品質與其他行為。

- 主要下載與更新邏輯：[`Form1.vb`](Form1.vb)
- WinForms 介面與中文文字：[`Form1.Designer.vb`](Form1.Designer.vb)
- Portable 建置腳本：[`build_portable.ps1`](build_portable.ps1)

例如要修改成其他語言，可以從 `Form1.Designer.vb` 的按鈕與標籤文字，以及 `Form1.vb` 的狀態／錯誤訊息開始。

## 自行建置

需要 Windows 與 .NET SDK。於專案目錄執行：

```powershell
powershell -ExecutionPolicy Bypass -File .\build_portable.ps1
```

腳本會：

1. 發佈 self-contained、單檔壓縮的 Windows x64 主程式；
2. 下載最新版官方 yt-dlp；
3. 下載 Deno JavaScript runtime；
4. 下載 FFmpeg；
5. 將成品放入 `Portable` 資料夾。

詳細說明請參考 [`PORTABLE_README.md`](PORTABLE_README.md)。

## 使用提醒

本工具僅供下載你有權保存的內容。使用者應自行確認內容授權，並遵守 YouTube 服務條款及所在地的著作權法律。本專案與 YouTube、Google 或 yt-dlp 專案沒有隸屬或官方合作關係。

## English summary

This is a Traditional Chinese, portable Windows GUI for downloading the best available YouTube audio and converting it to a practical 192 kbps MP3. It includes yt-dlp update checking, Deno and FFmpeg, and requires no installation. The VB.NET source is available and the UI strings can be translated or customized.

## License

MIT License
