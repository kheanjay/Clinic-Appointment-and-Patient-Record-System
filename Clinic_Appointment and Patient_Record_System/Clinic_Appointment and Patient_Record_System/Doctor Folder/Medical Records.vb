Imports System.Data.SqlClient

Public Class MedicalRecords

    ' Connection string (adjust to your DB name and credentials)
    Private connectionString As String = "Server=MSI;Database=PatientDB;User Id=sa;Password=B1Admin;"

    Private Sub MedicalRecords_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadRecords()
    End Sub

    ' -------------------------------
    ' LOAD ALL RECORDS
    ' -------------------------------
    Private Sub LoadRecords()
        Try
            Using con As New SqlConnection(connectionString)
                con.Open()
                Dim query As String = "SELECT RecordID, PatientID, Diagnosis, Treatment, Doctor, VisitDate FROM MedicalRecords"
                Using cmd As New SqlCommand(query, con)
                    Dim adapter As New SqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    dgvRecords.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading records: " & ex.Message)
        End Try
    End Sub

    ' -------------------------------
    ' SAVE NEW RECORD
    ' -------------------------------
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            If txtPatientID.Text = "" Or txtDiagnosis.Text = "" Or txtTreatment.Text = "" Or txtDoctor.Text = "" Then
                MessageBox.Show("Please fill in all required fields.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Using con As New SqlConnection(connectionString)
                con.Open()
                Dim query As String = "INSERT INTO MedicalRecords (PatientID, Diagnosis, Treatment, Doctor, VisitDate) 
                                       VALUES (@PatientID, @Diagnosis, @Treatment, @Doctor, @VisitDate)"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@PatientID", txtPatientID.Text)
                    cmd.Parameters.AddWithValue("@Diagnosis", txtDiagnosis.Text)
                    cmd.Parameters.AddWithValue("@Treatment", txtTreatment.Text)
                    cmd.Parameters.AddWithValue("@Doctor", txtDoctor.Text)
                    cmd.Parameters.AddWithValue("@VisitDate", dtpVisitDate.Value)

                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Record saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End Using
            End Using
            LoadRecords()
            ClearFields()
        Catch ex As Exception
            MessageBox.Show("Error saving record: " & ex.Message)
        End Try
    End Sub

    ' -------------------------------
    ' UPDATE SELECTED RECORD
    ' -------------------------------
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            If dgvRecords.SelectedRows.Count = 0 Then
                MessageBox.Show("Please select a record to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim recordID As Integer = Convert.ToInt32(dgvRecords.SelectedRows(0).Cells("RecordID").Value)

            Using con As New SqlConnection(connectionString)
                con.Open()
                Dim query As String = "UPDATE MedicalRecords 
                                       SET PatientID=@PatientID, Diagnosis=@Diagnosis, Treatment=@Treatment, Doctor=@Doctor, VisitDate=@VisitDate 
                                       WHERE RecordID=@RecordID"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@RecordID", recordID)
                    cmd.Parameters.AddWithValue("@PatientID", txtPatientID.Text)
                    cmd.Parameters.AddWithValue("@Diagnosis", txtDiagnosis.Text)
                    cmd.Parameters.AddWithValue("@Treatment", txtTreatment.Text)
                    cmd.Parameters.AddWithValue("@Doctor", txtDoctor.Text)
                    cmd.Parameters.AddWithValue("@VisitDate", dtpVisitDate.Value)

                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Record updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End Using
            End Using
            LoadRecords()
            ClearFields()
        Catch ex As Exception
            MessageBox.Show("Error updating record: " & ex.Message)
        End Try
    End Sub

    ' -------------------------------
    ' DELETE SELECTED RECORD
    ' -------------------------------
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            If dgvRecords.SelectedRows.Count = 0 Then
                MessageBox.Show("Please select a record to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim recordID As Integer = Convert.ToInt32(dgvRecords.SelectedRows(0).Cells("RecordID").Value)

            Dim confirm = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If confirm = DialogResult.Yes Then
                Using con As New SqlConnection(connectionString)
                    con.Open()
                    Dim query As String = "DELETE FROM MedicalRecords WHERE RecordID=@RecordID"
                    Using cmd As New SqlCommand(query, con)
                        cmd.Parameters.AddWithValue("@RecordID", recordID)
                        cmd.ExecuteNonQuery()
                        MessageBox.Show("Record deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End Using
                End Using
                LoadRecords()
                ClearFields()
            End If
        Catch ex As Exception
            MessageBox.Show("Error deleting record: " & ex.Message)
        End Try
    End Sub

    ' -------------------------------
    ' CLEAR FIELDS
    ' -------------------------------
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearFields()
    End Sub

    Private Sub ClearFields()
        txtPatientID.Clear()
        txtDiagnosis.Clear()
        txtTreatment.Clear()
        txtDoctor.Clear()
        dtpVisitDate.Value = DateTime.Now
    End Sub

    ' -------------------------------
    ' FILL FORM WHEN A ROW IS SELECTED
    ' -------------------------------
    Private Sub dgvRecords_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvRecords.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvRecords.Rows(e.RowIndex)
            txtPatientID.Text = row.Cells("PatientID").Value.ToString()
            txtDiagnosis.Text = row.Cells("Diagnosis").Value.ToString()
            txtTreatment.Text = row.Cells("Treatment").Value.ToString()
            txtDoctor.Text = row.Cells("Doctor").Value.ToString()
            dtpVisitDate.Value = Convert.ToDateTime(row.Cells("VisitDate").Value)
        End If
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        ' Close the current form (PatientList)
        Me.Hide()

        ' Show the Dashboard form
        Dim dashboardForm As New Dashboard()
        dashboardForm.Show()
    End Sub
End Class
