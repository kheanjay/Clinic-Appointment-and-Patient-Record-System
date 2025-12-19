Imports System.Data.SqlClient
Imports System.Drawing

Public Class DoctorsCalendar
    Private connectionString As String = "Server=MSI;Database=PatientDB;User Id=sa;Password=B1Admin;"
    Private selectedDate As Date

    ' Form Load
    Private Sub DoctorsCalendar_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        selectedDate = Date.Today
        lblSelectedDate.Text = "Selected Date: " & selectedDate.ToLongDateString()
        LoadSchedule()
        HighlightCalendar()
    End Sub

    ' Handle date selection
    Private Sub monthCalendar_DateChanged(sender As Object, e As DateRangeEventArgs) Handles monthCalendar.DateChanged
        selectedDate = e.Start
        lblSelectedDate.Text = "Selected Date: " & selectedDate.ToLongDateString()
        LoadSchedule()
        HighlightCalendar()
    End Sub

    ' Load schedule data for selected date
    Private Sub LoadSchedule()
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim query As String = "
                    SELECT ScheduleID, DoctorName, StartTime, EndTime, ScheduleDate, Status 
                    FROM DoctorSchedule 
                    WHERE CAST(ScheduleDate AS DATE) = @ScheduleDate
                    ORDER BY StartTime ASC"
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@ScheduleDate", selectedDate.Date)
                    Dim adapter As New SqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    dgvSchedule.DataSource = dt
                End Using
            End Using

            ' Format DataGridView columns safely
            If dgvSchedule.Columns.Contains("ScheduleID") Then dgvSchedule.Columns("ScheduleID").Visible = False
            If dgvSchedule.Columns.Contains("DoctorName") Then dgvSchedule.Columns("DoctorName").HeaderText = "Doctor"
            If dgvSchedule.Columns.Contains("StartTime") Then dgvSchedule.Columns("StartTime").HeaderText = "Start Time"
            If dgvSchedule.Columns.Contains("EndTime") Then dgvSchedule.Columns("EndTime").HeaderText = "End Time"
            If dgvSchedule.Columns.Contains("ScheduleDate") Then dgvSchedule.Columns("ScheduleDate").HeaderText = "Date"
            If dgvSchedule.Columns.Contains("Status") Then dgvSchedule.Columns("Status").HeaderText = "Status"

            ' Color rows based on status
            For Each row As DataGridViewRow In dgvSchedule.Rows
                If row.Cells("Status").Value IsNot Nothing Then
                    Dim status As String = row.Cells("Status").Value.ToString().Trim().ToLower()
                    Select Case status
                        Case "present"
                            row.DefaultCellStyle.BackColor = Color.LightGreen
                        Case "leave"
                            row.DefaultCellStyle.BackColor = Color.Orange
                        Case "absent"
                            row.DefaultCellStyle.BackColor = Color.LightGray
                    End Select
                End If
            Next

        Catch ex As Exception
            MessageBox.Show("Error loading schedule: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Add new schedule
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If String.IsNullOrWhiteSpace(txtDoctorName.Text) OrElse
           cmbStartTime.SelectedIndex = -1 OrElse cmbEndTime.SelectedIndex = -1 OrElse cboStatus.SelectedIndex = -1 Then
            MessageBox.Show("Please complete all fields before adding.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim query As String = "
                    INSERT INTO DoctorSchedule (DoctorName, StartTime, EndTime, ScheduleDate, Status)
                    VALUES (@DoctorName, @StartTime, @EndTime, @ScheduleDate, @Status)"
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@DoctorName", txtDoctorName.Text)
                    cmd.Parameters.AddWithValue("@StartTime", cmbStartTime.Text)
                    cmd.Parameters.AddWithValue("@EndTime", cmbEndTime.Text)
                    cmd.Parameters.AddWithValue("@ScheduleDate", selectedDate)
                    cmd.Parameters.AddWithValue("@Status", cboStatus.Text)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Schedule added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadSchedule()
            HighlightCalendar()
            ClearFields()

        Catch ex As Exception
            MessageBox.Show("Error adding schedule: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Edit selected schedule
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If dgvSchedule.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a schedule to edit.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim scheduleID As Integer = dgvSchedule.SelectedRows(0).Cells("ScheduleID").Value

        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim query As String = "
                    UPDATE DoctorSchedule 
                    SET DoctorName=@DoctorName, StartTime=@StartTime, EndTime=@EndTime, Status=@Status 
                    WHERE ScheduleID=@ScheduleID"
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@DoctorName", txtDoctorName.Text)
                    cmd.Parameters.AddWithValue("@StartTime", cmbStartTime.Text)
                    cmd.Parameters.AddWithValue("@EndTime", cmbEndTime.Text)
                    cmd.Parameters.AddWithValue("@Status", cboStatus.Text)
                    cmd.Parameters.AddWithValue("@ScheduleID", scheduleID)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Schedule updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadSchedule()
            HighlightCalendar()
            ClearFields()

        Catch ex As Exception
            MessageBox.Show("Error updating schedule: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Delete schedule
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If dgvSchedule.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a schedule to delete.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim scheduleID As Integer = dgvSchedule.SelectedRows(0).Cells("ScheduleID").Value

        If MessageBox.Show("Are you sure you want to delete this schedule?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                Using conn As New SqlConnection(connectionString)
                    conn.Open()
                    Dim query As String = "DELETE FROM DoctorSchedule WHERE ScheduleID=@ScheduleID"
                    Using cmd As New SqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@ScheduleID", scheduleID)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using

                MessageBox.Show("Schedule deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadSchedule()
                HighlightCalendar()

            Catch ex As Exception
                MessageBox.Show("Error deleting schedule: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ' Highlight calendar dates that have schedules
    Private Sub HighlightCalendar()
        Try
            monthCalendar.RemoveAllBoldedDates()
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim query As String = "SELECT DISTINCT ScheduleDate FROM DoctorSchedule"
                Using cmd As New SqlCommand(query, conn)
                    Dim reader As SqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        Dim schedDate As Date = Convert.ToDateTime(reader("ScheduleDate"))
                        monthCalendar.AddBoldedDate(schedDate)
                    End While
                End Using
            End Using
            monthCalendar.UpdateBoldedDates()
        Catch ex As Exception
            MessageBox.Show("Error highlighting calendar: " & ex.Message)
        End Try
    End Sub

    ' When a row is selected
    Private Sub dgvSchedule_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSchedule.CellClick
        If e.RowIndex >= 0 Then
            txtDoctorName.Text = dgvSchedule.Rows(e.RowIndex).Cells("DoctorName").Value.ToString()
            cmbStartTime.Text = dgvSchedule.Rows(e.RowIndex).Cells("StartTime").Value.ToString()
            cmbEndTime.Text = dgvSchedule.Rows(e.RowIndex).Cells("EndTime").Value.ToString()
            cboStatus.Text = dgvSchedule.Rows(e.RowIndex).Cells("Status").Value.ToString()
        End If
    End Sub

    ' Clear input fields
    Private Sub ClearFields()
        txtDoctorName.Clear()
        cmbStartTime.SelectedIndex = -1
        cmbEndTime.SelectedIndex = -1
        cboStatus.SelectedIndex = -1
    End Sub

    ' Close form
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Hide()
        Dim dashboardForm As New Dashboard()
        dashboardForm.Show()
    End Sub
End Class
