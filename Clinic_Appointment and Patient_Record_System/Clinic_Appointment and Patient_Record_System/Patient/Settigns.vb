Imports System.Drawing

Public Class Settings

    Private Sub Settings_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Initialize theme options
        cmbTheme.Items.Clear()
        cmbTheme.Items.AddRange(New String() {"Light", "Dark"})

        ' Load saved settings (apply defaults if missing)
        chkEnableNotifications.Checked = My.Settings.NotificationsEnabled

        If String.IsNullOrEmpty(My.Settings.Theme) Then
            My.Settings.Theme = "Light"
            My.Settings.Save()
        End If

        If cmbTheme.Items.Contains(My.Settings.Theme) Then
            cmbTheme.SelectedItem = My.Settings.Theme
        Else
            cmbTheme.SelectedItem = "Light"
        End If

        ' Apply theme immediately
        ApplyTheme()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        ' Save user settings
        My.Settings.NotificationsEnabled = chkEnableNotifications.Checked
        My.Settings.Theme = cmbTheme.SelectedItem.ToString()
        My.Settings.Save()

        ' Apply theme right away
        ApplyTheme()

        ' Trigger notification if enabled
        If chkEnableNotifications.Checked Then
            ShowNotification("System notifications are now enabled.")
        End If

        MessageBox.Show("Settings saved successfully!", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Me.Close()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub

    ' 🌓 Apply Theme
    Private Sub ApplyTheme()
        Dim isDark As Boolean = (My.Settings.Theme = "Dark")

        ' Form colors
        Me.BackColor = If(isDark, Color.FromArgb(45, 45, 48), SystemColors.Control)
        Me.ForeColor = If(isDark, Color.White, Color.Black)

        ' Control colors
        For Each ctrl As Control In Me.Controls
            ApplyControlTheme(ctrl, isDark)
        Next
    End Sub

    Private Sub ApplyControlTheme(ctrl As Control, isDark As Boolean)
        ctrl.ForeColor = If(isDark, Color.White, Color.Black)

        Select Case True
            Case TypeOf ctrl Is TextBox, TypeOf ctrl Is ComboBox
                ctrl.BackColor = If(isDark, Color.FromArgb(60, 60, 65), Color.White)
                ctrl.ForeColor = If(isDark, Color.White, Color.Black)
            Case TypeOf ctrl Is Button
                ctrl.BackColor = If(isDark, Color.FromArgb(70, 70, 75), SystemColors.ControlLight)
                ctrl.ForeColor = If(isDark, Color.White, Color.Black)
        End Select

        ' Apply recursively to child controls inside panels or group boxes
        If ctrl.HasChildren Then
            For Each child As Control In ctrl.Controls
                ApplyControlTheme(child, isDark)
            Next
        End If
    End Sub

    ' 🔔 Trigger notification or system alert (example implementation)
    Private Sub ShowNotification(message As String)
        ' You can replace this with a system tray notification or popup reminder later
        MessageBox.Show(message, "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

End Class
