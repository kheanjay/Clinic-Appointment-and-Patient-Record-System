<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DoctorsReport
    Inherits System.Windows.Forms.Form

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
        Me.dgvDoctorReport = New System.Windows.Forms.DataGridView()
        Me.dgvMedicalRecords = New System.Windows.Forms.DataGridView()
        Me.cmbDoctor = New System.Windows.Forms.ComboBox()
        Me.lblDoctor = New System.Windows.Forms.Label()
        Me.lblFrom = New System.Windows.Forms.Label()
        Me.lblTo = New System.Windows.Forms.Label()
        Me.dtpFrom = New System.Windows.Forms.DateTimePicker()
        Me.dtpTo = New System.Windows.Forms.DateTimePicker()
        Me.btnGenerate = New System.Windows.Forms.Button()
        Me.btnPrint = New System.Windows.Forms.Button()
        Me.btnBack = New System.Windows.Forms.Button()
        Me.lblAppointments = New System.Windows.Forms.Label()
        Me.lblMedical = New System.Windows.Forms.Label()
        CType(Me.dgvDoctorReport, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvMedicalRecords, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvDoctorReport
        '
        Me.dgvDoctorReport.AllowUserToAddRows = False
        Me.dgvDoctorReport.AllowUserToDeleteRows = False
        Me.dgvDoctorReport.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right)), System.Windows.Forms.AnchorStyles)
        Me.dgvDoctorReport.BackgroundColor = System.Drawing.Color.White
        Me.dgvDoctorReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDoctorReport.Location = New System.Drawing.Point(34, 142)
        Me.dgvDoctorReport.Name = "dgvDoctorReport"
        Me.dgvDoctorReport.ReadOnly = True
        Me.dgvDoctorReport.RowHeadersWidth = 51
        Me.dgvDoctorReport.RowTemplate.Height = 25
        Me.dgvDoctorReport.Size = New System.Drawing.Size(914, 200)
        Me.dgvDoctorReport.TabIndex = 0
        '
        'dgvMedicalRecords
        '
        Me.dgvMedicalRecords.AllowUserToAddRows = False
        Me.dgvMedicalRecords.AllowUserToDeleteRows = False
        Me.dgvMedicalRecords.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvMedicalRecords.BackgroundColor = System.Drawing.Color.White
        Me.dgvMedicalRecords.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvMedicalRecords.Location = New System.Drawing.Point(34, 400)
        Me.dgvMedicalRecords.Name = "dgvMedicalRecords"
        Me.dgvMedicalRecords.ReadOnly = True
        Me.dgvMedicalRecords.RowHeadersWidth = 51
        Me.dgvMedicalRecords.RowTemplate.Height = 25
        Me.dgvMedicalRecords.Size = New System.Drawing.Size(914, 220)
        Me.dgvMedicalRecords.TabIndex = 10
        '
        'cmbDoctor
        '
        Me.cmbDoctor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbDoctor.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbDoctor.FormattingEnabled = True
        Me.cmbDoctor.Location = New System.Drawing.Point(114, 32)
        Me.cmbDoctor.Name = "cmbDoctor"
        Me.cmbDoctor.Size = New System.Drawing.Size(228, 31)
        Me.cmbDoctor.TabIndex = 1
        '
        'lblDoctor
        '
        Me.lblDoctor.AutoSize = True
        Me.lblDoctor.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblDoctor.Location = New System.Drawing.Point(34, 35)
        Me.lblDoctor.Name = "lblDoctor"
        Me.lblDoctor.Size = New System.Drawing.Size(66, 23)
        Me.lblDoctor.TabIndex = 2
        Me.lblDoctor.Text = "Doctor:"
        '
        'lblFrom
        '
        Me.lblFrom.AutoSize = True
        Me.lblFrom.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblFrom.Location = New System.Drawing.Point(377, 35)
        Me.lblFrom.Name = "lblFrom"
        Me.lblFrom.Size = New System.Drawing.Size(53, 23)
        Me.lblFrom.TabIndex = 3
        Me.lblFrom.Text = "From:"
        '
        'lblTo
        '
        Me.lblTo.AutoSize = True
        Me.lblTo.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblTo.Location = New System.Drawing.Point(617, 35)
        Me.lblTo.Name = "lblTo"
        Me.lblTo.Size = New System.Drawing.Size(31, 23)
        Me.lblTo.TabIndex = 4
        Me.lblTo.Text = "To:"
        '
        'dtpFrom
        '
        Me.dtpFrom.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpFrom.Location = New System.Drawing.Point(434, 32)
        Me.dtpFrom.Name = "dtpFrom"
        Me.dtpFrom.Size = New System.Drawing.Size(148, 30)
        Me.dtpFrom.TabIndex = 5
        '
        'dtpTo
        '
        Me.dtpTo.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpTo.Location = New System.Drawing.Point(663, 32)
        Me.dtpTo.Name = "dtpTo"
        Me.dtpTo.Size = New System.Drawing.Size(148, 30)
        Me.dtpTo.TabIndex = 6
        '
        'btnGenerate
        '
        Me.btnGenerate.BackColor = System.Drawing.Color.Lime
        Me.btnGenerate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnGenerate.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnGenerate.ForeColor = System.Drawing.Color.White
        Me.btnGenerate.Location = New System.Drawing.Point(834, 30)
        Me.btnGenerate.Name = "btnGenerate"
        Me.btnGenerate.Size = New System.Drawing.Size(114, 32)
        Me.btnGenerate.TabIndex = 7
        Me.btnGenerate.Text = "Generate"
        Me.btnGenerate.UseVisualStyleBackColor = False
        '
        'btnPrint
        '
        Me.btnPrint.BackColor = System.Drawing.SystemColors.Highlight
        Me.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPrint.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnPrint.ForeColor = System.Drawing.Color.White
        Me.btnPrint.Location = New System.Drawing.Point(12, 642)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(159, 32)
        Me.btnPrint.TabIndex = 8
        Me.btnPrint.Text = "Print"
        Me.btnPrint.UseVisualStyleBackColor = False
        '
        'btnBack
        '
        Me.btnBack.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBack.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnBack.ForeColor = System.Drawing.Color.White
        Me.btnBack.Location = New System.Drawing.Point(811, 642)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Size = New System.Drawing.Size(137, 32)
        Me.btnBack.TabIndex = 9
        Me.btnBack.Text = "Back"
        Me.btnBack.UseVisualStyleBackColor = False
        '
        'lblAppointments
        '
        Me.lblAppointments.AutoSize = True
        Me.lblAppointments.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblAppointments.Location = New System.Drawing.Point(34, 110)
        Me.lblAppointments.Name = "lblAppointments"
        Me.lblAppointments.Size = New System.Drawing.Size(174, 25)
        Me.lblAppointments.TabIndex = 11
        Me.lblAppointments.Text = "Appointments Data"
        '
        'lblMedical
        '
        Me.lblMedical.AutoSize = True
        Me.lblMedical.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblMedical.Location = New System.Drawing.Point(34, 365)
        Me.lblMedical.Name = "lblMedical"
        Me.lblMedical.Size = New System.Drawing.Size(187, 25)
        Me.lblMedical.TabIndex = 12
        Me.lblMedical.Text = "Medical Records Data"
        '
        'DoctorsReport
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(983, 696)
        Me.Controls.Add(Me.lblMedical)
        Me.Controls.Add(Me.lblAppointments)
        Me.Controls.Add(Me.dgvMedicalRecords)
        Me.Controls.Add(Me.btnBack)
        Me.Controls.Add(Me.btnPrint)
        Me.Controls.Add(Me.btnGenerate)
        Me.Controls.Add(Me.dtpTo)
        Me.Controls.Add(Me.dtpFrom)
        Me.Controls.Add(Me.lblTo)
        Me.Controls.Add(Me.lblFrom)
        Me.Controls.Add(Me.lblDoctor)
        Me.Controls.Add(Me.cmbDoctor)
        Me.Controls.Add(Me.dgvDoctorReport)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "DoctorsReport"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Doctor’s Report"
        CType(Me.dgvDoctorReport, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvMedicalRecords, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvDoctorReport As DataGridView
    Friend WithEvents dgvMedicalRecords As DataGridView
    Friend WithEvents cmbDoctor As ComboBox
    Friend WithEvents lblDoctor As Label
    Friend WithEvents lblFrom As Label
    Friend WithEvents lblTo As Label
    Friend WithEvents dtpFrom As DateTimePicker
    Friend WithEvents dtpTo As DateTimePicker
    Friend WithEvents btnGenerate As Button
    Friend WithEvents btnPrint As Button
    Friend WithEvents btnBack As Button
    Friend WithEvents lblAppointments As Label
    Friend WithEvents lblMedical As Label
End Class
