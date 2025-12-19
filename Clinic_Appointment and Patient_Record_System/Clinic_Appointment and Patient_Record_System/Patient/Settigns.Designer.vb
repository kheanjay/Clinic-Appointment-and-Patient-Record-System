Imports System.Windows.Forms
Imports System.Drawing

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Settings
    Inherits Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.lblTitle = New Label()
        Me.grpPreferences = New GroupBox()
        Me.chkEnableNotifications = New CheckBox()
        Me.cmbTheme = New ComboBox()
        Me.lblTheme = New Label()
        Me.btnSave = New Button()
        Me.btnCancel = New Button()
        Me.NotifyIcon1 = New NotifyIcon(Me.components)
        Me.Timer1 = New Timer(Me.components)
        Me.grpPreferences.SuspendLayout()
        Me.SuspendLayout()

        'lblTitle
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New Font("Segoe UI", 16.0!, FontStyle.Bold)
        Me.lblTitle.ForeColor = Color.FromArgb(45, 45, 48)
        Me.lblTitle.Location = New Point(32, 18)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New Size(122, 37)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Settings"

        'grpPreferences
        Me.grpPreferences.Controls.Add(Me.chkEnableNotifications)
        Me.grpPreferences.Controls.Add(Me.cmbTheme)
        Me.grpPreferences.Controls.Add(Me.lblTheme)
        Me.grpPreferences.Font = New Font("Segoe UI", 10.0!)
        Me.grpPreferences.Location = New Point(38, 68)
        Me.grpPreferences.Name = "grpPreferences"
        Me.grpPreferences.Size = New Size(410, 130)
        Me.grpPreferences.TabIndex = 1
        Me.grpPreferences.TabStop = False
        Me.grpPreferences.Text = "Preferences"

        'chkEnableNotifications
        Me.chkEnableNotifications.AutoSize = True
        Me.chkEnableNotifications.Font = New Font("Segoe UI", 10.0!)
        Me.chkEnableNotifications.Location = New Point(26, 30)
        Me.chkEnableNotifications.Name = "chkEnableNotifications"
        Me.chkEnableNotifications.Size = New Size(184, 27)
        Me.chkEnableNotifications.TabIndex = 0
        Me.chkEnableNotifications.Text = "Enable Notifications"
        Me.chkEnableNotifications.UseVisualStyleBackColor = True

        'cmbTheme
        Me.cmbTheme.DropDownStyle = ComboBoxStyle.DropDownList
        Me.cmbTheme.Font = New Font("Segoe UI", 10.0!)
        Me.cmbTheme.FormattingEnabled = True
        Me.cmbTheme.Items.AddRange(New Object() {"Light", "Dark"})
        Me.cmbTheme.Location = New Point(120, 72)
        Me.cmbTheme.Name = "cmbTheme"
        Me.cmbTheme.Size = New Size(200, 31)
        Me.cmbTheme.TabIndex = 2

        'lblTheme
        Me.lblTheme.AutoSize = True
        Me.lblTheme.Font = New Font("Segoe UI", 10.0!)
        Me.lblTheme.Location = New Point(24, 75)
        Me.lblTheme.Name = "lblTheme"
        Me.lblTheme.Size = New Size(66, 23)
        Me.lblTheme.TabIndex = 1
        Me.lblTheme.Text = "Theme:"

        'btnSave
        Me.btnSave.BackColor = Color.FromArgb(0, 122, 204)
        Me.btnSave.FlatStyle = FlatStyle.Flat
        Me.btnSave.Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
        Me.btnSave.ForeColor = Color.White
        Me.btnSave.Location = New Point(250, 220)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New Size(100, 34)
        Me.btnSave.TabIndex = 3
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = False

        'btnCancel
        Me.btnCancel.BackColor = Color.LightGray
        Me.btnCancel.FlatStyle = FlatStyle.Flat
        Me.btnCancel.Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
        Me.btnCancel.ForeColor = Color.Black
        Me.btnCancel.Location = New Point(130, 220)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New Size(100, 34)
        Me.btnCancel.TabIndex = 4
        Me.btnCancel.Text = "Cancel"
        Me.btnCancel.UseVisualStyleBackColor = False

        'NotifyIcon1
        Me.NotifyIcon1.BalloonTipIcon = ToolTipIcon.Info
        Me.NotifyIcon1.BalloonTipTitle = "System Notification"
        Me.NotifyIcon1.Text = "Clinic Appointment System"
        Me.NotifyIcon1.Visible = True

        'Timer1
        Me.Timer1.Interval = 6000

        'Settings
        Me.AutoScaleDimensions = New SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.BackColor = Color.White
        Me.ClientSize = New Size(486, 280)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.grpPreferences)
        Me.Controls.Add(Me.lblTitle)
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Settings"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Text = "Settings"
        Me.grpPreferences.ResumeLayout(False)
        Me.grpPreferences.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents grpPreferences As GroupBox
    Friend WithEvents chkEnableNotifications As CheckBox
    Friend WithEvents cmbTheme As ComboBox
    Friend WithEvents lblTheme As Label
    Friend WithEvents btnSave As Button
    Friend WithEvents btnCancel As Button
    Friend WithEvents NotifyIcon1 As NotifyIcon
    Friend WithEvents Timer1 As Timer
End Class
