Imports System.Data.SqlClient

Public Class Patient_List
    Private connectionString As String = "Server=MSI;Database=PatientDB;User Id=sa;Password=B1Admin;"

    Private Sub Patient_List_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetPlaceholder()
        LoadPatients()
    End Sub

    Private Sub LoadPatients(Optional keyword As String = "")
        Using conn As New SqlConnection(connectionString)
            Dim query As String = "SELECT PatientID, FirstName, LastName, Gender, Contact, DOB FROM Patients"
            If keyword <> "" AndAlso keyword <> "Search by patient name..." Then
                query &= " WHERE FirstName LIKE @search OR LastName LIKE @search"
            End If

            Using cmd As New SqlCommand(query, conn)
                If keyword <> "" AndAlso keyword <> "Search by patient name..." Then
                    cmd.Parameters.AddWithValue("@search", "%" & keyword & "%")
                End If

                Dim da As New SqlDataAdapter(cmd)
                Dim dt As New DataTable()
                da.Fill(dt)
                dgvPatients.DataSource = dt
            End Using
        End Using
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadPatients(txtSearch.Text)
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        txtSearch.Clear()
        SetPlaceholder()
        LoadPatients()
    End Sub

    Private Sub btnView_Click(sender As Object, e As EventArgs) Handles btnView.Click
        If dgvPatients.SelectedRows.Count > 0 Then
            Dim patientId As Integer = CInt(dgvPatients.SelectedRows(0).Cells("PatientID").Value)

            ' Open the Patient Profile form and pass the selected PatientID
            Dim profileForm As New PatientProfile(patientId)
            profileForm.ShowDialog()
        Else
            MessageBox.Show("Please select a patient first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub


    ' Placeholder simulation
    Private Sub SetPlaceholder()
        txtSearch.Text = "Search by patient name..."
        txtSearch.ForeColor = Color.Gray
    End Sub

    Private Sub txtSearch_Enter(sender As Object, e As EventArgs) Handles txtSearch.Enter
        If txtSearch.Text = "Search by patient name..." Then
            txtSearch.Text = ""
            txtSearch.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtSearch_Leave(sender As Object, e As EventArgs) Handles txtSearch.Leave
        If String.IsNullOrWhiteSpace(txtSearch.Text) Then
            txtSearch.Text = "Search by patient name..."
            txtSearch.ForeColor = Color.Gray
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
