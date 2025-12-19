Imports System.Data.SqlClient
Imports System.Globalization
Imports System.IO

Public Class PatientProfile
    Private connectionString As String = "Server=MSI;Database=PatientDB;User Id=sa;Password=B1Admin;"
    Private _patientID As Integer = -1   ' Used for passing a PatientID if needed
    Private selectedID As Integer = -1   ' For selecting a patient in DataGridView

    ' Constructor – allows opening this form with a specific patient ID
    Public Sub New(Optional patientId As Integer = -1)
        InitializeComponent()
        _patientID = patientId
    End Sub

    ' Load patients list when the form opens
    Private Sub PatientProfile_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadPatients()

        ' If opened for a specific patient, load their info automatically
        If _patientID <> -1 Then
            LoadSpecificPatient(_patientID)
        End If
    End Sub

    ' Load all patients into the DataGridView
    Private Sub LoadPatients()
        Try
            Using con As New SqlConnection(connectionString)
                Dim query As String = "SELECT PatientID, FirstName, LastName, Contact, DOB, Gender, Email, MedicalHistory FROM Patients"
                Dim cmd As New SqlCommand(query, con)
                Dim adapter As New SqlDataAdapter(cmd)
                Dim dt As New DataTable()
                adapter.Fill(dt)
                dgvPatients.DataSource = dt
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading patients: " & ex.Message)
        End Try
    End Sub

    ' Load a specific patient’s record (used when opened from Patient_List)
    Private Sub LoadSpecificPatient(patientId As Integer)
        Try
            Using con As New SqlConnection(connectionString)
                con.Open()
                Dim query As String = "SELECT * FROM Patients WHERE PatientID=@ID"
                Dim cmd As New SqlCommand(query, con)
                cmd.Parameters.AddWithValue("@ID", patientId)
                Dim reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    txtFirstName.Text = reader("FirstName").ToString()
                    txtLastName.Text = reader("LastName").ToString()
                    txtContact.Text = reader("Contact").ToString()
                    cboGender.Text = reader("Gender").ToString()
                    txtEmail.Text = reader("Email").ToString()
                    txtMedicalHistory.Text = reader("MedicalHistory").ToString()
                    dtpDOB.Value = Convert.ToDateTime(reader("DOB"))

                    If Not IsDBNull(reader("Photo")) Then
                        Dim imgBytes As Byte() = CType(reader("Photo"), Byte())
                        Using ms As New MemoryStream(imgBytes)
                            picProfile.Image = Image.FromStream(ms)
                        End Using
                    End If
                    selectedID = patientId
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading patient details: " & ex.Message)
        End Try
    End Sub

    ' SAVE patient record
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            Using con As New SqlConnection(connectionString)
                con.Open()
                Dim ms As New MemoryStream()
                If picProfile.Image IsNot Nothing Then
                    picProfile.Image.Save(ms, picProfile.Image.RawFormat)
                End If
                Dim query As String = "INSERT INTO Patients (FirstName, LastName, Contact, DOB, Gender, Email, MedicalHistory, Photo) 
                                       VALUES (@FirstName, @LastName, @Contact, @DOB, @Gender, @Email, @MedicalHistory, @Photo)"
                Dim cmd As New SqlCommand(query, con)
                cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text)
                cmd.Parameters.AddWithValue("@LastName", txtLastName.Text)
                cmd.Parameters.AddWithValue("@Contact", txtContact.Text)
                cmd.Parameters.AddWithValue("@DOB", dtpDOB.Value)
                cmd.Parameters.AddWithValue("@Gender", cboGender.Text)
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text)
                cmd.Parameters.AddWithValue("@MedicalHistory", txtMedicalHistory.Text)
                cmd.Parameters.AddWithValue("@Photo", ms.ToArray())
                cmd.ExecuteNonQuery()
            End Using
            MessageBox.Show("Patient saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadPatients()
            ClearInputs()
        Catch ex As Exception
            MessageBox.Show("Error saving patient: " & ex.Message)
        End Try
    End Sub

    ' UPDATE patient record
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If selectedID = -1 Then
            MessageBox.Show("Select a patient to update.")
            Return
        End If

        Try
            Using con As New SqlConnection(connectionString)
                con.Open()
                Dim ms As New MemoryStream()
                If picProfile.Image IsNot Nothing Then
                    picProfile.Image.Save(ms, picProfile.Image.RawFormat)
                End If
                Dim query As String = "UPDATE Patients SET FirstName=@FirstName, LastName=@LastName, Contact=@Contact, DOB=@DOB, 
                                        Gender=@Gender, Email=@Email, MedicalHistory=@MedicalHistory, Photo=@Photo WHERE PatientID=@ID"
                Dim cmd As New SqlCommand(query, con)
                cmd.Parameters.AddWithValue("@ID", selectedID)
                cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text)
                cmd.Parameters.AddWithValue("@LastName", txtLastName.Text)
                cmd.Parameters.AddWithValue("@Contact", txtContact.Text)
                cmd.Parameters.AddWithValue("@DOB", dtpDOB.Value)
                cmd.Parameters.AddWithValue("@Gender", cboGender.Text)
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text)
                cmd.Parameters.AddWithValue("@MedicalHistory", txtMedicalHistory.Text)
                cmd.Parameters.AddWithValue("@Photo", ms.ToArray())
                cmd.ExecuteNonQuery()
            End Using
            MessageBox.Show("Patient updated successfully!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadPatients()
            ClearInputs()
        Catch ex As Exception
            MessageBox.Show("Error updating patient: " & ex.Message)
        End Try
    End Sub

    ' DELETE patient record
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If selectedID = -1 Then
            MessageBox.Show("Select a patient to delete.")
            Return
        End If

        Try
            Using con As New SqlConnection(connectionString)
                con.Open()
                Dim cmd As New SqlCommand("DELETE FROM Patients WHERE PatientID=@ID", con)
                cmd.Parameters.AddWithValue("@ID", selectedID)
                cmd.ExecuteNonQuery()
            End Using
            MessageBox.Show("Patient deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadPatients()
            ClearInputs()
        Catch ex As Exception
            MessageBox.Show("Error deleting patient: " & ex.Message)
        End Try
    End Sub

    ' CLEAR input fields
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearInputs()
    End Sub

    Private Sub ClearInputs()
        txtFirstName.Clear()
        txtLastName.Clear()
        txtContact.Clear()
        txtEmail.Clear()
        txtMedicalHistory.Clear()
        cboGender.SelectedIndex = -1
        dtpDOB.Value = DateTime.Today
        picProfile.Image = Nothing
        selectedID = -1
    End Sub

    ' SELECT patient from DataGridView
    Private Sub dgvPatients_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPatients.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvPatients.Rows(e.RowIndex)
            selectedID = Convert.ToInt32(row.Cells("PatientID").Value)
            txtFirstName.Text = row.Cells("FirstName").Value.ToString()
            txtLastName.Text = row.Cells("LastName").Value.ToString()
            txtContact.Text = row.Cells("Contact").Value.ToString()
            cboGender.Text = row.Cells("Gender").Value.ToString()
            txtEmail.Text = row.Cells("Email").Value.ToString()
            txtMedicalHistory.Text = row.Cells("MedicalHistory").Value.ToString()
            dtpDOB.Value = Convert.ToDateTime(row.Cells("DOB").Value)
        End If
    End Sub

    ' UPLOAD profile photo
    Private Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
        Dim ofd As New OpenFileDialog With {.Filter = "Image Files|*.jpg;*.jpeg;*.png"}
        If ofd.ShowDialog() = DialogResult.OK Then
            picProfile.Image = Image.FromFile(ofd.FileName)
        End If
    End Sub

    ' OPEN Appointments form
    Private Sub btnAppointments_Click(sender As Object, e As EventArgs) Handles btnAppointments.Click
        Dim appointmentForm As New Appointments()
        appointmentForm.Show()
    End Sub

    Private Sub btnDoctorSched_Click(sender As Object, e As EventArgs) Handles btnDoctorSched.Click
        Dim doctorSchedForm As New DoctorSched()
        doctorSchedForm.Show()
    End Sub

    Private Sub btnSettings_Click(sender As Object, e As EventArgs) Handles btnSettings.Click
        Dim settingsForm As New Settings()
        settingsForm.Show()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim result As DialogResult = MessageBox.Show(
            "Are you sure you want to log out?",
            "Confirm Logout",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If result = DialogResult.Yes Then
            ' Hide the current form (e.g., Dashboard, Main Menu)
            Me.Hide()

            ' Show the Login form again
            Dim loginForm As New LoginForm()
            loginForm.Show()

            ' Optional: clear user session variables if you have them
            ' CurrentUser = Nothing
            ' My.Settings.LastUser = ""
            ' My.Settings.Save()
        End If
    End Sub
End Class
