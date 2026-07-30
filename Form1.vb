Imports System.Diagnostics
Imports System.IO
Imports System.Net.Http
Imports System.Text
Imports System.Text.Json

Public Class Form1

    Private Shared ReadOnly Http As New HttpClient()
    Private _currentYtDlpVersion As String = ""
    Private _latestYtDlpVersion As String = ""

    Private Class ProcessResult
        Public Property ExitCode As Integer
        Public Property StandardOutput As String = ""
        Public Property StandardError As String = ""
    End Class

    Private Async Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If String.IsNullOrWhiteSpace(TextBox1.Text) Then
            TextBox1.Text = Path.Combine(Application.StartupPath, "Downloads")
        End If

        Http.DefaultRequestHeaders.UserAgent.ParseAdd("Music-Download-Portable/1.1")
        Await RefreshLocalVersionAsync()
        UpdateDependencyStatus()
    End Sub

    Private Async Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim savePath As String = TextBox1.Text.Trim()
        Dim url As String = TextBox2.Text.Trim()

        If savePath = "" OrElse url = "" Then
            AppendLog("請輸入儲存目錄與網址。")
            Return
        End If

        Dim ytdlpPath = GetToolPath("yt-dlp.exe")
        Dim denoPath = GetToolPath("deno.exe")
        Dim ffmpegPath = GetToolPath("ffmpeg.exe")

        If Not File.Exists(ytdlpPath) Then
            AppendLog("找不到 yt-dlp.exe，請先建立完整的 portable 版本。")
            Return
        End If
        If Not File.Exists(denoPath) Then
            AppendLog("找不到 deno.exe。YouTube 現在需要 JavaScript runtime，請先建立完整的 portable 版本。")
            Return
        End If
        If Not File.Exists(ffmpegPath) Then
            AppendLog("找不到 ffmpeg.exe，無法轉換成 MP3。")
            Return
        End If

        Try
            Directory.CreateDirectory(savePath)
        Catch ex As Exception
            AppendLog("無法建立下載目錄：" & ex.Message)
            Return
        End Try

        SetBusy(True)
        AppendLog("開始下載...")

        Dim arguments As New List(Of String) From {
            "--no-playlist",
            "--js-runtimes", "deno:" & denoPath,
            "--ffmpeg-location", Application.StartupPath,
            "-f", "bestaudio/best",
            "--extract-audio",
            "--audio-format", "mp3",
            "--audio-quality", "192K",
            "-o", "%(title)s.%(ext)s",
            url
        }

        Try
            Dim result = Await RunProcessAsync(ytdlpPath, arguments, savePath, True)
            If result.ExitCode = 0 Then
                AppendLog("下載完成！")
            Else
                AppendLog($"下載失敗（錯誤代碼 {result.ExitCode}）。請查看上方錯誤訊息。")
            End If
        Catch ex As Exception
            AppendLog("無法執行下載：" & ex.Message)
        Finally
            SetBusy(False)
        End Try
    End Sub

    Private Sub ButtonBrowseFolder_Click(sender As Object, e As EventArgs) Handles ButtonBrowseFolder.Click
        Using dialog As New FolderBrowserDialog()
            dialog.Description = "選擇 MP3 下載目錄"
            dialog.UseDescriptionForTitle = True
            dialog.ShowNewFolderButton = True

            Dim currentPath = TextBox1.Text.Trim()
            If Directory.Exists(currentPath) Then
                dialog.InitialDirectory = currentPath
            Else
                dialog.InitialDirectory = Application.StartupPath
            End If

            If dialog.ShowDialog(Me) = DialogResult.OK Then
                TextBox1.Text = dialog.SelectedPath
            End If
        End Using
    End Sub

    Private Async Sub ButtonCheckUpdate_Click(sender As Object, e As EventArgs) Handles ButtonCheckUpdate.Click
        SetBusy(True)
        LabelLatestVersion.Text = "最新版：檢查中..."

        Try
            _latestYtDlpVersion = Await GetLatestYtDlpVersionAsync()
            LabelLatestVersion.Text = "最新版：" & _latestYtDlpVersion
            Await RefreshLocalVersionAsync()

            If VersionsMatch(_currentYtDlpVersion, _latestYtDlpVersion) Then
                AppendLog("yt-dlp 已經是最新版。")
            Else
                AppendLog($"發現新版 yt-dlp：{_currentYtDlpVersion} → {_latestYtDlpVersion}")
            End If
        Catch ex As Exception
            LabelLatestVersion.Text = "最新版：檢查失敗"
            AppendLog("無法檢查 yt-dlp 更新：" & ex.Message)
        Finally
            SetBusy(False)
        End Try
    End Sub

    Private Async Sub ButtonUpdateYtDlp_Click(sender As Object, e As EventArgs) Handles ButtonUpdateYtDlp.Click
        Dim ytdlpPath = GetToolPath("yt-dlp.exe")
        If Not File.Exists(ytdlpPath) Then
            AppendLog("找不到 yt-dlp.exe，無法更新。")
            Return
        End If

        SetBusy(True)
        AppendLog("正在更新 yt-dlp...")

        Try
            Dim result = Await RunProcessAsync(
                ytdlpPath,
                New String() {"--update-to", "stable"},
                Application.StartupPath,
                True)

            Await RefreshLocalVersionAsync()
            If result.ExitCode = 0 Then
                AppendLog("yt-dlp 更新完成。")
            Else
                AppendLog($"yt-dlp 更新失敗（錯誤代碼 {result.ExitCode}）。")
            End If
        Catch ex As Exception
            AppendLog("無法更新 yt-dlp：" & ex.Message)
        Finally
            SetBusy(False)
        End Try
    End Sub

    Private Async Function RefreshLocalVersionAsync() As Task
        Dim ytdlpPath = GetToolPath("yt-dlp.exe")
        If Not File.Exists(ytdlpPath) Then
            _currentYtDlpVersion = ""
            LabelCurrentVersion.Text = "目前版本：找不到 yt-dlp.exe"
            Return
        End If

        Try
            Dim result = Await RunProcessAsync(
                ytdlpPath,
                New String() {"--version"},
                Application.StartupPath,
                False)

            _currentYtDlpVersion = result.StandardOutput.Trim()
            If result.ExitCode = 0 AndAlso _currentYtDlpVersion <> "" Then
                LabelCurrentVersion.Text = "目前版本：" & _currentYtDlpVersion
            Else
                LabelCurrentVersion.Text = "目前版本：讀取失敗"
            End If
        Catch
            _currentYtDlpVersion = ""
            LabelCurrentVersion.Text = "目前版本：讀取失敗"
        End Try
    End Function

    Private Shared Async Function GetLatestYtDlpVersionAsync() As Task(Of String)
        Using response = Await Http.GetAsync("https://api.github.com/repos/yt-dlp/yt-dlp/releases/latest")
            response.EnsureSuccessStatusCode()
            Dim json = Await response.Content.ReadAsStringAsync()
            Using document = JsonDocument.Parse(json)
                Dim tagName = document.RootElement.GetProperty("tag_name").GetString()
                If String.IsNullOrWhiteSpace(tagName) Then
                    Throw New InvalidDataException("GitHub 沒有回傳版本號。")
                End If
                Return tagName.Trim()
            End Using
        End Using
    End Function

    Private Shared Function VersionsMatch(currentVersion As String, latestVersion As String) As Boolean
        Return String.Equals(
            currentVersion.Trim().TrimStart("v"c),
            latestVersion.Trim().TrimStart("v"c),
            StringComparison.OrdinalIgnoreCase)
    End Function

    Private Async Function RunProcessAsync(
        executablePath As String,
        arguments As IEnumerable(Of String),
        workingDirectory As String,
        showOutput As Boolean) As Task(Of ProcessResult)

        Dim psi As New ProcessStartInfo With {
            .FileName = executablePath,
            .WorkingDirectory = workingDirectory,
            .UseShellExecute = False,
            .RedirectStandardOutput = True,
            .RedirectStandardError = True,
            .CreateNoWindow = True,
            .StandardOutputEncoding = Encoding.UTF8,
            .StandardErrorEncoding = Encoding.UTF8
        }

        For Each argument In arguments
            psi.ArgumentList.Add(argument)
        Next

        Using proc As New Process With {.StartInfo = psi}
            proc.Start()

            Dim outputTask = ReadStreamAsync(proc.StandardOutput, showOutput)
            Dim errorTask = ReadStreamAsync(proc.StandardError, showOutput)

            Await proc.WaitForExitAsync()

            Return New ProcessResult With {
                .ExitCode = proc.ExitCode,
                .StandardOutput = Await outputTask,
                .StandardError = Await errorTask
            }
        End Using
    End Function

    Private Async Function ReadStreamAsync(reader As StreamReader, showOutput As Boolean) As Task(Of String)
        Dim output As New StringBuilder()

        While True
            Dim line = Await reader.ReadLineAsync()
            If line Is Nothing Then Exit While
            output.AppendLine(line)
            If showOutput Then AppendLog(line)
        End While

        Return output.ToString()
    End Function

    Private Sub AppendLog(message As String)
        If TextBox3.InvokeRequired Then
            TextBox3.Invoke(Sub() AppendLog(message))
            Return
        End If

        TextBox3.AppendText(message & Environment.NewLine)
        TextBox3.SelectionStart = TextBox3.TextLength
        TextBox3.ScrollToCaret()
    End Sub

    Private Sub UpdateDependencyStatus()
        Dim denoStatus = If(File.Exists(GetToolPath("deno.exe")), "Deno ✓", "Deno ✗")
        Dim ffmpegStatus = If(File.Exists(GetToolPath("ffmpeg.exe")), "FFmpeg ✓", "FFmpeg ✗")
        LabelDependencies.Text = $"Portable 元件：{denoStatus}　{ffmpegStatus}"
    End Sub

    Private Sub SetBusy(isBusy As Boolean)
        Button1.Enabled = Not isBusy
        ButtonBrowseFolder.Enabled = Not isBusy
        ButtonCheckUpdate.Enabled = Not isBusy
        ButtonUpdateYtDlp.Enabled = Not isBusy
        UseWaitCursor = isBusy
    End Sub

    Private Shared Function GetToolPath(fileName As String) As String
        Return Path.Combine(Application.StartupPath, fileName)
    End Function

End Class
