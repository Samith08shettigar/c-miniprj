Imports System.Windows.Forms
Imports System.Drawing
Imports System.Data.SqlClient

Public Class BuyForm
    Inherits Form

    Private cartItems As List(Of Product)
    Private WithEvents btnNext As Button
    Private rbCOD As RadioButton
    Private previousForm As Form
    Private currentUsername As String


    ' === Constructor ===
    Public Sub New(ByVal items As List(Of Product), ByVal callingForm As Form, ByVal username As String)
        InitializeComponent()

        Me.Text = "Choose Payment Method"
        Me.Size = New Size(400, 400)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.White

        cartItems = items
        previousForm = callingForm
        currentUsername = username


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
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        lblTitle.Dock = DockStyle.Top
        lblTitle.Height = 55
        titlePanel.Controls.Add(lblTitle)

        Me.Controls.Add(titlePanel)

        ' Label
        Dim lbl As New Label With {
            .Text = "Select Payment Method",
            .Font = New Font("Arial", 12, FontStyle.Bold),
            .Location = New Point(100, 150),
            .AutoSize = True
        }
        Me.Controls.Add(lbl)

        ' Cash on Delivery option
        rbCOD = New RadioButton With {
            .Text = "Cash on Delivery",
            .Location = New Point(120, 190),
            .AutoSize = True,
            .Checked = True
        }
        Me.Controls.Add(rbCOD)

        ' Next Button
        btnNext = New Button With {
            .Text = "Next",
            .Size = New Size(120, 40),
            .Location = New Point(130, 250),
            .BackColor = Color.LightBlue
        }
        Me.Controls.Add(btnNext)
    End Sub

    ' === Next Button Click ===
    Private Sub btnNext_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnNext.Click
        ' Show popup for Address entry
        Dim addressForm As New Form With {
            .Text = "Enter Address",
            .Size = New Size(500, 500),
            .StartPosition = FormStartPosition.CenterParent,
            .BackColor = Color.White
        }

        Dim yPos As Integer = 20

        ' === Address Fields ===
        Dim lblName As New Label With {.Text = " Name:", .Location = New Point(20, yPos), .AutoSize = True}
        Dim txtName As New TextBox With {.Location = New Point(150, yPos - 3), .Width = 250}
        addressForm.Controls.Add(lblName)
        addressForm.Controls.Add(txtName)
        yPos += 40

        Dim lblAddr1 As New Label With {.Text = "Address Line 1:", .Location = New Point(20, yPos), .AutoSize = True}
        Dim txtAddr1 As New TextBox With {.Location = New Point(150, yPos - 3), .Width = 250}
        addressForm.Controls.Add(lblAddr1)
        addressForm.Controls.Add(txtAddr1)
        yPos += 40

        Dim lblAddr2 As New Label With {.Text = "Address Line 2:", .Location = New Point(20, yPos), .AutoSize = True}
        Dim txtAddr2 As New TextBox With {.Location = New Point(150, yPos - 3), .Width = 250}
        addressForm.Controls.Add(lblAddr2)
        addressForm.Controls.Add(txtAddr2)
        yPos += 40

        ' === District ComboBox ===
        Dim lblDistrict As New Label With {.Text = "District:", .Location = New Point(20, yPos), .AutoSize = True}
        Dim cmbDistrict As New ComboBox()
        cmbDistrict.Location = New Point(150, yPos - 3)
        cmbDistrict.Width = 250
        cmbDistrict.DropDownStyle = ComboBoxStyle.DropDownList
        addressForm.Controls.Add(lblDistrict)
        addressForm.Controls.Add(cmbDistrict)
        yPos += 40

        ' --- Full Districts List (sample extended) ---
        Dim districts As String() = {
             "Ahmedabad", "Amreli", "Anand", "Aravalli", "Banaskantha", "Bharuch", "Bhavnagar", "Botad", "Chhota Udaipur", "Dahod",
             "Dang", "Devbhoomi Dwarka", "Gandhinagar", "Gir Somnath", "Jamnagar", "Junagadh", "Kheda", "Kutch", "Mahisagar", "Mehsana",
             "Morbi", "Narmada", "Navsari", "Panchmahal", "Patan", "Porbandar", "Rajkot", "Sabarkantha", "Surat", "Surendranagar", "Tapi", "Vadodara", "Valsad",
             "Bengaluru Urban", "Bengaluru Rural", "Mysuru", "Mandya", "Belagavi", "Dharwad", "Shivamogga", "Udupi", "Dakshina Kannada",
             "Ballari", "Bidar", "Kalaburagi", "Raichur", "Yadgir",
             "Chennai", "Coimbatore", "Madurai", "Salem", "Tiruchirappalli", "Tirunelveli", "Erode", "Vellore", "Thoothukudi",
             "Kancheepuram", "Thanjavur", "Krishnagiri", "Namakkal", "Ramanathapuram", "Virudhunagar", "Nagapattinam", "Cuddalore", "Villupuram",
             "Mumbai City", "Mumbai Suburban", "Pune", "Nagpur", "Nashik", "Thane", "Aurangabad", "Kolhapur", "Satara", "Sangli",
             "Amravati", "Solapur", "Raigad", "Ratnagiri", "Sindhudurg", "Wardha", "Yavatmal", "Buldhana", "Latur", "Osmanabad",
             "Beed", "Nanded", "Parbhani", "Hingoli", "Gadchiroli", "Chandrapur", "Washim", "Akola", "Jalgaon", "Dhule",
             "Delhi", "North Delhi", "South Delhi", "East Delhi", "West Delhi", "Central Delhi", "Shahdara", "Dwarka",
             "Lucknow", "Kanpur", "Varanasi", "Prayagraj", "Ghaziabad", "Noida", "Meerut", "Agra", "Gorakhpur", "Bareilly",
             "Jaipur", "Jodhpur", "Udaipur", "Ajmer", "Alwar", "Kota", "Bikaner", "Sikar", "Bhilwara", "Pali", "Barmer",
             "Kolkata", "Howrah", "North 24 Parganas", "South 24 Parganas", "Hooghly", "Nadia", "Murshidabad", "Darjeeling",
             "Siliguri", "Paschim Bardhaman", "Purba Bardhaman", "Birbhum", "Bankura", "Purulia", "Cooch Behar", "Jalpaiguri",
             "Maldah", "Alipurduar",
             "Hyderabad", "Ranga Reddy", "Medchal-Malkajgiri", "Warangal", "Nizamabad", "Karimnagar", "Khammam", "Mahbubnagar",
             "Adilabad", "Nagarkurnool", "Jogulamba Gadwal", "Kamareddy", "Sangareddy", "Siddipet", "Suryapet", "Vikarabad",
             "Ernakulam", "Thiruvananthapuram", "Kozhikode", "Thrissur", "Kottayam", "Idukki", "Pathanamthitta", "Kollam",
             "Kannur", "Alappuzha", "Palakkad", "Malappuram", "Wayanad", "Kasargod"}
        ' Add remaining districts here if you want the full set (I can provide a full 700+ list separately)

        cmbDistrict.Items.AddRange(districts)


        Dim lblPin As New Label With {.Text = "Pin Code:", .Location = New Point(20, yPos), .AutoSize = True}
        Dim txtPin As New TextBox With {.Location = New Point(150, yPos - 3), .Width = 250}
        addressForm.Controls.Add(lblPin)
        addressForm.Controls.Add(txtPin)
        yPos += 40

        Dim lblLandmark As New Label With {.Text = "Landmark:", .Location = New Point(20, yPos), .AutoSize = True}
        Dim txtLandmark As New TextBox With {.Location = New Point(150, yPos - 3), .Width = 250}
        addressForm.Controls.Add(lblLandmark)
        addressForm.Controls.Add(txtLandmark)
        yPos += 60

        ' === Confirm Button ===
        Dim btnConfirm As New Button With {
            .Text = "Confirm Order",
            .Size = New Size(150, 40),
            .Location = New Point(150, yPos),
            .BackColor = Color.LightGreen
        }

        ' === Confirm Button Handler ===
        AddHandler btnConfirm.Click,
            Sub()
                ' Validation
                If String.IsNullOrWhiteSpace(txtName.Text) OrElse
                   String.IsNullOrWhiteSpace(txtAddr1.Text) OrElse
                   cmbDistrict.SelectedItem Is Nothing OrElse
                   String.IsNullOrWhiteSpace(txtPin.Text) Then
                    MessageBox.Show("Please fill all required fields (Name, Address1, District, Pin Code).",
                                    "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                ' Build order items
                Dim orderedItems As String = ""
                For Each item In cartItems
                    orderedItems &= "- " & item.Name & " ( Price: " & item.Price & ")" & vbCrLf
                Next

                ' Save order
                Dim manager As New OrderManager()
                Dim newOrderId As Integer = manager.PlaceOrder( _
                    txtName.Text, _
                    txtAddr1.Text, _
                    txtAddr2.Text, _
                    cmbDistrict.SelectedItem.ToString(), _
                    txtPin.Text, _
                    txtLandmark.Text, _
                    "Cash on Delivery", _
                    orderedItems _
                )


                ' Show confirmation
                MessageBox.Show("Order Confirmed!" & vbCrLf & vbCrLf &
                                "Order ID: " & newOrderId & vbCrLf &
                                "Customer: " & txtName.Text & vbCrLf &
                                "Delivery address: " & txtAddr1.Text & " " & txtAddr2.Text & vbCrLf &
                                "District: " & cmbDistrict.SelectedItem.ToString() & vbCrLf &
                                "Pin Code: " & txtPin.Text & vbCrLf &
                                "Landmark: " & txtLandmark.Text & vbCrLf &
                                "Items: " & vbCrLf & orderedItems,
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                addressForm.Close()
                Me.Close()
                ' Pass username to FeedbackForm
                Dim fb As New FeedbackForm()
                fb.Show()


            End Sub
       
        addressForm.Controls.Add(btnConfirm)
        addressForm.ShowDialog()
    End Sub
End Class
