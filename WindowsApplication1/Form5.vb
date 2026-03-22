Imports System.Data.SqlClient
Imports System.Security.Cryptography
Imports System.Text

Public Class NewPasswordForm

    Dim connectionString As String = "Data Source=SAMITH\SQLEXPRESS;Initial Catalog=register;Integrated Security=True"
    Dim userEmail As String


    Public Sub New(ByVal email As String)
        InitializeComponent()
        userEmail = email
    End Sub

    Private Function HashPassword(ByVal password As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(password)
            Dim hash As Byte() = sha256.ComputeHash(bytes)
            Return Convert.ToBase64String(hash)
        End Using
    End Function

    Private Function AreTextboxesEmpty(ByVal container As Control) As Boolean
        For Each ctrl As Control In container.Controls
            If TypeOf ctrl Is TextBox Then
                If String.IsNullOrWhiteSpace(CType(ctrl, TextBox).Text) Then
                    Return True
                End If
            End If
        Next
        Return False
    End Function


    Private Sub btnChangePassword_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnChangePassword.Click

        If AreTextboxesEmpty(Me) Then
            MessageBox.Show("⚠ Please fill in all required fields!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If


        If txtNewPassword.Text <> txtConfirmPassword.Text Then
            MessageBox.Show("⚠ Passwords do not match!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If


        Try
            Using con As New SqlConnection(connectionString)
                con.Open()
                Dim query As String = "UPDATE register SET [Password] = @Password WHERE Email = @Email"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@Password", HashPassword(txtNewPassword.Text))
                    cmd.Parameters.AddWithValue("@Email", userEmail)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("✅ Password changed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)


            LoginForm.Show()
            Me.Close()

        Catch ex As Exception
            MessageBox.Show("❌ Error updating password: " & ex.Message)
        End Try
    End Sub

    Private Sub NewPasswordForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class
