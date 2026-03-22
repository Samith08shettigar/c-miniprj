Imports System.Data.SqlClient

Public Class LoginForm

    Dim connectionString As String = "Data Source=SAMITH\SQLEXPRESS;Initial Catalog=register;Integrated Security=True"

    Private Sub btnExit_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private Sub chkShowPassword_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles chkShowPassword.CheckedChanged
        If chkShowPassword.Checked Then
            txtPassword.UseSystemPasswordChar = True
        Else
            txtPassword.UseSystemPasswordChar = False
        End If
    End Sub


    Private Sub btnLogin_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnLogin.Click

        If txtUsername.Text = "" Or txtPassword.Text = "" Then
            MessageBox.Show("⚠ Please enter Username and Password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If txtUsername.Text = "ADMIN" AndAlso txtPassword.Text = "Admin@123" Then
            MessageBox.Show("👑 Admin Login Successful", "Welcome Admin", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Dim adminPage As New ADMINFORM()
            adminPage.Show()
            Me.Hide()
            Exit Sub
        End If

        Try
            Using con As New SqlConnection(connectionString)
                con.Open()

                Dim query As String = "SELECT COUNT(*) FROM register WHERE Username=@Username AND Password=@Password"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@Username", txtUsername.Text)
                    cmd.Parameters.AddWithValue("@Password", txtPassword.Text)

                    Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                    If count > 0 Then
                        MessageBox.Show("✅ Login Successful", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information)

                        Dim main As New Dashboard(Me.CurrentUsername)
                        main.Show()
                        Me.Hide()

                    Else
                        MessageBox.Show("❌ Invalid Username or Password", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("❌ Database Error: " & ex.Message)
        End Try
    End Sub

    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        RegisterForm.Show()
    End Sub

    

    Private Sub LinkLabel2_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        ResetPasswordForm.Show()
    End Sub

    Public ReadOnly Property CurrentUsername As String
        Get
            Return txtUsername.Text
        End Get
    End Property

End Class
