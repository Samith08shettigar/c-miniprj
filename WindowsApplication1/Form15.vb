Imports System.Data.SqlClient
Imports System.Windows.Forms

Public Class FeedbackForm
    Inherits Form

    ' === Database Connection ===
    Dim connectionString As String = "Data Source=SAMITH\SQLEXPRESS;Initial Catalog=register;Integrated Security=True"

    ' === Controls ===
    Private lblUsername As Label
    Private txtUsername As TextBox
    Private lblFeedback As Label
    Private txtFeedback As TextBox
    Private grpRating As GroupBox
    Private rbExcellent As RadioButton
    Private rbVeryGood As RadioButton
    Private rbGood As RadioButton
    Private rbAverage As RadioButton
    Private rbPoor As RadioButton
    Private btnSubmit1 As Button

    ' === Constructor ===
    Public Sub New()
        InitializeComponent()
        ' Initialize Form Properties
        Me.Text = "Feedback Form"
        Me.Size = New Drawing.Size(500, 400)
        Me.StartPosition = FormStartPosition.CenterScreen

        ' === Build UI Controls ===
        InitializeControls()
    End Sub

    ' === Initialize Controls ===
    Private Sub InitializeControls()
        ' Username Label
        lblUsername = New Label With {
            .Text = "Username:",
            .Location = New Drawing.Point(30, 30),
            .AutoSize = True
        }

        ' Username TextBox (user enters manually)
        txtUsername = New TextBox With {
            .Location = New Drawing.Point(120, 28),
            .Size = New Drawing.Size(200, 23)
        }

        ' Feedback Label
        lblFeedback = New Label With {
            .Text = "Feedback:",
            .Location = New Drawing.Point(30, 70),
            .AutoSize = True
        }

        ' Feedback TextBox
        txtFeedback = New TextBox With {
            .Location = New Drawing.Point(120, 70),
            .Size = New Drawing.Size(300, 100),
            .Multiline = True,
            .ScrollBars = ScrollBars.Vertical
        }

        ' GroupBox for Rating
        grpRating = New GroupBox With {
            .Text = "Feedback Rating",
            .Location = New Drawing.Point(30, 190),
            .Size = New Drawing.Size(390, 100)
        }

        ' RadioButtons
        rbExcellent = New RadioButton With {.Text = "Excellent", .Location = New Drawing.Point(20, 25), .AutoSize = True}
        rbVeryGood = New RadioButton With {.Text = "Very Good", .Location = New Drawing.Point(120, 25), .AutoSize = True}
        rbGood = New RadioButton With {.Text = "Good", .Location = New Drawing.Point(220, 25), .AutoSize = True}
        rbAverage = New RadioButton With {.Text = "Average", .Location = New Drawing.Point(20, 55), .AutoSize = True}
        rbPoor = New RadioButton With {.Text = "Poor", .Location = New Drawing.Point(120, 55), .AutoSize = True}

        ' Add RadioButtons to GroupBox
        grpRating.Controls.AddRange({rbExcellent, rbVeryGood, rbGood, rbAverage, rbPoor})

        ' Submit Button
        btnSubmit1 = New Button With {
            .Text = "Submit Feedback",
            .Location = New Drawing.Point(170, 310),
            .Size = New Drawing.Size(120, 35)
        }
        AddHandler btnSubmit1.Click, AddressOf btnSubmit1_Click

        ' Add all controls to Form
        Me.Controls.AddRange({lblUsername, txtUsername, lblFeedback, txtFeedback, grpRating, btnSubmit1})
    End Sub

    ' === Submit Feedback ===
    Private Sub btnSubmit1_Click(ByVal sender As Object, ByVal e As EventArgs)

        ' Get selected rating
        Dim rating As String = ""
        If rbExcellent.Checked Then
            rating = "Excellent"
        ElseIf rbVeryGood.Checked Then
            rating = "Very Good"
        ElseIf rbGood.Checked Then
            rating = "Good"
        ElseIf rbAverage.Checked Then
            rating = "Average"
        ElseIf rbPoor.Checked Then
            rating = "Poor"
        End If

        ' Validate
        If txtUsername.Text = "" Or txtFeedback.Text = "" Or rating = "" Then
            MessageBox.Show("⚠ Please enter username, feedback, and select rating", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Insert into DB
        Try
            Using con As New SqlConnection(connectionString)
                con.Open()
                Dim query As String = "INSERT INTO Feedback (Username, Feedback, FeedbackRating, SubmittedOn) " &
                      "VALUES (@Username, @Feedback, @FeedbackRating, GETDATE())"

                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@Username", txtUsername.Text)
                    cmd.Parameters.AddWithValue("@Feedback", txtFeedback.Text)
                    cmd.Parameters.AddWithValue("@FeedbackRating", rating)

                    cmd.ExecuteNonQuery()
                    MessageBox.Show("✅ Feedback submitted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    Dim dashh As New Dashboard(txtUsername.Text) ' if Dashboard requires username
                    dashh.Show()
                    Me.Close()

                    ' Reset fields
                    txtUsername.Clear()
                    txtFeedback.Clear()
                    rbExcellent.Checked = False
                    rbVeryGood.Checked = False
                    rbGood.Checked = False
                    rbAverage.Checked = False
                    rbPoor.Checked = False
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("❌ Database Error: " & ex.Message)
        End Try
    End Sub
End Class
