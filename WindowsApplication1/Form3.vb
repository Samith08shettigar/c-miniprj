Imports System.Data.SqlClient
Imports System.Text.RegularExpressions

Public Class RegisterForm

    Dim connectionString As String = "Data Source=SAMITH\SQLEXPRESS;Initial Catalog=register;Integrated Security=True"

    Private Sub RegisterForm_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        Me.Text = "User Registration"
        Me.StartPosition = FormStartPosition.CenterScreen
    End Sub

    Private Sub chkShowPassword_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles chkShowPassword.CheckedChanged
        If chkShowPassword.Checked Then
            txtPassword.UseSystemPasswordChar = True
        Else
            txtPassword.UseSystemPasswordChar = False
        End If
    End Sub

    Private Sub chkShowConfirmPassword_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles chkShowConfirmPassword.CheckedChanged
        If chkShowConfirmPassword.Checked Then
            txtConfirmPassword.UseSystemPasswordChar = True
        Else
            txtConfirmPassword.UseSystemPasswordChar = False
        End If
    End Sub

    Private Function IsValidPassword(ByVal password As String) As Boolean
        Dim pattern As String = "^[A-Z](?=.*[0-9])(?=.*[!@#$%^&*(),.?""{}|<>]).+$"
        Return Regex.IsMatch(password, pattern)
    End Function

    Private Function IsValidPhone(ByVal phone As String) As Boolean
        Dim pattern As String = "^\d{10}$"
        Return Regex.IsMatch(phone, pattern)
    End Function

    Private Sub btnSubmit_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnSubmit.Click

        If txtUsername.Text = "" Or txtEmail.Text = "" Or txtPhone.Text = "" Or txtAddress.Text = "" Or txtPassword.Text = "" Or txtConfirmPassword.Text = "" Then
            MessageBox.Show("⚠ All fields are required!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If Not IsValidPhone(txtPhone.Text) Then
            MessageBox.Show("⚠ Phone number must be exactly 10 digits!", "Invalid Phone", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If txtPassword.Text <> txtConfirmPassword.Text Then
            MessageBox.Show("⚠ Passwords do not match!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If Not IsValidPassword(txtPassword.Text) Then
            MessageBox.Show("⚠ Password must start with a capital letter, include at least one number and one special character!", "Invalid Password", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Using con As New SqlConnection(connectionString)
                con.Open()

                Dim checkPhoneQuery As String = "SELECT COUNT(*) FROM register WHERE Phone = @Phone"
                Using checkPhoneCmd As New SqlCommand(checkPhoneQuery, con)
                    checkPhoneCmd.Parameters.AddWithValue("@Phone", txtPhone.Text)
                    Dim phoneCount As Integer = Convert.ToInt32(checkPhoneCmd.ExecuteScalar())
                    If phoneCount > 0 Then
                        MessageBox.Show("⚠ This phone number is already registered!", "Duplicate Phone", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Exit Sub
                    End If
                End Using

                Dim checkEmailQuery As String = "SELECT COUNT(*) FROM register WHERE Email = @Email"
                Using checkEmailCmd As New SqlCommand(checkEmailQuery, con)
                    checkEmailCmd.Parameters.AddWithValue("@Email", txtEmail.Text)
                    Dim emailCount As Integer = Convert.ToInt32(checkEmailCmd.ExecuteScalar())
                    If emailCount > 0 Then
                        MessageBox.Show("⚠ This email is already registered!", "Duplicate Email", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Exit Sub
                    End If
                End Using

                Dim query As String = "INSERT INTO register (Username, Email, Phone, Address, Password) VALUES (@Username, @Email, @Phone, @Address, @Password)"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@Username", txtUsername.Text)
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text)
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text)
                    cmd.Parameters.AddWithValue("@Address", txtAddress.Text)
                    cmd.Parameters.AddWithValue("@Password", txtPassword.Text)

                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("✅ Registration Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            txtUsername.Clear()
            txtEmail.Clear()
            txtPhone.Clear()
            txtAddress.Clear()
            txtPassword.Clear()
            txtConfirmPassword.Clear()

        Catch ex As Exception
            MessageBox.Show("❌ Error: " & ex.Message)
        End Try
    End Sub

    
    Private Sub btnlogin_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnlogin.Click
        LoginForm.Show()
    End Sub

    
End Class
