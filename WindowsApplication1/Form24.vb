Imports System.Data.SqlClient
Imports System.Windows.Forms

Public Class UserOrdersForm
    Inherits Form

    ' === Database Connection ===
    Dim connectionString As String = "Data Source=SAMITH\SQLEXPRESS;Initial Catalog=register;Integrated Security=True"

    ' === Controls ===
    Private lblTitle As Label
    Private dgvOrders As DataGridView
    Private btnRefresh As Button
    Private btnClose As Button

    ' === Constructor ===
    Public Sub New()
        InitializeComponent()
        ' Form Properties
        Me.Text = "My Orders"
        Me.Size = New Drawing.Size(1000, 600)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Drawing.Color.White

        ' Build Controls
        InitializeControls()

        ' Load Orders
        LoadOrders()
    End Sub

    ' === Initialize Controls ===
    Private Sub InitializeControls()
        ' Title Label
        lblTitle = New Label With {
            .Text = "Your Orders",
            .Font = New Drawing.Font("Segoe UI", 14, Drawing.FontStyle.Bold),
            .Location = New Drawing.Point(420, 20),
            .AutoSize = True
        }

        ' DataGridView
        dgvOrders = New DataGridView With {
            .Location = New Drawing.Point(30, 70),
            .Size = New Drawing.Size(920, 400),
            .ReadOnly = True,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            .BackgroundColor = Drawing.Color.White,
            .BorderStyle = BorderStyle.Fixed3D
        }

        ' Refresh Button
        btnRefresh = New Button With {
            .Text = "Refresh Orders",
            .Location = New Drawing.Point(350, 500),
            .Size = New Drawing.Size(120, 35),
            .BackColor = Drawing.Color.LightGreen
        }
        AddHandler btnRefresh.Click, AddressOf btnRefresh_Click

        ' Close Button
        btnClose = New Button With {
            .Text = "Close",
            .Location = New Drawing.Point(500, 500),
            .Size = New Drawing.Size(120, 35),
            .BackColor = Drawing.Color.LightCoral
        }
        AddHandler btnClose.Click, AddressOf btnClose_Click

        ' Add Controls to Form
        Me.Controls.AddRange({lblTitle, dgvOrders, btnRefresh, btnClose})
    End Sub

    ' === Load Orders ===
    Private Sub LoadOrders()
        Try
            Using con As New SqlConnection(connectionString)
                con.Open()
                Dim query As String = "SELECT OrderID, CustomerName, AddressLine1, AddressLine2, District, PinCode, Landmark, PaymentMethod, OrderedItems FROM Orders ORDER BY OrderID DESC"
                Dim adapter As New SqlDataAdapter(query, con)
                Dim table As New DataTable()
                adapter.Fill(table)

                dgvOrders.DataSource = table
            End Using
        Catch ex As Exception
            MessageBox.Show("❌ Database Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' === Refresh Button Click ===
    Private Sub btnRefresh_Click(ByVal sender As Object, ByVal e As EventArgs)
        LoadOrders()
    End Sub

    ' === Close Button Click ===
    Private Sub btnClose_Click(ByVal sender As Object, ByVal e As EventArgs)
        ADMINFORM.Show()
        Me.Close()

    End Sub
End Class
