Imports System.Data.SqlClient

Public Class LoginForm
    ' ⚙️ Connection string papunta sa SQL Server mo
    Private connectionString As String = "Data Source=MSI;Initial Catalog=PatientDB;Integrated Security=True"

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text.Trim()

        If username = "" OrElse password = "" Then
            MessageBox.Show("Please enter both username and password.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()

                ' 🧩 Query para i-check kung may match sa database
                Dim query As String = "SELECT Role FROM Users WHERE Username=@username AND Password=@password"
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@username", username)
                    cmd.Parameters.AddWithValue("@password", password)

                    Dim role As Object = cmd.ExecuteScalar()

                    If role IsNot Nothing Then
                        Dim userRole As String = role.ToString().Trim()

                        MessageBox.Show("Login successful!", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information)

                        ' ✅ Pag may Role, bubuksan ang tamang form
                        Select Case role.ToString()
                            Case "Patient"
                                Dim frm As New PatientProfile()
                                Me.Hide()
                                frm.ShowDialog() ' ✅ ShowDialog para siguradong lalabas design
                                Me.Show()

                            Case "Doctor"
                                Dim frm As New dashboard()
                                Me.Hide()
                                frm.ShowDialog()
                                Me.Show()

                            Case Else
                                MessageBox.Show("Unrecognized role: " & userRole, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End Select

                    Else
                        MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error connecting to database: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
