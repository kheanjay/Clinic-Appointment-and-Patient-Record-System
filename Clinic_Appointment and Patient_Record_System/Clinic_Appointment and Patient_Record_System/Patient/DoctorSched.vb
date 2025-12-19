Imports System.Data.SqlClient
Imports System.Drawing

Public Class DoctorSched
    Private connectionString As String = "Server=MSI;Database=PatientDB;User Id=sa;Password=B1Admin;"
    Private selectedDoctor As String = ""
    Private selectedDate As Date = Date.Today

    ' 🔹 Load Event
    Private Sub DoctorSched_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadDoctors()
        mcDoctorSchedule.MaxSelectionCount = 1
    End Sub

    ' 🔹 Load all available doctors
    Private Sub LoadDoctors()
        Try
            Using con As New SqlConnection(connectionString)
                con.Open()
                Dim query As String = "SELECT DISTINCT DoctorName FROM DoctorSchedule ORDER BY DoctorName"
                Using cmd As New SqlCommand(query, con)
                    Dim dt As New DataTable()
                    dt.Load(cmd.ExecuteReader())
                    cboDoctors.DataSource = dt
                    cboDoctors.DisplayMember = "DoctorName"
                    cboDoctors.ValueMember = "DoctorName"
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading doctors: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' 🔹 When a doctor is selected
    Private Sub cboDoctors_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboDoctors.SelectedIndexChanged
        If cboDoctors.SelectedValue IsNot Nothing Then
            selectedDoctor = cboDoctors.SelectedValue.ToString()
            HighlightDoctorScheduleDates(selectedDoctor)
        End If
    End Sub

    ' 🔹 Highlight dates with existing schedules
    Private Sub HighlightDoctorScheduleDates(doctorName As String)
        Try
            mcDoctorSchedule.RemoveAllBoldedDates()

            Using con As New SqlConnection(connectionString)
                con.Open()
                Dim query As String = "SELECT DISTINCT CAST(ScheduleDate AS DATE) AS ScheduleDate FROM DoctorSchedule WHERE DoctorName=@DoctorName"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@DoctorName", doctorName)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim schedDate As Date = Convert.ToDateTime(reader("ScheduleDate"))
                            mcDoctorSchedule.AddBoldedDate(schedDate)
                        End While
                    End Using
                End Using
            End Using

            mcDoctorSchedule.UpdateBoldedDates()
        Catch ex As Exception
            MessageBox.Show("Error highlighting schedule dates: " & ex.Message)
        End Try
    End Sub

    ' 🔹 When patient clicks a date
    Private Sub mcDoctorSchedule_DateSelected(sender As Object, e As DateRangeEventArgs) Handles mcDoctorSchedule.DateSelected
        selectedDate = e.Start
        If selectedDoctor <> "" Then
            ShowDoctorStatus(selectedDoctor, selectedDate)
        End If
    End Sub

    ' 🔹 Show Doctor's status
    Private Sub ShowDoctorStatus(doctorName As String, schedDate As Date)
        Try
            Using con As New SqlConnection(connectionString)
                con.Open()
                Dim query As String = "
                    SELECT TOP 1 DoctorName, StartTime, EndTime, Status
                    FROM DoctorSchedule
                    WHERE DoctorName = @DoctorName AND CAST(ScheduleDate AS DATE) = @SchedDate"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@DoctorName", doctorName)
                    cmd.Parameters.AddWithValue("@SchedDate", schedDate)

                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim startT As String = reader("StartTime").ToString()
                            Dim endT As String = reader("EndTime").ToString()
                            Dim status As String = reader("Status").ToString().Trim()

                            Dim statusText As String = ""
                            Select Case status.ToLower()
                                Case "present", "on duty"
                                    statusText = $"🟢 On Duty ({startT} - {endT})"
                                Case "leave"
                                    statusText = $"🔴 On Leave"
                                Case "absent"
                                    statusText = $"⚫ Absent"
                                Case Else
                                    statusText = $"⚪ No Schedule"
                            End Select

                            MessageBox.Show($"{doctorName} is {statusText} on {schedDate.ToLongDateString()}.", "Doctor Status", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Else
                            MessageBox.Show($"{doctorName} has no schedule on {schedDate.ToLongDateString()}.", "No Schedule", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading doctor status: " & ex.Message)
        End Try
    End Sub

    ' 🔹 Check doctor availability in selected time range
    Private Sub btnCheckAvailability_Click(sender As Object, e As EventArgs) Handles btnCheckAvailability.Click
        If cboDoctors.SelectedValue Is Nothing Then
            MessageBox.Show("Please select a doctor first.", "Missing Doctor", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim doctorName As String = cboDoctors.SelectedValue.ToString()
        Dim schedDate As Date = mcDoctorSchedule.SelectionStart
        Dim startT As TimeSpan = dtStart.Value.TimeOfDay
        Dim endT As TimeSpan = dtEnd.Value.TimeOfDay

        If endT <= startT Then
            MessageBox.Show("End time must be later than start time.", "Invalid Time", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using con As New SqlConnection(connectionString)
                con.Open()

                Dim query As String = "
                    SELECT COUNT(*) 
                    FROM DoctorSchedule 
                    WHERE DoctorName = @DoctorName
                      AND CAST(ScheduleDate AS DATE) = @SchedDate
                      AND (StartTime < @EndTime AND EndTime > @StartTime)
                "

                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@DoctorName", doctorName)
                    cmd.Parameters.AddWithValue("@SchedDate", schedDate)
                    cmd.Parameters.AddWithValue("@StartTime", startT)
                    cmd.Parameters.AddWithValue("@EndTime", endT)

                    Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                    If count > 0 Then
                        MessageBox.Show("❌ The doctor already has a schedule during this time.", "Time Conflict", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Else
                        MessageBox.Show("✅ Doctor is available during this time slot!", "Available", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error checking schedule: " & ex.Message)
        End Try
    End Sub

    ' 🔹 Back button
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Dim PatientProfile As New PatientProfile()
        PatientProfile.Show()
        Me.Hide()
    End Sub
End Class
