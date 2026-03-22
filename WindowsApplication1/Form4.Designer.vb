<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ResetPasswordForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.txtOtp = New System.Windows.Forms.TextBox()
        Me.btnSendOtp = New System.Windows.Forms.Button()
        Me.btnVerifyOtp = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Britannic Bold", 28.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(873, 365)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(358, 53)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Reset Password"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Elephant", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(714, 499)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(162, 37)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Email id :"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Elephant", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(773, 584)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(103, 37)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "OTP :"
        '
        'txtEmail
        '
        Me.txtEmail.Location = New System.Drawing.Point(882, 499)
        Me.txtEmail.Multiline = True
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(339, 33)
        Me.txtEmail.TabIndex = 3
        '
        'txtOtp
        '
        Me.txtOtp.Location = New System.Drawing.Point(882, 584)
        Me.txtOtp.Multiline = True
        Me.txtOtp.Name = "txtOtp"
        Me.txtOtp.Size = New System.Drawing.Size(339, 33)
        Me.txtOtp.TabIndex = 4
        '
        'btnSendOtp
        '
        Me.btnSendOtp.BackColor = System.Drawing.Color.Silver
        Me.btnSendOtp.Font = New System.Drawing.Font("Mongolian Baiti", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSendOtp.Location = New System.Drawing.Point(1241, 499)
        Me.btnSendOtp.Name = "btnSendOtp"
        Me.btnSendOtp.Size = New System.Drawing.Size(80, 36)
        Me.btnSendOtp.TabIndex = 5
        Me.btnSendOtp.Text = "Send"
        Me.btnSendOtp.UseVisualStyleBackColor = False
        '
        'btnVerifyOtp
        '
        Me.btnVerifyOtp.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnVerifyOtp.Font = New System.Drawing.Font("Mongolian Baiti", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnVerifyOtp.Location = New System.Drawing.Point(957, 694)
        Me.btnVerifyOtp.Name = "btnVerifyOtp"
        Me.btnVerifyOtp.Size = New System.Drawing.Size(114, 41)
        Me.btnVerifyOtp.TabIndex = 6
        Me.btnVerifyOtp.Text = "Verify"
        Me.btnVerifyOtp.UseVisualStyleBackColor = False
        '
        'ResetPasswordForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.WindowsApplication1.My.Resources.Resources.fpp
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1924, 1175)
        Me.Controls.Add(Me.btnVerifyOtp)
        Me.Controls.Add(Me.btnSendOtp)
        Me.Controls.Add(Me.txtOtp)
        Me.Controls.Add(Me.txtEmail)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.DoubleBuffered = True
        Me.Name = "ResetPasswordForm"
        Me.Text = "+++"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtEmail As System.Windows.Forms.TextBox
    Friend WithEvents txtOtp As System.Windows.Forms.TextBox
    Friend WithEvents btnSendOtp As Button
    Friend WithEvents btnVerifyOtp As Button
End Class
