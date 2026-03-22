Imports System.Net.Mail
Imports System.Data.SqlClient
Imports System.Security.Cryptography
Imports System.Text

Public Class ResetPasswordForm

    Dim connectionString As String = "Data Source=SAMITH\SQLEXPRESS;Initial Catalog=register;Integrated Security=True"
    Dim generatedOtp As String = ""
    Public Shared userEmail As String = ""


    Private Sub btnSendOtp_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnSendOtp.Click
        If txtEmail.Text.Trim() = "" Then
            MessageBox.Show("⚠ Please enter your email!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If


        Using con As New SqlConnection(connectionString)
            con.Open()
            Dim query As String = "SELECT COUNT(*) FROM register WHERE Email = @Email"
            Using cmd As New SqlCommand(query, con)
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim())
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                If count = 0 Then
                    MessageBox.Show("⚠ This email is not registered!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If
            End Using
        End Using


        Dim rand As New Random()
        generatedOtp = rand.Next(100000, 999999).ToString()
        userEmail = txtEmail.Text.Trim()

        Try
            Dim smtp As New SmtpClient("smtp.gmail.com")
            smtp.Port = 587
            smtp.Credentials = New Net.NetworkCredential("samithshettigar82@gmail.com", "fcov fatv yesk nuxa")
            smtp.EnableSsl = True

            Dim mail As New MailMessage()
            mail.From = New MailAddress("samithshettigar82@gmail.com")
            mail.To.Add(userEmail)
            mail.Subject = "Password Reset OTP"
            mail.Body = "Your OTP for password reset is: " & generatedOtp

            smtp.Send(mail)

            MessageBox.Show("✅ OTP sent to your email!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("❌ Error sending OTP: " & ex.Message)
        End Try
    End Sub


    Private Sub btnVerifyOtp_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnVerifyOtp.Click
        If txtOtp.Text.Trim() = "" Then
            MessageBox.Show("⚠ Please enter the OTP!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If txtOtp.Text.Trim() = generatedOtp Then
            MessageBox.Show("✅ OTP Verified! Redirecting to New Password form...", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)


            Dim main As New NewPasswordForm("samithshettigar82@gmail.com")
            main.Show()
            Me.Hide()
        Else
            MessageBox.Show("❌ Invalid OTP!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub ResetPasswordForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class
