[CmdletBinding()]
param(
    [string]$Runtime = "win-x64",
    [string]$FfmpegDirectory = ""
)

$ErrorActionPreference = "Stop"
$projectRoot = $PSScriptRoot
$outputDirectory = Join-Path $projectRoot "Portable"
$cacheDirectory = Join-Path $projectRoot ".portable-cache"
$denoArchive = Join-Path $cacheDirectory "deno-x86_64-pc-windows-msvc.zip"
$ffmpegArchive = Join-Path $cacheDirectory "ffmpeg-release-essentials.zip"
$ffmpegExtractDirectory = Join-Path $cacheDirectory "ffmpeg-release-essentials"

New-Item -ItemType Directory -Force -Path $outputDirectory | Out-Null
New-Item -ItemType Directory -Force -Path $cacheDirectory | Out-Null

function Download-LatestFile {
    param(
        [Parameter(Mandatory = $true)]
        [string]$Uri,
        [Parameter(Mandatory = $true)]
        [string]$Destination
    )

    Write-Host "Downloading $Uri"
    Invoke-WebRequest -UseBasicParsing -Uri $Uri -OutFile $Destination
}

Write-Host "Publishing self-contained application..."
dotnet publish (Join-Path $projectRoot "Music_Download.vbproj") `
    --configuration Release `
    --runtime $Runtime `
    --self-contained true `
    --output $outputDirectory `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:EnableCompressionInSingleFile=true `
    -p:DebugType=None

Download-LatestFile `
    -Uri "https://github.com/yt-dlp/yt-dlp/releases/latest/download/yt-dlp.exe" `
    -Destination (Join-Path $outputDirectory "yt-dlp.exe")

Download-LatestFile `
    -Uri "https://github.com/denoland/deno/releases/latest/download/deno-x86_64-pc-windows-msvc.zip" `
    -Destination $denoArchive
Expand-Archive -LiteralPath $denoArchive -DestinationPath $outputDirectory -Force

if ([string]::IsNullOrWhiteSpace($FfmpegDirectory)) {
    Download-LatestFile `
        -Uri "https://www.gyan.dev/ffmpeg/builds/ffmpeg-release-essentials.zip" `
        -Destination $ffmpegArchive

    New-Item -ItemType Directory -Force -Path $ffmpegExtractDirectory | Out-Null
    Expand-Archive -LiteralPath $ffmpegArchive -DestinationPath $ffmpegExtractDirectory -Force

    $ffmpeg = Get-ChildItem -LiteralPath $ffmpegExtractDirectory -Recurse -File -Filter "ffmpeg.exe" |
        Select-Object -First 1
}
else {
    $resolvedFfmpegDirectory = (Resolve-Path -LiteralPath $FfmpegDirectory).Path
    $ffmpeg = Get-Item -LiteralPath (Join-Path $resolvedFfmpegDirectory "ffmpeg.exe")
}

if ($null -eq $ffmpeg) {
    throw "The downloaded FFmpeg archive did not contain ffmpeg.exe."
}

Copy-Item -LiteralPath $ffmpeg.FullName -Destination (Join-Path $outputDirectory "ffmpeg.exe") -Force

$unusedFfprobe = Join-Path $outputDirectory "ffprobe.exe"
if (Test-Path -LiteralPath $unusedFfprobe) {
    Remove-Item -LiteralPath $unusedFfprobe -Force
}

$requiredFiles = @(
    "Music_Download.exe",
    "yt-dlp.exe",
    "deno.exe",
    "ffmpeg.exe"
)

foreach ($fileName in $requiredFiles) {
    $filePath = Join-Path $outputDirectory $fileName
    if (-not (Test-Path -LiteralPath $filePath)) {
        throw "Portable build is incomplete. Missing: $fileName"
    }
}

Write-Host ""
Write-Host "Portable build completed:"
Write-Host $outputDirectory
