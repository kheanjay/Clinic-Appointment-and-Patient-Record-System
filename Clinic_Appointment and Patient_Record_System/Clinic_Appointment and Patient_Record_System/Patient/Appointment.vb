Imports System.Data.SqlClient

Public Class Appointments

    ' Adjust connection string to your SQL Server
    Private connectionString As String = "Server=MSI;Database=PatientDB;User Id=sa;Password=B1Admin;"
    Private selectedAppointmentId As Integer = -1

    '========================================
    ' 🕐 Load Appointments
    '========================================
    Private Sub LoadAppointments()
        Using conn As New SqlConnection(connectionString)
            Dim query As String = "SELECT * FROM Appointments ORDER BY AppointmentDate, AppointmentTime"
            Dim da As New SqlDataAdapter(query, conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvAppointments.DataSource = dt
        End Using
    End Sub

    '========================================
    ' 💾 Save Appointment
    '========================================
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Using conn As New SqlConnection(connectionString)
            Dim query As String =
                "INSERT INTO Appointments (PatientName, DoctorName, AppointmentDate, AppointmentTime, Reason, Status)
                 VALUES (@PatientName, @Doctor, @Date, @Time, @Reason, @Status)"

            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@PatientName", txtPatientName.Text.Trim())
                cmd.Parameters.AddWithValue("@Doctor", txtDoctor.Text.Trim())
                cmd.Parameters.AddWithValue("@Date", dtpDate.Value.Date)
                cmd.Parameters.AddWithValue("@Time", cmbTime.Text)
                cmd.Parameters.AddWithValue("@Reason", txtReason.Text.Trim())
                cmd.Parameters.AddWithValue("@Status", "Scheduled")

                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using

        MessageBox.Show("Appointment scheduled successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        LoadAppointments()
        ClearFields()
    End Sub

    '========================================
    ' 🔁 Reschedule Appointment
    '========================================
    Private Sub btnReschedule_Click(sender As Object, e As EventArgs) Handles btnReschedule.Click
        If selectedAppointmentId = -1 Then
            MessageBox.Show("Please select an appointment to reschedule.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Using conn As New SqlConnection(connectionString)
            Dim query As String = "
                UPDATE Appointments
                SET AppointmentDate=@Date, AppointmentTime=@Time, Status=@Status
                WHERE AppointmentID=@ID"

            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@Date", dtpDate.Value.Date)
                cmd.Parameters.AddWithValue("@Time", cmbTime.Text)
                cmd.Parameters.AddWithValue("@Status", "Rescheduled")
                cmd.Parameters.AddWithValue("@ID", selectedAppointmentId)

                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using

        MessageBox.Show("Appointment rescheduled successfully!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information)
        LoadAppointments()
        ClearFields()
    End Sub

    '========================================
    ' ❌ Cancel Button — Clear Selected Row from DataGridView
    '========================================
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        If dgvAppointments.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select an appointment to cancel.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If MessageBox.Show("Are you sure you want to cancel this appointment?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            Return
        End If

        Dim selectedRow As DataGridViewRow = dgvAppointments.SelectedRows(0)
        Dim appointmentId As Integer = CInt(selectedRow.Cells("AppointmentID").Value)

        Using conn As New SqlConnection(connectionString)
            Dim query As String = "UPDATE Appointments SET Status='Cancelled' WHERE AppointmentID=@ID"
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@ID", appointmentId)
                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using

        ' Update DataGridView appearance
        selectedRow.DefaultCellStyle.BackColor = Color.LightGray
        selectedRow.DefaultCellStyle.ForeColor = Color.Red
        selectedRow.Cells("Status").Value = "❌ Cancelled"

        MessageBox.Show("Appointment successfully marked as cancelled.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    '========================================
    ' 🔄 Clear Input Fields
    '========================================
    Private Sub ClearFields()
        txtPatientName.Clear()
        txtDoctor.Clear()
        txtReason.Clear()
        cmbTime.SelectedIndex = -1
        dtpDate.Value = Date.Now
        selectedAppointmentId = -1
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearFields()
    End Sub

    '========================================
    ' 🧾 Select Appointment from Grid
    '========================================
    Private Sub dgvAppointments_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAppointments.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvAppointments.Rows(e.RowIndex)
            selectedAppointmentId = CInt(row.Cells("AppointmentID").Value)
            txtPatientName.Text = row.Cells("PatientName").Value.ToString()
            txtDoctor.Text = row.Cells("DoctorName").Value.ToString()
            dtpDate.Value = CDate(row.Cells("AppointmentDate").Value)
            cmbTime.Text = row.Cells("AppointmentTime").Value.ToString()
            txtReason.Text = row.Cells("Reason").Value.ToString()
        End If
    End Sub

    '========================================
    ' 🔄 Form Load
    '========================================
    Private Sub Appointments_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadAppointments()
    End Sub

End Class
