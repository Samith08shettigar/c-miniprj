Imports System.Data.SqlClient
Imports System.IO
Imports System.Windows.Forms

Public Class NikeForm
    Inherits Form

    Private connectionString As String = "Data Source=SAMITH\SQLEXPRESS;Initial Catalog=register;Integrated Security=True"
    Private currentUser As String

    Public Sub New(Optional ByVal username As String = "")
        InitializeComponent()
        Me.currentUser = username
        Me.Text = "Nike Products"
        Me.Size = New Drawing.Size(1200, 700)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Drawing.Color.White

        LoadNikeProducts()
    End Sub

    Private Sub LoadNikeProducts()
        Dim products As New List(Of Product)()

        ' === Load Products from DB ===
        Using conn As New SqlConnection(connectionString)
            conn.Open()
            Dim cmd As New SqlCommand("SELECT ProductName, Price, Size, Quantity, Colour, ImagePath FROM Products WHERE Brand='Nike'", conn)
            Dim reader = cmd.ExecuteReader()
            While reader.Read()
                Dim name = reader("ProductName").ToString()
                Dim price = Convert.ToDecimal(reader("Price"))
                Dim size = reader("Size").ToString()
                Dim qty = Convert.ToInt32(reader("Quantity"))
                Dim color = reader("Colour").ToString()

                ' === Load Image from path ===
                Dim img As Image = Nothing
                If Not reader("ImagePath") Is DBNull.Value Then
                    Dim path As String = reader("ImagePath").ToString()
                    If IO.File.Exists(path) Then
                        img = Image.FromFile(path)
                    End If
                End If

                products.Add(New Product(name, "Nike", price, size, qty, color, img))
            End While
        End Using

        ' === Main container ===
        Dim mainPanel As New Panel()
        mainPanel.Dock = DockStyle.Fill
        mainPanel.Padding = New Padding(38, 20, 38, 20)
        mainPanel.BackColor = Drawing.Color.White

        ' === Title Panel ===
        Dim titlePanel As New Panel()
        titlePanel.Dock = DockStyle.Top
        titlePanel.Height = 115
        titlePanel.BackColor = Drawing.Color.White

        Dim lblSubTitle As New Label()
        lblSubTitle.Text = "MEN’S SNEAKERS"
        lblSubTitle.Font = New Drawing.Font("ROG Fonts", 19, Drawing.FontStyle.Regular)
        lblSubTitle.ForeColor = Drawing.Color.Black
        lblSubTitle.TextAlign = Drawing.ContentAlignment.MiddleCenter
        lblSubTitle.Dock = DockStyle.Top
        lblSubTitle.Height = 65
        titlePanel.Controls.Add(lblSubTitle)

        Dim lblTitle As New Label()
        lblTitle.Text = "FOOT FRENZY"
        lblTitle.Font = New Drawing.Font("ROG Fonts", 40, Drawing.FontStyle.Bold)
        lblTitle.ForeColor = Drawing.Color.Black
        lblTitle.TextAlign = Drawing.ContentAlignment.MiddleCenter
        lblTitle.Dock = DockStyle.Top
        lblTitle.Height = 55
        titlePanel.Controls.Add(lblTitle)

        ' === Dashboard Button (Top Left) ===
        Dim btnDashboard As New Button()
        btnDashboard.Text = "🏠 Dashboard"
        btnDashboard.Font = New Drawing.Font("Segoe UI", 10, Drawing.FontStyle.Bold)
        btnDashboard.BackColor = Drawing.Color.Black
        btnDashboard.ForeColor = Drawing.Color.White
        btnDashboard.FlatStyle = FlatStyle.Flat
        btnDashboard.Size = New Drawing.Size(140, 40)
        btnDashboard.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        btnDashboard.Location = New Drawing.Point(20, 20)

        AddHandler btnDashboard.Click,
            Sub()
                Dim dashboard As New Dashboard(Me.currentUser) ' Replace with your actual dashboard form class name
                dashboard.Show()
                Me.Close() ' Optional: closes NikeForm after opening dashboard
            End Sub

        titlePanel.Controls.Add(btnDashboard)
        btnDashboard.BringToFront()

        ' === Cart Button (Top Right) ===
        Dim btnCart As New Button()
        btnCart.Text = "🛒 View Cart"
        btnCart.Font = New Drawing.Font("Segoe UI", 10, Drawing.FontStyle.Bold)
        btnCart.BackColor = Drawing.Color.Black
        btnCart.ForeColor = Drawing.Color.White
        btnCart.FlatStyle = FlatStyle.Flat
        btnCart.Size = New Drawing.Size(140, 40)
        btnCart.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnCart.Location = New Drawing.Point(titlePanel.Width - btnCart.Width - 20, 20)

        AddHandler btnCart.Click,
            Sub()
                Dim cartForm As New CartForm(CartManager.CartItems, Me.currentUser)
                cartForm.ShowDialog()
            End Sub

        titlePanel.Controls.Add(btnCart)
        btnCart.BringToFront()

        ' === Flow Layout for Products ===
        Dim flow As New FlowLayoutPanel()
        flow.Dock = DockStyle.Fill
        flow.AutoScroll = True
        flow.WrapContents = True
        flow.BackColor = Drawing.Color.White

        ' === Add Product Panels ===
        For Each p In products
            Dim panel As New Panel()
            panel.Size = New Drawing.Size(220, 300)
            panel.BorderStyle = BorderStyle.FixedSingle
            panel.Margin = New Padding(10)
            panel.BackColor = Color.LightGray

            ' === Product Price ===
            Dim lblPrice As New Label()
            lblPrice.Text = "Price: ₹" & p.Price.ToString("N2")
            lblPrice.Font = New Drawing.Font("Segoe UI", 10, Drawing.FontStyle.Bold)
            lblPrice.TextAlign = Drawing.ContentAlignment.MiddleCenter
            lblPrice.Dock = DockStyle.Top
            lblPrice.Height = 25
            panel.Controls.Add(lblPrice)

            ' === Product Quantity ===
            Dim lblQty As New Label()
            lblQty.Text = "Available Qty: " & p.Quantity
            lblQty.Font = New Drawing.Font("Segoe UI", 9, Drawing.FontStyle.Regular)
            lblQty.TextAlign = Drawing.ContentAlignment.MiddleCenter
            lblQty.Dock = DockStyle.Top
            lblQty.Height = 20
            panel.Controls.Add(lblQty)

            ' === Product Size ===
            Dim lblSize As New Label()
            lblSize.Text = "Size: " & p.Size
            lblSize.Font = New Drawing.Font("Segoe UI", 9, Drawing.FontStyle.Regular)
            lblSize.TextAlign = Drawing.ContentAlignment.MiddleCenter
            lblSize.Dock = DockStyle.Top
            lblSize.Height = 20
            panel.Controls.Add(lblSize)

            ' === Product Color ===
            Dim lblColor As New Label()
            lblColor.Text = "Color: " & p.Color
            lblColor.Font = New Drawing.Font("Segoe UI", 9, Drawing.FontStyle.Regular)
            lblColor.TextAlign = Drawing.ContentAlignment.MiddleCenter
            lblColor.Dock = DockStyle.Top
            lblColor.Height = 20
            panel.Controls.Add(lblColor)

            ' === Product Name ===
            Dim lblName As New Label()
            lblName.Text = p.Name
            lblName.Font = New Drawing.Font("Segoe UI", 10, Drawing.FontStyle.Bold)
            lblName.TextAlign = Drawing.ContentAlignment.MiddleCenter
            lblName.Dock = DockStyle.Top
            lblName.Height = 25
            panel.Controls.Add(lblName)

            ' === Product Image ===
            Dim pic As New PictureBox()
            pic.Image = p.Image
            pic.SizeMode = PictureBoxSizeMode.Zoom
            pic.Dock = DockStyle.Top
            pic.Height = 140
            panel.Controls.Add(pic)

            ' === Add to Cart Button ===
            Dim btnAdd As New Button()
            btnAdd.Text = "Add to Cart"
            btnAdd.Dock = DockStyle.Bottom
            Dim currentProduct = p
            AddHandler btnAdd.Click,
                Sub(sender, e)
                    CartManager.AddToCart(currentProduct)
                    MessageBox.Show(currentProduct.Name & " added to cart!")
                End Sub
            panel.Controls.Add(btnAdd)

            flow.Controls.Add(panel)
        Next

        mainPanel.Controls.Add(flow)
        mainPanel.Controls.Add(titlePanel)

        Me.Controls.Clear()
        Me.Controls.Add(mainPanel)
    End Sub

    Private Sub InitializeComponent()
        Me.SuspendLayout()
        '
        'NikeForm
        '
        Me.ClientSize = New System.Drawing.Size(1302, 644)
        Me.Name = "NikeForm"
        Me.ResumeLayout(False)

    End Sub
End Class


Public Class Product
    Public Property Name As String
    Public Property Brand As String
    Public Property Price As Decimal
    Public Property Size As String
    Public Property Quantity As Integer
    Public Property Color As String
    Public Property Image As Image
    Public Property SelectedQuantity As Integer
    Public Property ImagePath As String

    Public Sub New(ByVal n As String, ByVal b As String, ByVal p As Decimal, ByVal s As String, ByVal q As Integer, ByVal c As String, ByVal i As Image)
        Name = n
        Brand = b
        Price = p
        Size = s
        Quantity = q
        Color = c
        Image = i
    End Sub
End Class


