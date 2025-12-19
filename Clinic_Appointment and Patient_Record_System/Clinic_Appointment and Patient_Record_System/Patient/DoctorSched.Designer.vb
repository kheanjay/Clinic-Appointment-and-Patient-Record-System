<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DoctorSched
    Inherits System.Windows.Forms.Form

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
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.cboDoctors = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.mcDoctorSchedule = New System.Windows.Forms.MonthCalendar()
        Me.pnlLegend = New System.Windows.Forms.Panel()
        Me.lblAvailable = New System.Windows.Forms.Label()
        Me.lblLeave = New System.Windows.Forms.Label()
        Me.lblNoSchedule = New System.Windows.Forms.Label()
        Me.btnBack = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.dtStart = New System.Windows.Forms.DateTimePicker()
        Me.dtEnd = New System.Windows.Forms.DateTimePicker()
        Me.btnCheckAvailability = New System.Windows.Forms.Button()
        Me.pnlLegend.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 16.2!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.Location = New System.Drawing.Point(20, 10)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(400, 40)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Doctor Schedule Calendar"
        '
        'cboDoctors
        '
        Me.cboDoctors.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDoctors.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.cboDoctors.FormattingEnabled = True
        Me.cboDoctors.Location = New System.Drawing.Point(150, 70)
        Me.cboDoctors.Name = "cboDoctors"
        Me.cboDoctors.Size = New System.Drawing.Size(250, 33)
        Me.cboDoctors.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.Label1.Location = New System.Drawing.Point(20, 70)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(130, 28)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Select Doctor:"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'mcDoctorSchedule
        '
        Me.mcDoctorSchedule.Location = New System.Drawing.Point(50, 120)
        Me.mcDoctorSchedule.MaxSelectionCount = 1
        Me.mcDoctorSchedule.Name = "mcDoctorSchedule"
        Me.mcDoctorSchedule.TabIndex = 3
        '
        'pnlLegend
        '
        Me.pnlLegend.BackColor = System.Drawing.Color.WhiteSmoke
        Me.pnlLegend.Controls.Add(Me.lblAvailable)
        Me.pnlLegend.Controls.Add(Me.lblLeave)
        Me.pnlLegend.Controls.Add(Me.lblNoSchedule)
        Me.pnlLegend.Location = New System.Drawing.Point(50, 423)
        Me.pnlLegend.Name = "pnlLegend"
        Me.pnlLegend.Size = New System.Drawing.Size(400, 100)
        Me.pnlLegend.TabIndex = 4
        '
        'lblAvailable
        '
        Me.lblAvailable.AutoSize = True
        Me.lblAvailable.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblAvailable.ForeColor = System.Drawing.Color.Green
        Me.lblAvailable.Location = New System.Drawing.Point(20, 15)
        Me.lblAvailable.Name = "lblAvailable"
        Me.lblAvailable.Size = New System.Drawing.Size(192, 23)
        Me.lblAvailable.TabIndex = 0
        Me.lblAvailable.Text = "🟢  On Duty / Available"
        '
        'lblLeave
        '
        Me.lblLeave.AutoSize = True
        Me.lblLeave.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblLeave.ForeColor = System.Drawing.Color.Red
        Me.lblLeave.Location = New System.Drawing.Point(20, 45)
        Me.lblLeave.Name = "lblLeave"
        Me.lblLeave.Size = New System.Drawing.Size(114, 23)
        Me.lblLeave.TabIndex = 1
        Me.lblLeave.Text = "🔴  On Leave"
        '
        'lblNoSchedule
        '
        Me.lblNoSchedule.AutoSize = True
        Me.lblNoSchedule.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblNoSchedule.ForeColor = System.Drawing.Color.Gray
        Me.lblNoSchedule.Location = New System.Drawing.Point(20, 75)
        Me.lblNoSchedule.Name = "lblNoSchedule"
        Me.lblNoSchedule.Size = New System.Drawing.Size(169, 23)
        Me.lblNoSchedule.TabIndex = 2
        Me.lblNoSchedule.Text = "⚫  No Schedule Set"
        '
        'btnBack
        '
        Me.btnBack.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBack.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnBack.ForeColor = System.Drawing.Color.White
        Me.btnBack.Location = New System.Drawing.Point(325, 529)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Size = New System.Drawing.Size(125, 30)
        Me.btnBack.TabIndex = 5
        Me.btnBack.Text = "Back"
        Me.btnBack.UseVisualStyleBackColor = False
        '
        'Label2
        '
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label2.Location = New System.Drawing.Point(14, 336)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(100, 25)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "Start Time:"
        '
        'Label3
        '
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label3.Location = New System.Drawing.Point(245, 335)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(67, 25)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "End Time:"
        '
        'dtStart
        '
        Me.dtStart.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.dtStart.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.dtStart.Location = New System.Drawing.Point(119, 330)
        Me.dtStart.Name = "dtStart"
        Me.dtStart.ShowUpDown = True
        Me.dtStart.Size = New System.Drawing.Size(120, 30)
        Me.dtStart.TabIndex = 7
        '
        'dtEnd
        '
        Me.dtEnd.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.dtEnd.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.dtEnd.Location = New System.Drawing.Point(325, 329)
        Me.dtEnd.Name = "dtEnd"
        Me.dtEnd.ShowUpDown = True
        Me.dtEnd.Size = New System.Drawing.Size(120, 30)
        Me.dtEnd.TabIndex = 9
        '
        'btnCheckAvailability
        '
        Me.btnCheckAvailability.BackColor = System.Drawing.Color.SeaGreen
        Me.btnCheckAvailability.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCheckAvailability.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnCheckAvailability.ForeColor = System.Drawing.Color.White
        Me.btnCheckAvailability.Location = New System.Drawing.Point(245, 374)
        Me.btnCheckAvailability.Name = "btnCheckAvailability"
        Me.btnCheckAvailability.Size = New System.Drawing.Size(200, 43)
        Me.btnCheckAvailability.TabIndex = 10
        Me.btnCheckAvailability.Text = "Check Availability"
        Me.btnCheckAvailability.UseVisualStyleBackColor = False
        '
        'DoctorSched
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(480, 583)
        Me.Controls.Add(Me.btnCheckAvailability)
        Me.Controls.Add(Me.dtEnd)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.dtStart)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.btnBack)
        Me.Controls.Add(Me.pnlLegend)
        Me.Controls.Add(Me.mcDoctorSchedule)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.cboDoctors)
        Me.Controls.Add(Me.lblTitle)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "DoctorSched"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Doctor Calendar"
        Me.pnlLegend.ResumeLayout(False)
        Me.pnlLegend.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents cboDoctors As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents mcDoctorSchedule As MonthCalendar
    Friend WithEvents pnlLegend As Panel
    Friend WithEvents lblAvailable As Label
    Friend WithEvents lblLeave As Label
    Friend WithEvents lblNoSchedule As Label
    Friend WithEvents btnBack As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents dtStart As DateTimePicker
    Friend WithEvents dtEnd As DateTimePicker
    Friend WithEvents btnCheckAvailability As Button
End Class
