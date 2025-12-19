Imports System.Data.SqlClient
Imports System.Drawing.Printing

Public Class DoctorsReport

    Private connectionString As String = "Server=MSI;Database=PatientDB;User Id=sa;Password=B1Admin;"
    Private printDocument As New PrintDocument()
    Private printPreview As New PrintPreviewDialog()
    Private reportTable As DataTable

    '========================================
    '  Load Form
    '========================================
    Private Sub DoctorsReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadDoctors()
        LoadReports()
        AddHandler printDocument.PrintPage, AddressOf PrintDocument_PrintPage
    End Sub

    Private Sub DoctorsReport_Activated(sender As Object, e As EventArgs) Handles MyBase.Activated
        LoadDoctors()
    End Sub

    '========================================
    ' Load Doctor Names from Database
    '========================================
    Private Sub LoadDoctors()
        Using conn As New SqlConnection(connectionString)
            Dim query As String = "SELECT DISTINCT DoctorName FROM Appointments ORDER BY DoctorName"
            Dim da As New SqlDataAdapter(query, conn)
            Dim dt As New DataTable()
            da.Fill(dt)

            cmbDoctor.DataSource = dt
            cmbDoctor.DisplayMember = "DoctorName"
            cmbDoctor.ValueMember = "DoctorName"
            cmbDoctor.SelectedIndex = -1
        End Using
    End Sub

    '========================================
    '  Load All Reports
    '========================================
    Private Sub LoadReports(Optional doctorName As String = "", Optional dateFrom As Date? = Nothing, Optional dateTo As Date? = Nothing)
        Using conn As New SqlConnection(connectionString)
            Dim query As String = "SELECT CreatedAt, PatientName, DoctorName, AppointmentDate, AppointmentTime, Reason, Status FROM Appointments WHERE 1=1"

            If doctorName <> "" Then
                query &= " AND DoctorName = @DoctorName"
            End If

            If dateFrom.HasValue AndAlso dateTo.HasValue Then
                query &= " AND AppointmentDate BETWEEN @DateFrom AND @DateTo"
            End If

            query &= " ORDER BY AppointmentDate DESC, AppointmentTime"

            Using cmd As New SqlCommand(query, conn)
                If doctorName <> "" Then
                    cmd.Parameters.AddWithValue("@DoctorName", doctorName)
                End If

                If dateFrom.HasValue AndAlso dateTo.HasValue Then
                    cmd.Parameters.AddWithValue("@DateFrom", dateFrom.Value)
                    cmd.Parameters.AddWithValue("@DateTo", dateTo.Value)
                End If

                Dim da As New SqlDataAdapter(cmd)
                reportTable = New DataTable()
                da.Fill(reportTable)
                dgvDoctorReport.DataSource = reportTable
            End Using
        End Using
    End Sub

    '========================================
    ' Generate Report Button
    '========================================
    Private Sub btnGenerate_Click(sender As Object, e As EventArgs) Handles btnGenerate.Click
        If cmbDoctor.SelectedIndex = -1 Then
            MessageBox.Show("Please select a doctor.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim doctorName As String = cmbDoctor.Text
        Dim dateFrom As Date = dtpFrom.Value.Date
        Dim dateTo As Date = dtpTo.Value.Date

        LoadAppointments(doctorName, dateFrom, dateTo)
        LoadMedicalRecords(doctorName, dateFrom, dateTo)
    End Sub
    Private Sub LoadAppointments(doctor As String, dateFrom As Date, dateTo As Date)
        Using conn As New SqlConnection(connectionString)
            Dim query As String = "
            SELECT CreatedAt, PatientName, DoctorName, AppointmentDate, AppointmentTime, Reason, Status
            FROM Appointments
            WHERE DoctorName = @Doctor
              AND CAST(AppointmentDate AS DATE) BETWEEN @DateFrom AND @DateTo
            ORDER BY AppointmentDate DESC, AppointmentTime"

            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@Doctor", doctor)
                cmd.Parameters.AddWithValue("@DateFrom", dateFrom)
                cmd.Parameters.AddWithValue("@DateTo", dateTo)

                Dim da As New SqlDataAdapter(cmd)
                reportTable = New DataTable()
                da.Fill(reportTable)
                dgvDoctorReport.DataSource = reportTable
            End Using
        End Using
    End Sub


    Private Sub LoadMedicalRecords(doctor As String, dateFrom As Date, dateTo As Date)
        Using conn As New SqlConnection(connectionString)
            Dim query As String = "
            SELECT M.RecordID, P.PatientID, M.Diagnosis, M.Treatment, M.VisitDate, M.Doctor
            FROM MedicalRecords M
            INNER JOIN Patients P ON M.PatientID = P.PatientID
            WHERE M.Doctor = @Doctor AND M.VisitDate BETWEEN @DateFrom AND @DateTo
            ORDER BY M.VisitDate DESC"
            Dim da As New SqlDataAdapter(query, conn)
            da.SelectCommand.Parameters.AddWithValue("@Doctor", doctor)
            da.SelectCommand.Parameters.AddWithValue("@DateFrom", dateFrom)
            da.SelectCommand.Parameters.AddWithValue("@DateTo", dateTo)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvMedicalRecords.DataSource = dt
        End Using
    End Sub

    '========================================
    ' Print Button
    '========================================
    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        If reportTable Is Nothing OrElse reportTable.Rows.Count = 0 Then
            MessageBox.Show("No data available to print.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        printPreview.Document = printDocument
        printPreview.WindowState = FormWindowState.Maximized
        printPreview.ShowDialog()
    End Sub

    '========================================
    ' Print Document Content
    '========================================
    Private Sub PrintDocument_PrintPage(sender As Object, e As PrintPageEventArgs)
        Dim fontTitle As New Font("Segoe UI", 14, FontStyle.Bold)
        Dim fontHeader As New Font("Segoe UI", 10, FontStyle.Bold)
        Dim fontBody As New Font("Segoe UI", 10)
        Dim brush As New SolidBrush(Color.Black)

        Dim yPos As Integer = 60
        Dim leftMargin As Integer = e.MarginBounds.Left
        Dim rightMargin As Integer = e.MarginBounds.Right

        '===============================
        '  HEADER
        '===============================
        e.Graphics.DrawString("Doctor’s Report", fontTitle, brush, leftMargin, yPos)
        yPos += 30
        e.Graphics.DrawString("Doctor: " & cmbDoctor.Text, fontBody, brush, leftMargin, yPos)
        yPos += 20
        e.Graphics.DrawString("Date Range: " & dtpFrom.Value.ToShortDateString() & " - " & dtpTo.Value.ToShortDateString(), fontBody, brush, leftMargin, yPos)
        yPos += 40

        '===============================
        '  SECTION 1 - APPOINTMENTS
        '===============================
        e.Graphics.DrawString("APPOINTMENTS", fontHeader, brush, leftMargin, yPos)
        yPos += 25

        Dim headers1() As String = {"Patient Name", "Date", "Time", "Reason", "Status"}
        Dim xPos1() As Integer = {leftMargin, leftMargin + 200, leftMargin + 320, leftMargin + 430, leftMargin + 650}

        For i As Integer = 0 To headers1.Length - 1
            e.Graphics.DrawString(headers1(i), fontHeader, brush, xPos1(i), yPos)
        Next

        yPos += 25
        e.Graphics.DrawLine(Pens.Black, leftMargin, yPos, rightMargin, yPos)
        yPos += 10

        ' Print appointment rows
        For Each row As DataRow In reportTable.Rows
            e.Graphics.DrawString(row("PatientName").ToString(), fontBody, brush, xPos1(0), yPos)
            e.Graphics.DrawString(Convert.ToDateTime(row("AppointmentDate")).ToShortDateString(), fontBody, brush, xPos1(1), yPos)
            e.Graphics.DrawString(row("AppointmentTime").ToString(), fontBody, brush, xPos1(2), yPos)
            e.Graphics.DrawString(row("Reason").ToString(), fontBody, brush, xPos1(3), yPos)
            e.Graphics.DrawString(row("Status").ToString(), fontBody, brush, xPos1(4), yPos)
            yPos += 25

            ' Page break
            If yPos > e.MarginBounds.Bottom - 100 Then
                e.HasMorePages = True
                Return
            End If
        Next

        yPos += 40
        e.Graphics.DrawLine(Pens.Black, leftMargin, yPos, rightMargin, yPos)
        yPos += 20

        '===============================
        '  SECTION 2 - MEDICAL RECORDS
        '===============================
        e.Graphics.DrawString("MEDICAL RECORDS", fontHeader, brush, leftMargin, yPos)
        yPos += 25

        Dim headers2() As String = {"Patient ID", "Diagnosis", "Treatment", "Visit Date"}
        Dim xPos2() As Integer = {leftMargin, leftMargin + 150, leftMargin + 350, leftMargin + 650}

        For i As Integer = 0 To headers2.Length - 1
            e.Graphics.DrawString(headers2(i), fontHeader, brush, xPos2(i), yPos)
        Next

        yPos += 25
        e.Graphics.DrawLine(Pens.Black, leftMargin, yPos, rightMargin, yPos)
        yPos += 10

        ' Get medical record table from DataGridView
        Dim medicalTable As DataTable = TryCast(dgvMedicalRecords.DataSource, DataTable)

        If medicalTable IsNot Nothing Then
            For Each row As DataRow In medicalTable.Rows
                e.Graphics.DrawString(row("PatientID").ToString(), fontBody, brush, xPos2(0), yPos)
                e.Graphics.DrawString(row("Diagnosis").ToString(), fontBody, brush, xPos2(1), yPos)
                e.Graphics.DrawString(row("Treatment").ToString(), fontBody, brush, xPos2(2), yPos)
                e.Graphics.DrawString(Convert.ToDateTime(row("VisitDate")).ToShortDateString(), fontBody, brush, xPos2(3), yPos)
                yPos += 25

                ' Page break handling
                If yPos > e.MarginBounds.Bottom - 50 Then
                    e.HasMorePages = True
                    Return
                End If
            Next
        Else
            e.Graphics.DrawString("No medical records available for this doctor and date range.", fontBody, brush, leftMargin, yPos)
            yPos += 25
        End If

        e.HasMorePages = False
    End Sub


    '========================================
    ' Close Button
    '========================================
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        ' Close the current form (PatientList)
        Me.Hide()

        ' Show the Dashboard form
        Dim dashboardForm As New Dashboard()
        dashboardForm.Show()
    End Sub

End Class
