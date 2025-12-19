<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DoctorsCalendar
    Inherits System.Windows.Forms.Form

    ' Dispose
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
        Me.monthCalendar = New System.Windows.Forms.MonthCalendar()
        Me.dgvSchedule = New System.Windows.Forms.DataGridView()
        Me.grpDoctorInfo = New System.Windows.Forms.GroupBox()
        Me.lblDoctorName = New System.Windows.Forms.Label()
        Me.txtDoctorName = New System.Windows.Forms.TextBox()
        Me.lblStartTime = New System.Windows.Forms.Label()
        Me.cmbStartTime = New System.Windows.Forms.ComboBox()
        Me.lblEndTime = New System.Windows.Forms.Label()
        Me.cmbEndTime = New System.Windows.Forms.ComboBox()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.cboStatus = New System.Windows.Forms.ComboBox()
        Me.lblSelectedDate = New System.Windows.Forms.Label()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.btnEdit = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.btnBack = New System.Windows.Forms.Button()
        CType(Me.dgvSchedule, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpDoctorInfo.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(55, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.lblTitle.Location = New System.Drawing.Point(20, 10)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(482, 46)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Doctors Availability Calendar"
        '
        'monthCalendar
        '
        Me.monthCalendar.Location = New System.Drawing.Point(20, 70)
        Me.monthCalendar.MaxSelectionCount = 1
        Me.monthCalendar.Name = "monthCalendar"
        Me.monthCalendar.TabIndex = 1
        '
        'dgvSchedule
        '
        Me.dgvSchedule.AllowUserToAddRows = False
        Me.dgvSchedule.AllowUserToDeleteRows = False
        Me.dgvSchedule.BackgroundColor = System.Drawing.Color.White
        Me.dgvSchedule.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvSchedule.Location = New System.Drawing.Point(420, 70)
        Me.dgvSchedule.MultiSelect = False
        Me.dgvSchedule.Name = "dgvSchedule"
        Me.dgvSchedule.ReadOnly = True
        Me.dgvSchedule.RowHeadersVisible = False
        Me.dgvSchedule.RowHeadersWidth = 51
        Me.dgvSchedule.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvSchedule.Size = New System.Drawing.Size(640, 300)
        Me.dgvSchedule.TabIndex = 2
        '
        'grpDoctorInfo
        '
        Me.grpDoctorInfo.Controls.Add(Me.lblDoctorName)
        Me.grpDoctorInfo.Controls.Add(Me.txtDoctorName)
        Me.grpDoctorInfo.Controls.Add(Me.lblStartTime)
        Me.grpDoctorInfo.Controls.Add(Me.cmbStartTime)
        Me.grpDoctorInfo.Controls.Add(Me.lblEndTime)
        Me.grpDoctorInfo.Controls.Add(Me.cmbEndTime)
        Me.grpDoctorInfo.Controls.Add(Me.lblStatus)
        Me.grpDoctorInfo.Controls.Add(Me.cboStatus)
        Me.grpDoctorInfo.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.grpDoctorInfo.Location = New System.Drawing.Point(20, 328)
        Me.grpDoctorInfo.Name = "grpDoctorInfo"
        Me.grpDoctorInfo.Size = New System.Drawing.Size(350, 220)
        Me.grpDoctorInfo.TabIndex = 3
        Me.grpDoctorInfo.TabStop = False
        Me.grpDoctorInfo.Text = "Doctor Information"
        '
        'lblDoctorName
        '
        Me.lblDoctorName.AutoSize = True
        Me.lblDoctorName.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblDoctorName.Location = New System.Drawing.Point(15, 35)
        Me.lblDoctorName.Name = "lblDoctorName"
        Me.lblDoctorName.Size = New System.Drawing.Size(117, 23)
        Me.lblDoctorName.TabIndex = 0
        Me.lblDoctorName.Text = "Doctor Name:"
        '
        'txtDoctorName
        '
        Me.txtDoctorName.Location = New System.Drawing.Point(140, 33)
        Me.txtDoctorName.Name = "txtDoctorName"
        Me.txtDoctorName.Size = New System.Drawing.Size(190, 30)
        Me.txtDoctorName.TabIndex = 1
        '
        'lblStartTime
        '
        Me.lblStartTime.AutoSize = True
        Me.lblStartTime.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblStartTime.Location = New System.Drawing.Point(15, 75)
        Me.lblStartTime.Name = "lblStartTime"
        Me.lblStartTime.Size = New System.Drawing.Size(91, 23)
        Me.lblStartTime.TabIndex = 2
        Me.lblStartTime.Text = "Start Time:"
        '
        'cmbStartTime
        '
        Me.cmbStartTime.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStartTime.Items.AddRange(New Object() {"08:00 AM", "09:00 AM", "10:00 AM", "11:00 AM", "01:00 PM", "02:00 PM"})
        Me.cmbStartTime.Location = New System.Drawing.Point(140, 73)
        Me.cmbStartTime.Name = "cmbStartTime"
        Me.cmbStartTime.Size = New System.Drawing.Size(190, 31)
        Me.cmbStartTime.TabIndex = 3
        '
        'lblEndTime
        '
        Me.lblEndTime.AutoSize = True
        Me.lblEndTime.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblEndTime.Location = New System.Drawing.Point(15, 115)
        Me.lblEndTime.Name = "lblEndTime"
        Me.lblEndTime.Size = New System.Drawing.Size(85, 23)
        Me.lblEndTime.TabIndex = 4
        Me.lblEndTime.Text = "End Time:"
        '
        'cmbEndTime
        '
        Me.cmbEndTime.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbEndTime.Items.AddRange(New Object() {"09:00 AM", "10:00 AM", "11:00 AM", "12:00 PM", "02:00 PM", "03:00 PM", "04:00 PM"})
        Me.cmbEndTime.Location = New System.Drawing.Point(140, 113)
        Me.cmbEndTime.Name = "cmbEndTime"
        Me.cmbEndTime.Size = New System.Drawing.Size(190, 31)
        Me.cmbEndTime.TabIndex = 5
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblStatus.Location = New System.Drawing.Point(15, 155)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(60, 23)
        Me.lblStatus.TabIndex = 6
        Me.lblStatus.Text = "Status:"
        '
        'cboStatus
        '
        Me.cboStatus.Items.AddRange(New Object() {"Present", "Absent", "Leave"})
        Me.cboStatus.Location = New System.Drawing.Point(140, 153)
        Me.cboStatus.Name = "cboStatus"
        Me.cboStatus.Size = New System.Drawing.Size(190, 31)
        Me.cboStatus.TabIndex = 7
        '
        'lblSelectedDate
        '
        Me.lblSelectedDate.AutoSize = True
        Me.lblSelectedDate.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblSelectedDate.Location = New System.Drawing.Point(20, 300)
        Me.lblSelectedDate.Name = "lblSelectedDate"
        Me.lblSelectedDate.Size = New System.Drawing.Size(138, 23)
        Me.lblSelectedDate.TabIndex = 5
        Me.lblSelectedDate.Text = "Selected Date: -"
        '
        'btnAdd
        '
        Me.btnAdd.BackColor = System.Drawing.Color.SeaGreen
        Me.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAdd.ForeColor = System.Drawing.Color.White
        Me.btnAdd.Location = New System.Drawing.Point(420, 390)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(120, 40)
        Me.btnAdd.TabIndex = 4
        Me.btnAdd.Text = "Add"
        Me.btnAdd.UseVisualStyleBackColor = False
        '
        'btnEdit
        '
        Me.btnEdit.BackColor = System.Drawing.Color.DodgerBlue
        Me.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEdit.ForeColor = System.Drawing.Color.White
        Me.btnEdit.Location = New System.Drawing.Point(560, 390)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(120, 40)
        Me.btnEdit.TabIndex = 3
        Me.btnEdit.Text = "Edit"
        Me.btnEdit.UseVisualStyleBackColor = False
        '
        'btnDelete
        '
        Me.btnDelete.BackColor = System.Drawing.Color.Crimson
        Me.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDelete.ForeColor = System.Drawing.Color.White
        Me.btnDelete.Location = New System.Drawing.Point(700, 390)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(120, 40)
        Me.btnDelete.TabIndex = 2
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = False
        '
        'btnClose
        '
        Me.btnClose.BackColor = System.Drawing.Color.Gray
        Me.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClose.ForeColor = System.Drawing.Color.White
        Me.btnClose.Location = New System.Drawing.Point(840, 390)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(120, 40)
        Me.btnClose.TabIndex = 1
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = False
        '
        'btnBack
        '
        Me.btnBack.BackColor = System.Drawing.Color.Orange
        Me.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBack.ForeColor = System.Drawing.Color.White
        Me.btnBack.Location = New System.Drawing.Point(940, 12)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Size = New System.Drawing.Size(120, 40)
        Me.btnBack.TabIndex = 0
        Me.btnBack.Text = "Back"
        Me.btnBack.UseVisualStyleBackColor = False
        '
        'DoctorsCalendar
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1080, 560)
        Me.Controls.Add(Me.btnBack)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnEdit)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.lblSelectedDate)
        Me.Controls.Add(Me.grpDoctorInfo)
        Me.Controls.Add(Me.dgvSchedule)
        Me.Controls.Add(Me.monthCalendar)
        Me.Controls.Add(Me.lblTitle)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Name = "DoctorsCalendar"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Doctor's Availability Calendar"
        CType(Me.dgvSchedule, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpDoctorInfo.ResumeLayout(False)
        Me.grpDoctorInfo.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents monthCalendar As MonthCalendar
    Friend WithEvents dgvSchedule As DataGridView
    Friend WithEvents grpDoctorInfo As GroupBox
    Friend WithEvents lblDoctorName As Label
    Friend WithEvents txtDoctorName As TextBox
    Friend WithEvents lblStartTime As Label
    Friend WithEvents cmbStartTime As ComboBox
    Friend WithEvents lblEndTime As Label
    Friend WithEvents cmbEndTime As ComboBox
    Friend WithEvents lblStatus As Label
    Friend WithEvents cboStatus As ComboBox
    Friend WithEvents lblSelectedDate As Label
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnClose As Button
    Friend WithEvents btnBack As Button

End Class
