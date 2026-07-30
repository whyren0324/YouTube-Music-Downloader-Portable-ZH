<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        GroupBox1 = New GroupBox()
        ButtonBrowseFolder = New Button()
        LabelDependencies = New Label()
        ButtonUpdateYtDlp = New Button()
        ButtonCheckUpdate = New Button()
        LabelLatestVersion = New Label()
        LabelCurrentVersion = New Label()
        TextBox3 = New TextBox()
        Button1 = New Button()
        TextBox2 = New TextBox()
        Label2 = New Label()
        Label1 = New Label()
        TextBox1 = New TextBox()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        '
        ' GroupBox1
        '
        GroupBox1.Controls.Add(ButtonBrowseFolder)
        GroupBox1.Controls.Add(LabelDependencies)
        GroupBox1.Controls.Add(ButtonUpdateYtDlp)
        GroupBox1.Controls.Add(ButtonCheckUpdate)
        GroupBox1.Controls.Add(LabelLatestVersion)
        GroupBox1.Controls.Add(LabelCurrentVersion)
        GroupBox1.Controls.Add(TextBox3)
        GroupBox1.Controls.Add(Button1)
        GroupBox1.Controls.Add(TextBox2)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Controls.Add(TextBox1)
        GroupBox1.Location = New Point(12, 12)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(536, 422)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "YouTube 音樂下載"
        '
        ' ButtonBrowseFolder
        '
        ButtonBrowseFolder.Location = New Point(434, 51)
        ButtonBrowseFolder.Name = "ButtonBrowseFolder"
        ButtonBrowseFolder.Size = New Size(90, 25)
        ButtonBrowseFolder.TabIndex = 1
        ButtonBrowseFolder.Text = "瀏覽..."
        ButtonBrowseFolder.UseVisualStyleBackColor = True
        '
        ' LabelDependencies
        '
        LabelDependencies.AutoSize = True
        LabelDependencies.Location = New Point(8, 192)
        LabelDependencies.Name = "LabelDependencies"
        LabelDependencies.Size = New Size(207, 15)
        LabelDependencies.TabIndex = 10
        LabelDependencies.Text = "Portable 元件：Deno ?　FFmpeg ?"
        '
        ' ButtonUpdateYtDlp
        '
        ButtonUpdateYtDlp.Location = New Point(398, 153)
        ButtonUpdateYtDlp.Name = "ButtonUpdateYtDlp"
        ButtonUpdateYtDlp.Size = New Size(126, 31)
        ButtonUpdateYtDlp.TabIndex = 7
        ButtonUpdateYtDlp.Text = "更新 yt-dlp"
        ButtonUpdateYtDlp.UseVisualStyleBackColor = True
        '
        ' ButtonCheckUpdate
        '
        ButtonCheckUpdate.Location = New Point(266, 153)
        ButtonCheckUpdate.Name = "ButtonCheckUpdate"
        ButtonCheckUpdate.Size = New Size(126, 31)
        ButtonCheckUpdate.TabIndex = 6
        ButtonCheckUpdate.Text = "檢查最新版"
        ButtonCheckUpdate.UseVisualStyleBackColor = True
        '
        ' LabelLatestVersion
        '
        LabelLatestVersion.AutoSize = True
        LabelLatestVersion.Location = New Point(266, 215)
        LabelLatestVersion.Name = "LabelLatestVersion"
        LabelLatestVersion.Size = New Size(91, 15)
        LabelLatestVersion.TabIndex = 9
        LabelLatestVersion.Text = "最新版：尚未檢查"
        '
        ' LabelCurrentVersion
        '
        LabelCurrentVersion.AutoSize = True
        LabelCurrentVersion.Location = New Point(8, 215)
        LabelCurrentVersion.Name = "LabelCurrentVersion"
        LabelCurrentVersion.Size = New Size(91, 15)
        LabelCurrentVersion.TabIndex = 8
        LabelCurrentVersion.Text = "目前版本：讀取中"
        '
        ' TextBox3
        '
        TextBox3.Location = New Point(8, 243)
        TextBox3.Multiline = True
        TextBox3.Name = "TextBox3"
        TextBox3.ReadOnly = True
        TextBox3.ScrollBars = ScrollBars.Vertical
        TextBox3.Size = New Size(516, 167)
        TextBox3.TabIndex = 11
        '
        ' Button1
        '
        Button1.Font = New Font("Microsoft JhengHei UI", 11.0F, FontStyle.Bold)
        Button1.Location = New Point(8, 153)
        Button1.Name = "Button1"
        Button1.Size = New Size(242, 31)
        Button1.TabIndex = 4
        Button1.Text = "下載 MP3"
        Button1.UseVisualStyleBackColor = True
        '
        ' TextBox2
        '
        TextBox2.Location = New Point(8, 113)
        TextBox2.Name = "TextBox2"
        TextBox2.PlaceholderText = "貼上 YouTube 影片網址"
        TextBox2.Size = New Size(516, 23)
        TextBox2.TabIndex = 2
        '
        ' Label2
        '
        Label2.AutoSize = True
        Label2.Location = New Point(8, 95)
        Label2.Name = "Label2"
        Label2.Size = New Size(55, 15)
        Label2.TabIndex = 2
        Label2.Text = "影片網址"
        '
        ' Label1
        '
        Label1.AutoSize = True
        Label1.Location = New Point(8, 26)
        Label1.Name = "Label1"
        Label1.Size = New Size(55, 15)
        Label1.TabIndex = 1
        Label1.Text = "下載目錄"
        '
        ' TextBox1
        '
        TextBox1.Location = New Point(8, 52)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(420, 23)
        TextBox1.TabIndex = 0
        '
        ' Form1
        '
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(560, 446)
        Controls.Add(GroupBox1)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "YouTube 音樂下載 Portable"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Button1 As Button
    Friend WithEvents ButtonBrowseFolder As Button
    Friend WithEvents ButtonCheckUpdate As Button
    Friend WithEvents ButtonUpdateYtDlp As Button
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents LabelCurrentVersion As Label
    Friend WithEvents LabelLatestVersion As Label
    Friend WithEvents LabelDependencies As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents TextBox3 As TextBox

End Class
