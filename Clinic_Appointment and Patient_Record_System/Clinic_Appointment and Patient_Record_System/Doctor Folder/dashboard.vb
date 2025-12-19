Imports System.Data.SqlClient
Imports System.Windows.Forms.DataVisualization.Charting

Public Class Dashboard

    ' ✅ Connection string (update your server name if needed)
    Private ReadOnly connectionString As String = "Server=MSI;Database=PatientDB;User Id=sa;Password=B1Admin;"

    Private Sub Dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            LoadDashboardStats()
            LoadPatientChart()
            lblTitle.Text = "Dashboard Overview"
        Catch ex As Exception
            MessageBox.Show("Error initializing dashboard: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' 🔹 Load total patients this month and today's appointments
    Private Sub LoadDashboardStats()
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()

                ' ✅ Total patients registered this month
                Dim totalPatientsQuery As String =
                    "SELECT COUNT(*) FROM Patients WHERE MONTH(DateCreated) = MONTH(GETDATE()) AND YEAR(DateCreated) = YEAR(GETDATE())"
                Using totalPatientsCmd As New SqlCommand(totalPatientsQuery, conn)
                    Dim totalPatients As Integer = Convert.ToInt32(totalPatientsCmd.ExecuteScalar())
                    lblTotalPatients.Text = $"Total Patients (This Month): {totalPatients}"
                End Using

                ' ✅ Today's appointments
                Dim todayAppointmentsQuery As String =
                    "SELECT COUNT(*) FROM Appointments WHERE CAST(AppointmentDate AS DATE) = CAST(GETDATE() AS DATE)"
                Using todayAppointmentsCmd As New SqlCommand(todayAppointmentsQuery, conn)
                    Dim todayAppointments As Integer = Convert.ToInt32(todayAppointmentsCmd.ExecuteScalar())
                    lblAppointments.Text = $"Today's Appointments: {todayAppointments}"
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading dashboard data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' 🔹 Load patient registration chart (patients per month)
    Private Sub LoadPatientChart()
        Try
            chartPatients.Series.Clear()
            chartPatients.ChartAreas.Clear()

            ' Create chart area
            Dim chartArea As New ChartArea("MainArea")
            With chartArea
                .AxisX.Title = "Month"
                .AxisY.Title = "Number of Patients"
                .AxisX.Interval = 1
                .AxisX.MajorGrid.Enabled = False
                .AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dot
            End With
            chartPatients.ChartAreas.Add(chartArea)

            ' Create series
            Dim series As New Series("PatientsPerMonth")
            With series
                .ChartType = SeriesChartType.Column
                .Color = Color.FromArgb(59, 130, 246)
                .IsValueShownAsLabel = True
                .LabelForeColor = Color.Black
                .Font = New Font("Segoe UI", 9, FontStyle.Bold)
            End With
            chartPatients.Series.Add(series)

            ' ✅ Prepare months dictionary (to fill even if 0 patients)
            Dim monthNames As String() = {
                "January", "February", "March", "April", "May", "June",
                "July", "August", "September", "October", "November", "December"
            }
            Dim patientCounts As New Dictionary(Of String, Integer)
            For Each m In monthNames
                patientCounts(m) = 0
            Next

            ' ✅ Fetch from database
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim query As String =
                    "SELECT DATENAME(MONTH, DateCreated) AS MonthName, COUNT(*) AS Total
                     FROM Patients
                     WHERE YEAR(DateCreated) = YEAR(GETDATE())
                     GROUP BY DATENAME(MONTH, DateCreated), MONTH(DateCreated)
                     ORDER BY MONTH(DateCreated)"
                Using cmd As New SqlCommand(query, conn)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim monthName As String = reader("MonthName").ToString()
                            Dim count As Integer = Convert.ToInt32(reader("Total"))
                            If patientCounts.ContainsKey(monthName) Then
                                patientCounts(monthName) = count
                            End If
                        End While
                    End Using
                End Using
            End Using

            ' ✅ Plot values
            For Each m In monthNames
                series.Points.AddXY(m, patientCounts(m))
            Next

        Catch ex As Exception
            MessageBox.Show("Error loading chart data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' 🔹 Navigation buttons
    Private Sub btnAppointments_Click(sender As Object, e As EventArgs) Handles btnAppointments.Click
        NavigateTo(New DoctorsCalendar())
    End Sub

    Private Sub btnPatients_Click(sender As Object, e As EventArgs) Handles btnPatients.Click
        NavigateTo(New Patient_List())
    End Sub

    Private Sub btnMedicalRecords_Click(sender As Object, e As EventArgs) Handles btnMedicalRecords.Click
        NavigateTo(New MedicalRecords())
    End Sub

    Private Sub btnReports_Click(sender As Object, e As EventArgs) Handles btnReports.Click
        NavigateTo(New DoctorsReport())
    End Sub

    ' ✅ Logout confirmation
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim result As DialogResult = MessageBox.Show(
            "Are you sure you want to log out?",
            "Confirm Logout",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If result = DialogResult.Yes Then
            Dim loginForm As New LoginForm()
            loginForm.Show()
            Me.Close()
        End If
    End Sub

    ' 🔹 Helper for navigation
    Private Sub NavigateTo(targetForm As Form)
        targetForm.Show()
        Me.Hide()
    End Sub

    Private Sub btnDoctorsCalendar_Click(sender As Object, e As EventArgs)
        NavigateTo(New DoctorsCalendar())
    End Sub
End Class
