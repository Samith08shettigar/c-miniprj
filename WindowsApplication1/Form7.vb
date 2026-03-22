Imports System.Windows.Forms
Imports System.Drawing
Imports System.Data.SqlClient
Imports System.Linq

Public Class CartForm
    Inherits Form

    Private cartItems As List(Of Product)
    Private WithEvents btnBuy As Button
    Private WithEvents btnContinueShopping As Button
    Private connectionString As String = "Data Source=SAMITH\SQLEXPRESS;Initial Catalog=register;Integrated Security=True"
    Private currentUser As String


    Public Sub New(ByVal items As List(Of Product), ByVal username As String)
        InitializeComponent()
        Me.currentUser = username
        Me.cartItems = items

        Me.Text = "My Cart"
        Me.Size = New Size(900, 600)
        Me.StartPosition = FormStartPosition.CenterScreen

        LoadCartItems()
    End Sub

    ' === Load Cart Items ===
    Private Sub LoadCartItems()
        Me.Controls.Clear()

        Dim yPos As Integer = 20

        For Each currentItem As Product In cartItems
            Dim itemCopy As Product = currentItem

            Dim panel As New Panel With {
                .Size = New Size(750, 160),
                .Location = New Point(20, yPos),
                .BackColor = Color.AliceBlue,
                .Tag = itemCopy
            }

            Dim pic As New PictureBox With {
                .Image = itemCopy.Image,
                .SizeMode = PictureBoxSizeMode.StretchImage,
                .Size = New Size(100, 100),
                .Location = New Point(10, 20)
            }
            panel.Controls.Add(pic)

            Dim lblName As New Label With {
                .Text = itemCopy.Name & " (" & itemCopy.Brand & ")",
                .Font = New Font("Arial", 12, FontStyle.Bold),
                .Location = New Point(130, 20),
                .AutoSize = True
            }
            panel.Controls.Add(lblName)

            Dim lblSize As New Label With {
                .Text = "Size: " & itemCopy.Size,
                .Location = New Point(130, 50),
                .AutoSize = True
            }
            panel.Controls.Add(lblSize)

            Dim lblPrice As New Label With {
                .Text = "Price: ₹" & itemCopy.Price,
                .Location = New Point(130, 75),
                .AutoSize = True
            }
            panel.Controls.Add(lblPrice)

            Dim numQty As New NumericUpDown With {
                .Location = New Point(130, 100),
                .Width = 60
            }

            If itemCopy.Quantity > 0 Then
                numQty.Minimum = 1
                numQty.Maximum = itemCopy.Quantity
                numQty.Value = If(itemCopy.SelectedQuantity > 0 AndAlso itemCopy.SelectedQuantity <= itemCopy.Quantity,
                                    itemCopy.SelectedQuantity, 1)
            Else
                numQty.Minimum = 0
                numQty.Maximum = 0
                numQty.Value = 0
                numQty.Enabled = False

                Dim lblOut As New Label With {
                    .Text = "Out of Stock",
                    .ForeColor = Color.Red,
                    .Location = New Point(200, 103),
                    .AutoSize = True
                }
                panel.Controls.Add(lblOut)
            End If

            Dim lblTotal As New Label With {
                .Text = "Total: ₹" & (itemCopy.Price * Math.Max(1, itemCopy.SelectedQuantity)),
                .Location = New Point(400, 100),
                .AutoSize = True,
                .Font = New Font("Arial", 10, FontStyle.Bold)
            }
            panel.Controls.Add(lblTotal)

            AddHandler numQty.ValueChanged,
                Sub()
                    itemCopy.SelectedQuantity = CInt(numQty.Value)
                    lblTotal.Text = "Total: ₹" & (itemCopy.Price * itemCopy.SelectedQuantity)
                End Sub
            panel.Controls.Add(numQty)

            Dim btnRemove As New Button With {
                .Text = "Remove",
                .Size = New Size(80, 30),
                .Location = New Point(650, 60),
                .BackColor = Color.LightCoral
            }
            AddHandler btnRemove.Click,
                Sub()
                    CartManager.RemoveFromCart(itemCopy)
                    Me.Controls.Remove(panel)
                    panel.Dispose()
                End Sub
            panel.Controls.Add(btnRemove)

            Me.Controls.Add(panel)
            yPos += 180
        Next

        btnBuy = New Button With {
            .Text = "Buy",
            .Font = New Font("Arial", 12, FontStyle.Bold),
            .Size = New Size(120, 40),
            .Location = New Point(200, yPos + 10),
            .BackColor = Color.LightGreen
        }
        Me.Controls.Add(btnBuy)

        btnContinueShopping = New Button With {
            .Text = "Continue Shopping",
            .Font = New Font("Arial", 12, FontStyle.Bold),
            .Size = New Size(180, 40),
            .Location = New Point(400, yPos + 10),
            .BackColor = Color.LightBlue
        }
        Me.Controls.Add(btnContinueShopping)
    End Sub

    Private Sub btnBuy_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBuy.Click
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is Panel Then
                Dim item As Product = DirectCast(ctrl.Tag, Product)
                For Each subCtrl As Control In ctrl.Controls
                    If TypeOf subCtrl Is NumericUpDown Then
                        Dim num As NumericUpDown = DirectCast(subCtrl, NumericUpDown)
                        item.SelectedQuantity = CInt(num.Value)
                    End If
                Next
            End If
        Next

        Dim grandTotal As Decimal = cartItems.Sum(Function(p) p.Price * p.SelectedQuantity)

        Try
            Using con As New SqlConnection(connectionString)
                con.Open()
                For Each item As Product In cartItems
                    If item.SelectedQuantity > 0 Then
                        Dim newQuantity As Integer = item.Quantity - item.SelectedQuantity
                        Dim updateQuery As String = "UPDATE Products SET Quantity = @newQty WHERE ProductName = @pName AND Size = @pSize"

                        Using cmd As New SqlCommand(updateQuery, con)
                            cmd.Parameters.AddWithValue("@newQty", newQuantity)
                            cmd.Parameters.AddWithValue("@pName", item.Name)
                            cmd.Parameters.AddWithValue("@pSize", item.Size)
                            cmd.ExecuteNonQuery()
                        End Using
                    End If
                Next
            End Using

            MessageBox.Show("Your total bill is ₹ " & grandTotal & vbCrLf & "MAKE PAYMENT",
                            "Checkout Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As SqlException
            MessageBox.Show("A database error occurred: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally

            Dim buyForm As New BuyForm(cartItems, Me, LoginForm.CurrentUsername)   ' ✅ Correct

            buyForm.Show()
            Me.Hide()


            Me.Hide()
        End Try
    End Sub

    Private Sub btnContinueShopping_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnContinueShopping.Click
        Dim dashboard As New Dashboard(Me.currentUser) ' Replace with your actual dashboard form class name
        dashboard.Show()
        Me.Close()
    End Sub
End Class
