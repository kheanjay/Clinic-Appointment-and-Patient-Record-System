<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class PatientProfile
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.PanelLeft = New System.Windows.Forms.Panel()
        Me.btnDoctorSched = New System.Windows.Forms.Button()
        Me.btnAppointments = New System.Windows.Forms.Button()
        Me.btnSettings = New System.Windows.Forms.Button()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.PanelTitle = New System.Windows.Forms.Panel()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.GroupBoxInfo = New System.Windows.Forms.GroupBox()
        Me.lblContact = New System.Windows.Forms.Label()
        Me.lblFirstName = New System.Windows.Forms.Label()
        Me.lblLastName = New System.Windows.Forms.Label()
        Me.lblDOB = New System.Windows.Forms.Label()
        Me.lblGender = New System.Windows.Forms.Label()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.lblMedicalHistory = New System.Windows.Forms.Label()
        Me.lblPhoto = New System.Windows.Forms.Label()
        Me.txtContact = New System.Windows.Forms.TextBox()
        Me.txtFirstName = New System.Windows.Forms.TextBox()
        Me.txtLastName = New System.Windows.Forms.TextBox()
        Me.dtpDOB = New System.Windows.Forms.DateTimePicker()
        Me.cboGender = New System.Windows.Forms.ComboBox()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.txtMedicalHistory = New System.Windows.Forms.TextBox()
        Me.picProfile = New System.Windows.Forms.PictureBox()
        Me.btnUpload = New System.Windows.Forms.Button()
        Me.dgvPatients = New System.Windows.Forms.DataGridView()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.PanelLeft.SuspendLayout()
        Me.PanelTitle.SuspendLayout()
        Me.GroupBoxInfo.SuspendLayout()
        CType(Me.picProfile, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvPatients, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PanelLeft
        '
        Me.PanelLeft.BackColor = System.Drawing.Color.MidnightBlue
        Me.PanelLeft.Controls.Add(Me.btnDoctorSched)
        Me.PanelLeft.Controls.Add(Me.btnAppointments)
        Me.PanelLeft.Controls.Add(Me.btnSettings)
        Me.PanelLeft.Controls.Add(Me.btnLogout)
        Me.PanelLeft.Dock = System.Windows.Forms.DockStyle.Left
        Me.PanelLeft.Location = New System.Drawing.Point(0, 60)
        Me.PanelLeft.Name = "PanelLeft"
        Me.PanelLeft.Size = New System.Drawing.Size(180, 499)
        Me.PanelLeft.TabIndex = 0
        '
        'btnDoctorSched
        '
        Me.btnDoctorSched.BackColor = System.Drawing.Color.Lime
        Me.btnDoctorSched.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnDoctorSched.ForeColor = System.Drawing.Color.White
        Me.btnDoctorSched.Location = New System.Drawing.Point(20, 200)
        Me.btnDoctorSched.Name = "btnDoctorSched"
        Me.btnDoctorSched.Size = New System.Drawing.Size(140, 40)
        Me.btnDoctorSched.TabIndex = 3
        Me.btnDoctorSched.Text = "Doctor Sched"
        Me.btnDoctorSched.UseVisualStyleBackColor = False
        '
        'btnAppointments
        '
        Me.btnAppointments.BackColor = System.Drawing.Color.RoyalBlue
        Me.btnAppointments.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnAppointments.ForeColor = System.Drawing.Color.White
        Me.btnAppointments.Location = New System.Drawing.Point(20, 120)
        Me.btnAppointments.Name = "btnAppointments"
        Me.btnAppointments.Size = New System.Drawing.Size(140, 40)
        Me.btnAppointments.TabIndex = 0
        Me.btnAppointments.Text = "Appointments"
        Me.btnAppointments.UseVisualStyleBackColor = False
        '
        'btnSettings
        '
        Me.btnSettings.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnSettings.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnSettings.ForeColor = System.Drawing.Color.White
        Me.btnSettings.Location = New System.Drawing.Point(20, 300)
        Me.btnSettings.Name = "btnSettings"
        Me.btnSettings.Size = New System.Drawing.Size(140, 40)
        Me.btnSettings.TabIndex = 1
        Me.btnSettings.Text = "Settings"
        Me.btnSettings.UseVisualStyleBackColor = False
        '
        'btnLogout
        '
        Me.btnLogout.BackColor = System.Drawing.Color.Maroon
        Me.btnLogout.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnLogout.ForeColor = System.Drawing.Color.White
        Me.btnLogout.Location = New System.Drawing.Point(12, 449)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(140, 40)
        Me.btnLogout.TabIndex = 2
        Me.btnLogout.Text = "Log Out"
        Me.btnLogout.UseVisualStyleBackColor = False
        '
        'PanelTitle
        '
        Me.PanelTitle.BackColor = System.Drawing.Color.RoyalBlue
        Me.PanelTitle.Controls.Add(Me.lblTitle)
        Me.PanelTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelTitle.Location = New System.Drawing.Point(0, 0)
        Me.PanelTitle.Name = "PanelTitle"
        Me.PanelTitle.Size = New System.Drawing.Size(900, 60)
        Me.PanelTitle.TabIndex = 1
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(180, 15)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(531, 32)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Patient Registration and Profile Management"
        '
        'GroupBoxInfo
        '
        Me.GroupBoxInfo.Controls.Add(Me.lblContact)
        Me.GroupBoxInfo.Controls.Add(Me.lblFirstName)
        Me.GroupBoxInfo.Controls.Add(Me.lblLastName)
        Me.GroupBoxInfo.Controls.Add(Me.lblDOB)
        Me.GroupBoxInfo.Controls.Add(Me.lblGender)
        Me.GroupBoxInfo.Controls.Add(Me.lblEmail)
        Me.GroupBoxInfo.Controls.Add(Me.lblMedicalHistory)
        Me.GroupBoxInfo.Controls.Add(Me.lblPhoto)
        Me.GroupBoxInfo.Controls.Add(Me.txtContact)
        Me.GroupBoxInfo.Controls.Add(Me.txtFirstName)
        Me.GroupBoxInfo.Controls.Add(Me.txtLastName)
        Me.GroupBoxInfo.Controls.Add(Me.dtpDOB)
        Me.GroupBoxInfo.Controls.Add(Me.cboGender)
        Me.GroupBoxInfo.Controls.Add(Me.txtEmail)
        Me.GroupBoxInfo.Controls.Add(Me.txtMedicalHistory)
        Me.GroupBoxInfo.Controls.Add(Me.picProfile)
        Me.GroupBoxInfo.Controls.Add(Me.btnUpload)
        Me.GroupBoxInfo.Location = New System.Drawing.Point(200, 70)
        Me.GroupBoxInfo.Name = "GroupBoxInfo"
        Me.GroupBoxInfo.Size = New System.Drawing.Size(680, 280)
        Me.GroupBoxInfo.TabIndex = 2
        Me.GroupBoxInfo.TabStop = False
        Me.GroupBoxInfo.Text = "Patient Information"
        '
        'lblContact
        '
        Me.lblContact.Font = New System.Drawing.Font("Segoe UI Semibold", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblContact.Location = New System.Drawing.Point(6, 39)
        Me.lblContact.Name = "lblContact"
        Me.lblContact.Size = New System.Drawing.Size(74, 23)
        Me.lblContact.TabIndex = 0
        Me.lblContact.Text = "Contacts"
        '
        'lblFirstName
        '
        Me.lblFirstName.Font = New System.Drawing.Font("Segoe UI Semibold", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFirstName.Location = New System.Drawing.Point(6, 79)
        Me.lblFirstName.Name = "lblFirstName"
        Me.lblFirstName.Size = New System.Drawing.Size(74, 23)
        Me.lblFirstName.TabIndex = 1
        Me.lblFirstName.Text = "First Name"
        '
        'lblLastName
        '
        Me.lblLastName.Font = New System.Drawing.Font("Segoe UI Semibold", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLastName.Location = New System.Drawing.Point(214, 79)
        Me.lblLastName.Name = "lblLastName"
        Me.lblLastName.Size = New System.Drawing.Size(100, 23)
        Me.lblLastName.TabIndex = 2
        Me.lblLastName.Text = "Last Name"
        '
        'lblDOB
        '
        Me.lblDOB.Font = New System.Drawing.Font("Segoe UI Semibold", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDOB.Location = New System.Drawing.Point(6, 118)
        Me.lblDOB.Name = "lblDOB"
        Me.lblDOB.Size = New System.Drawing.Size(94, 23)
        Me.lblDOB.TabIndex = 3
        Me.lblDOB.Text = "Date of Birth"
        '
        'lblGender
        '
        Me.lblGender.Font = New System.Drawing.Font("Segoe UI Semibold", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGender.Location = New System.Drawing.Point(214, 115)
        Me.lblGender.Name = "lblGender"
        Me.lblGender.Size = New System.Drawing.Size(100, 23)
        Me.lblGender.TabIndex = 4
        Me.lblGender.Text = "Gender"
        '
        'lblEmail
        '
        Me.lblEmail.Font = New System.Drawing.Font("Segoe UI Semibold", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEmail.Location = New System.Drawing.Point(29, 157)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New System.Drawing.Size(51, 23)
        Me.lblEmail.TabIndex = 5
        Me.lblEmail.Text = "Email"
        '
        'lblMedicalHistory
        '
        Me.lblMedicalHistory.Font = New System.Drawing.Font("Segoe UI Semibold", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMedicalHistory.Location = New System.Drawing.Point(6, 190)
        Me.lblMedicalHistory.Name = "lblMedicalHistory"
        Me.lblMedicalHistory.Size = New System.Drawing.Size(108, 23)
        Me.lblMedicalHistory.TabIndex = 6
        Me.lblMedicalHistory.Text = "Medical History"
        '
        'lblPhoto
        '
        Me.lblPhoto.Location = New System.Drawing.Point(517, 34)
        Me.lblPhoto.Name = "lblPhoto"
        Me.lblPhoto.Size = New System.Drawing.Size(100, 23)
        Me.lblPhoto.TabIndex = 7
        Me.lblPhoto.Text = "Profile Photo"
        '
        'txtContact
        '
        Me.txtContact.Location = New System.Drawing.Point(86, 40)
        Me.txtContact.Name = "txtContact"
        Me.txtContact.Size = New System.Drawing.Size(100, 22)
        Me.txtContact.TabIndex = 8
        '
        'txtFirstName
        '
        Me.txtFirstName.Location = New System.Drawing.Point(86, 77)
        Me.txtFirstName.Name = "txtFirstName"
        Me.txtFirstName.Size = New System.Drawing.Size(100, 22)
        Me.txtFirstName.TabIndex = 9
        '
        'txtLastName
        '
        Me.txtLastName.Location = New System.Drawing.Point(320, 77)
        Me.txtLastName.Name = "txtLastName"
        Me.txtLastName.Size = New System.Drawing.Size(100, 22)
        Me.txtLastName.TabIndex = 10
        '
        'dtpDOB
        '
        Me.dtpDOB.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpDOB.Location = New System.Drawing.Point(106, 116)
        Me.dtpDOB.Name = "dtpDOB"
        Me.dtpDOB.Size = New System.Drawing.Size(100, 22)
        Me.dtpDOB.TabIndex = 11
        '
        'cboGender
        '
        Me.cboGender.Items.AddRange(New Object() {"Male ", "Female"})
        Me.cboGender.Location = New System.Drawing.Point(320, 113)
        Me.cboGender.Name = "cboGender"
        Me.cboGender.Size = New System.Drawing.Size(121, 24)
        Me.cboGender.TabIndex = 12
        '
        'txtEmail
        '
        Me.txtEmail.Location = New System.Drawing.Point(86, 155)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(100, 22)
        Me.txtEmail.TabIndex = 13
        '
        'txtMedicalHistory
        '
        Me.txtMedicalHistory.Location = New System.Drawing.Point(32, 214)
        Me.txtMedicalHistory.Multiline = True
        Me.txtMedicalHistory.Name = "txtMedicalHistory"
        Me.txtMedicalHistory.Size = New System.Drawing.Size(300, 60)
        Me.txtMedicalHistory.TabIndex = 14
        '
        'picProfile
        '
        Me.picProfile.BackColor = System.Drawing.Color.LightGray
        Me.picProfile.Location = New System.Drawing.Point(463, 57)
        Me.picProfile.Name = "picProfile"
        Me.picProfile.Size = New System.Drawing.Size(197, 171)
        Me.picProfile.TabIndex = 15
        Me.picProfile.TabStop = False
        '
        'btnUpload
        '
        Me.btnUpload.BackColor = System.Drawing.SystemColors.Highlight
        Me.btnUpload.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUpload.ForeColor = System.Drawing.Color.White
        Me.btnUpload.Location = New System.Drawing.Point(494, 234)
        Me.btnUpload.Name = "btnUpload"
        Me.btnUpload.Size = New System.Drawing.Size(123, 40)
        Me.btnUpload.TabIndex = 16
        Me.btnUpload.Text = "Upload Photo"
        Me.btnUpload.UseVisualStyleBackColor = False
        '
        'dgvPatients
        '
        Me.dgvPatients.ColumnHeadersHeight = 29
        Me.dgvPatients.Location = New System.Drawing.Point(200, 360)
        Me.dgvPatients.Name = "dgvPatients"
        Me.dgvPatients.RowHeadersWidth = 51
        Me.dgvPatients.Size = New System.Drawing.Size(680, 150)
        Me.dgvPatients.TabIndex = 3
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.SystemColors.Highlight
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(200, 520)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(124, 39)
        Me.btnSave.TabIndex = 4
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'btnUpdate
        '
        Me.btnUpdate.BackColor = System.Drawing.Color.Lime
        Me.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUpdate.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdate.ForeColor = System.Drawing.Color.White
        Me.btnUpdate.Location = New System.Drawing.Point(368, 520)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(124, 39)
        Me.btnUpdate.TabIndex = 5
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClear.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClear.ForeColor = System.Drawing.Color.White
        Me.btnClear.Location = New System.Drawing.Point(539, 520)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(124, 39)
        Me.btnClear.TabIndex = 6
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'btnDelete
        '
        Me.btnDelete.BackColor = System.Drawing.Color.Red
        Me.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDelete.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.ForeColor = System.Drawing.Color.White
        Me.btnDelete.Location = New System.Drawing.Point(720, 520)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(124, 39)
        Me.btnDelete.TabIndex = 7
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = False
        '
        'PatientProfile
        '
        Me.ClientSize = New System.Drawing.Size(900, 559)
        Me.Controls.Add(Me.PanelLeft)
        Me.Controls.Add(Me.PanelTitle)
        Me.Controls.Add(Me.GroupBoxInfo)
        Me.Controls.Add(Me.dgvPatients)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnUpdate)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnDelete)
        Me.Name = "PatientProfile"
        Me.Text = "Patient Profile"
        Me.PanelLeft.ResumeLayout(False)
        Me.PanelTitle.ResumeLayout(False)
        Me.PanelTitle.PerformLayout()
        Me.GroupBoxInfo.ResumeLayout(False)
        Me.GroupBoxInfo.PerformLayout()
        CType(Me.picProfile, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvPatients, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PanelLeft As Panel
    Friend WithEvents btnAppointments As Button
    Friend WithEvents btnSettings As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents PanelTitle As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents GroupBoxInfo As GroupBox
    Friend WithEvents lblContact As Label
    Friend WithEvents lblFirstName As Label
    Friend WithEvents lblLastName As Label
    Friend WithEvents lblDOB As Label
    Friend WithEvents lblGender As Label
    Friend WithEvents lblEmail As Label
    Friend WithEvents lblMedicalHistory As Label
    Friend WithEvents lblPhoto As Label
    Friend WithEvents txtContact As TextBox
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents dtpDOB As DateTimePicker
    Friend WithEvents cboGender As ComboBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents txtMedicalHistory As TextBox
    Friend WithEvents picProfile As PictureBox
    Friend WithEvents btnUpload As Button
    Friend WithEvents dgvPatients As DataGridView
    Friend WithEvents btnSave As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnDoctorSched As Button
End Class
