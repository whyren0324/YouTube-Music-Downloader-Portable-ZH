# YouTube Music Downloader Portable

[繁體中文](README.md) | [English](README.en.md)

A no-install Windows GUI: paste a YouTube video URL to download the best
available audio and convert it to a broadly compatible 192 kbps MP3.

[Download the latest portable ZIP](https://github.com/whyren0324/YouTube-Music-Downloader-Portable-ZH/releases/latest/download/Portable_win-x64.zip)

## Problem

Downloading YouTube audio with yt-dlp normally requires users to install and
configure command-line tools, FFmpeg, a JavaScript runtime, and output options.
When YouTube changes its player or verification flow, users must also know how
to update yt-dlp.

This project bundles those components in one portable folder and provides a
Traditional Chinese Windows interface:

- no separate .NET, Python, yt-dlp, Deno, or FFmpeg installation;
- downloads the best source audio currently offered by YouTube;
- produces practical, widely compatible 192 kbps MP3 files;
- checks and updates yt-dlp from inside the application; and
- always processes one video, avoiding accidental full-playlist downloads.

## Demo

The screenshot below shows the real application interface:

![YouTube Music Downloader Portable interface](docs/app-ui.png)

## Before / After

| Before: manual toolchain | After: portable GUI |
|---|---|
| Install and configure yt-dlp, Deno, FFmpeg, and a runtime separately | Extract one folder and run `Music_Download.exe` |
| Remember command-line options and output formats | Paste a URL, choose a folder, and select Download |
| Find and replace an outdated yt-dlp executable manually | Check and install yt-dlp updates in the application |
| Playlist URLs can accidentally trigger multiple downloads | Single-video mode is always enforced |

## Installation

1. Download `Portable_win-x64.zip` from the
   [latest release](https://github.com/whyren0324/YouTube-Music-Downloader-Portable-ZH/releases/latest).
2. Extract the complete ZIP to a writable folder or USB drive.
3. Keep these files together:
   - `Music_Download.exe`
   - `yt-dlp.exe`
   - `deno.exe`
   - `ffmpeg.exe`
4. Run `Music_Download.exe`.

This is a Windows x64 portable build and has no installer.

## Usage

### Download an MP3

1. Select **Browse…** and choose the MP3 output folder.
2. Paste a single YouTube video URL.
3. Select **Download MP3**.
4. Wait for the completion message, then open the selected output folder.

The application interface itself is currently in Traditional Chinese.

### Check and update yt-dlp

1. Start the application and review the current version.
2. Select **Check latest version**; this only checks and does not modify files.
3. If an update is available, select **Update yt-dlp**.
4. The application reloads and displays the installed version after updating.

Updating requires an internet connection and write access to the portable folder.

### Why 192 kbps instead of 320 kbps?

The application first downloads the best source audio available from YouTube,
then converts it to a fixed 192 kbps MP3. Re-encoding an already compressed
source to 320 kbps cannot restore missing audio detail and usually only makes the
file larger. Advanced users can change the `--audio-quality` argument in
[`Form1.vb`](Form1.vb).

## Build from source

Requirements:

- Windows
- .NET 8 SDK
- PowerShell

```powershell
git clone https://github.com/whyren0324/YouTube-Music-Downloader-Portable-ZH.git
cd YouTube-Music-Downloader-Portable-ZH
powershell -ExecutionPolicy Bypass -File .\build_portable.ps1
```

The script builds a self-contained Windows x64 executable and downloads official
yt-dlp, Deno, and FFmpeg packages. The result is written to `Portable`. See
[`PORTABLE_README.md`](PORTABLE_README.md) for advanced build options.

## Roadmap

- Keep pace with future YouTube and yt-dlp compatibility changes.
- Improve diagnosis and recovery guidance for common download failures.
- Add automated portable-package smoke tests and checksum verification.
- Evaluate optional output formats and quality profiles without overstating
  source quality.
- Improve keyboard navigation, screen-reader labels, and high-DPI display.

Roadmap items are planned directions, not committed release dates.

## Todo

- [ ] Validate required portable files in CI.
- [ ] Add retry guidance for version-check and updater failures.
- [ ] Add tests for invalid URLs and restricted videos.
- [ ] Move common yt-dlp troubleshooting into a dedicated document.

## Responsible use and license

Only download content that you are authorised to save. Users are responsible for
following YouTube's Terms of Service and applicable copyright law. This project
is not affiliated with or endorsed by YouTube, Google, or the yt-dlp project.

Released under the [MIT License](LICENSE).
