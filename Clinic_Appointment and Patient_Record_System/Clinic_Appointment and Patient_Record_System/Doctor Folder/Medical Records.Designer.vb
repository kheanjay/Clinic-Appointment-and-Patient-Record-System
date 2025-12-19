<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MedicalRecords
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
        Me.grpPatientInfo = New System.Windows.Forms.GroupBox()
        Me.lblPatientID = New System.Windows.Forms.Label()
        Me.txtPatientID = New System.Windows.Forms.TextBox()
        Me.lblDiagnosis = New System.Windows.Forms.Label()
        Me.txtDiagnosis = New System.Windows.Forms.TextBox()
        Me.lblTreatment = New System.Windows.Forms.Label()
        Me.txtTreatment = New System.Windows.Forms.TextBox()
        Me.lblDoctor = New System.Windows.Forms.Label()
        Me.txtDoctor = New System.Windows.Forms.TextBox()
        Me.lblVisitDate = New System.Windows.Forms.Label()
        Me.dtpVisitDate = New System.Windows.Forms.DateTimePicker()
        Me.dgvRecords = New System.Windows.Forms.DataGridView()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnBack = New System.Windows.Forms.Button()

        CType(Me.dgvRecords, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpPatientInfo.SuspendLayout()
        Me.SuspendLayout()
        '
        ' Title
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.DarkCyan
        Me.lblTitle.Location = New System.Drawing.Point(220, 10)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(260, 41)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Medical Records"
        '
        ' Patient Info GroupBox
        '
        Me.grpPatientInfo.Controls.Add(Me.lblPatientID)
        Me.grpPatientInfo.Controls.Add(Me.txtPatientID)
        Me.grpPatientInfo.Controls.Add(Me.lblDiagnosis)
        Me.grpPatientInfo.Controls.Add(Me.txtDiagnosis)
        Me.grpPatientInfo.Controls.Add(Me.lblTreatment)
        Me.grpPatientInfo.Controls.Add(Me.txtTreatment)
        Me.grpPatientInfo.Controls.Add(Me.lblDoctor)
        Me.grpPatientInfo.Controls.Add(Me.txtDoctor)
        Me.grpPatientInfo.Controls.Add(Me.lblVisitDate)
        Me.grpPatientInfo.Controls.Add(Me.dtpVisitDate)
        Me.grpPatientInfo.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.grpPatientInfo.Location = New System.Drawing.Point(20, 60)
        Me.grpPatientInfo.Name = "grpPatientInfo"
        Me.grpPatientInfo.Size = New System.Drawing.Size(720, 180)
        Me.grpPatientInfo.TabIndex = 1
        Me.grpPatientInfo.TabStop = False
        Me.grpPatientInfo.Text = "Patient Information"
        '
        ' Labels and TextBoxes
        '
        Me.lblPatientID.AutoSize = True
        Me.lblPatientID.Location = New System.Drawing.Point(20, 40)
        Me.lblPatientID.Text = "Patient ID:"
        Me.txtPatientID.Location = New System.Drawing.Point(120, 37)
        Me.txtPatientID.Size = New System.Drawing.Size(200, 30)

        Me.lblDiagnosis.AutoSize = True
        Me.lblDiagnosis.Location = New System.Drawing.Point(20, 75)
        Me.lblDiagnosis.Text = "Diagnosis:"
        Me.txtDiagnosis.Location = New System.Drawing.Point(120, 72)
        Me.txtDiagnosis.Size = New System.Drawing.Size(250, 50)
        Me.txtDiagnosis.Multiline = True

        Me.lblTreatment.AutoSize = True
        Me.lblTreatment.Location = New System.Drawing.Point(20, 130)
        Me.lblTreatment.Text = "Treatment:"
        Me.txtTreatment.Location = New System.Drawing.Point(120, 127)
        Me.txtTreatment.Size = New System.Drawing.Size(250, 50)
        Me.txtTreatment.Multiline = True

        Me.lblDoctor.AutoSize = True
        Me.lblDoctor.Location = New System.Drawing.Point(400, 40)
        Me.lblDoctor.Text = "Doctor:"
        Me.txtDoctor.Location = New System.Drawing.Point(480, 37)
        Me.txtDoctor.Size = New System.Drawing.Size(220, 30)

        Me.lblVisitDate.AutoSize = True
        Me.lblVisitDate.Location = New System.Drawing.Point(400, 75)
        Me.lblVisitDate.Text = "Visit Date:"
        Me.dtpVisitDate.Location = New System.Drawing.Point(480, 72)
        Me.dtpVisitDate.Size = New System.Drawing.Size(220, 30)
        '
        ' DataGridView
        '
        Me.dgvRecords.BackgroundColor = System.Drawing.Color.WhiteSmoke
        Me.dgvRecords.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvRecords.Location = New System.Drawing.Point(20, 260)
        Me.dgvRecords.Name = "dgvRecords"
        Me.dgvRecords.RowHeadersVisible = False
        Me.dgvRecords.RowTemplate.Height = 28
        Me.dgvRecords.Size = New System.Drawing.Size(720, 180)
        Me.dgvRecords.TabIndex = 2
        '
        ' Buttons
        '
        Me.btnSave.BackColor = System.Drawing.Color.SeaGreen
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(20, 460)
        Me.btnSave.Size = New System.Drawing.Size(100, 35)
        Me.btnSave.Text = "Save"

        Me.btnUpdate.BackColor = System.Drawing.Color.DodgerBlue
        Me.btnUpdate.ForeColor = System.Drawing.Color.White
        Me.btnUpdate.Location = New System.Drawing.Point(140, 460)
        Me.btnUpdate.Size = New System.Drawing.Size(100, 35)
        Me.btnUpdate.Text = "Update"

        Me.btnDelete.BackColor = System.Drawing.Color.Crimson
        Me.btnDelete.ForeColor = System.Drawing.Color.White
        Me.btnDelete.Location = New System.Drawing.Point(260, 460)
        Me.btnDelete.Size = New System.Drawing.Size(100, 35)
        Me.btnDelete.Text = "Delete"

        Me.btnClear.BackColor = System.Drawing.Color.Gray
        Me.btnClear.ForeColor = System.Drawing.Color.White
        Me.btnClear.Location = New System.Drawing.Point(380, 460)
        Me.btnClear.Size = New System.Drawing.Size(100, 35)
        Me.btnClear.Text = "Clear"

        Me.btnBack.BackColor = System.Drawing.Color.Orange
        Me.btnBack.ForeColor = System.Drawing.Color.White
        Me.btnBack.Location = New System.Drawing.Point(620, 460)
        Me.btnBack.Size = New System.Drawing.Size(120, 35)
        Me.btnBack.Text = "Back"
        '
        ' MedicalRecords Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(760, 510)
        Me.Controls.Add(Me.btnBack)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnUpdate)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.dgvRecords)
        Me.Controls.Add(Me.grpPatientInfo)
        Me.Controls.Add(Me.lblTitle)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Medical Records"

        CType(Me.dgvRecords, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpPatientInfo.ResumeLayout(False)
        Me.grpPatientInfo.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents grpPatientInfo As GroupBox
    Friend WithEvents lblPatientID As Label
    Friend WithEvents txtPatientID As TextBox
    Friend WithEvents lblDiagnosis As Label
    Friend WithEvents txtDiagnosis As TextBox
    Friend WithEvents lblTreatment As Label
    Friend WithEvents txtTreatment As TextBox
    Friend WithEvents lblDoctor As Label
    Friend WithEvents txtDoctor As TextBox
    Friend WithEvents lblVisitDate As Label
    Friend WithEvents dtpVisitDate As DateTimePicker
    Friend WithEvents dgvRecords As DataGridView
    Friend WithEvents btnSave As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnBack As Button
End Class
