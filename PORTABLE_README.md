# YouTube 音樂下載 Portable

## 使用方式

執行 `build_portable.ps1` 後，完整程式會產生在：

`Portable`

將整個 `Portable` 資料夾複製到另一台 64 位元 Windows 電腦或 USB
隨身碟即可使用。目標電腦不需要預先安裝 .NET、Python、yt-dlp、Deno 或 FFmpeg。

資料夾內必須保留：

- `Music_Download.exe`
- `yt-dlp.exe`
- `deno.exe`
- `ffmpeg.exe`

預設音樂會儲存在程式旁邊的 `Downloads` 資料夾。

## 更新 yt-dlp

程式啟動後會顯示目前 yt-dlp 版本：

- 「檢查最新版」只查詢 GitHub，不會修改任何檔案。
- 「更新 yt-dlp」會將 portable 資料夾內的 `yt-dlp.exe` 更新到 stable 最新版。

更新需要網路連線，而且 portable 資料夾必須可寫入。

## 重新建立 portable 版本

在專案目錄開啟 PowerShell：

```powershell
powershell -ExecutionPolicy Bypass -File .\build_portable.ps1
```

建置程序會下載官方最新版 yt-dlp、Deno 和 FFmpeg，並建立不依賴系統 .NET
Runtime 的 64 位元 Windows self-contained 應用程式。

如果電腦上已有包含 `ffmpeg.exe` 的資料夾，也可以避免重新下載：

```powershell
powershell -ExecutionPolicy Bypass -File .\build_portable.ps1 -FfmpegDirectory C:\ffmpeg
```
