Imports System.Data.SqlClient
Imports System.IO

Public Class AddProductForm

    Dim connectionString As String = "Data Source=SAMITH\SQLEXPRESS;Initial Catalog=register;Integrated Security=True"

    Private Sub AddProductForm_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        cmbBrand.Items.Clear()
        cmbBrand.Items.AddRange(New String() {
            "Nike", "Adidas", "Puma", "Reebok",
            "New Balance", "OFF-WHITE", "Skechers", "Gucci"
        })
        cmbSize.Items.Clear()
        cmbSize.Items.AddRange(New String() {"7", "8", "9", "10", "11"})

        cmbBrand.SelectedIndex = -1
        cmbSize.SelectedIndex = -1
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
    End Sub
    Private Sub Button3_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button3.Click
        Dim ofd As New OpenFileDialog()
        ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"

        If ofd.ShowDialog() = DialogResult.OK Then
            Try
                PictureBox1.Image = Image.FromFile(ofd.FileName)
                txtImagePath.Text = ofd.FileName

            Catch ex As Exception
                MessageBox.Show("❌ Error loading image: " & ex.Message)
            End Try
        End If
    End Sub
    Private Sub Button1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button1.Click
        If txtProductName.Text.Trim() = "" OrElse
           cmbBrand.Text.Trim() = "" OrElse
           txtPrice.Text.Trim() = "" OrElse
           cmbSize.Text.Trim() = "" Then

            MessageBox.Show("⚠ Please fill all required fields!", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim price As Decimal
        Dim quantity As Integer

        If Not Decimal.TryParse(txtPrice.Text.Trim(), price) Then
            MessageBox.Show("⚠ Enter a valid Price!", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If Not Integer.TryParse(txtQuantity.Text.Trim(), quantity) Then
            MessageBox.Show("⚠ Enter a valid Quantity!", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Try
            Using con As New SqlConnection(connectionString)
                con.Open()

                Dim query As String =
                    "INSERT INTO Products (ProductName, Brand, Category, Colour, Size, Price, Quantity, ImagePath) " &
                    "VALUES (@ProductName, @Brand, @Category, @Colour, @Size, @Price, @Quantity, @ImagePath)"

                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@ProductName", txtProductName.Text.Trim())
                    cmd.Parameters.AddWithValue("@Brand", cmbBrand.Text.Trim())
                    cmd.Parameters.AddWithValue("@Category", txtCategory.Text.Trim())
                    cmd.Parameters.AddWithValue("@Colour", txtColour.Text.Trim())
                    cmd.Parameters.AddWithValue("@Size", cmbSize.Text.Trim())
                    cmd.Parameters.AddWithValue("@Price", price)
                    cmd.Parameters.AddWithValue("@Quantity", quantity)

                    Dim imgPath As String = If(String.IsNullOrWhiteSpace(txtImagePath.Text), "no_image", txtImagePath.Text.Trim())
                    cmd.Parameters.AddWithValue("@ImagePath", imgPath)

                    cmd.ExecuteNonQuery()
                    MessageBox.Show("✅ Product Added Successfully!", "Success",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information)
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("❌ Database Error: " & ex.Message)
        End Try
    End Sub
    Private Sub Button2_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button2.Click
        txtProductName.Clear()
        cmbBrand.SelectedIndex = -1
        txtCategory.Clear()
        txtColour.Clear()
        cmbSize.SelectedIndex = -1
        txtPrice.Clear()
        txtQuantity.Clear()
        PictureBox1.Image = Nothing
        txtImagePath.Clear()
    End Sub

End Class
