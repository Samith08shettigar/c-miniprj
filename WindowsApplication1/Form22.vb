Imports System.Data.SqlClient

Public Class OrderManager
    Private connectionString As String = "Data Source=SAMITH\SQLEXPRESS;Initial Catalog=register;Integrated Security=True"

    ' === Generate New OrderID ===
    Public Function GenerateOrderID() As Integer
        Dim newOrderID As Integer = 1001
        Using con As New SqlConnection(connectionString)
            con.Open()
            Dim query As String = "SELECT MAX(OrderID) FROM Orders"
            Using cmd As New SqlCommand(query, con)
                Dim result = cmd.ExecuteScalar()
                If result IsNot DBNull.Value AndAlso result IsNot Nothing Then
                    newOrderID = Convert.ToInt32(result) + 1
                End If
            End Using
        End Using
        Return newOrderID
    End Function

    ' === Place Order ===
    Public Function PlaceOrder(ByVal customerName As String,
                           ByVal address1 As String,
                           ByVal address2 As String,
                           ByVal district As String,
                           ByVal pinCode As String,
                           ByVal landmark As String,
                           ByVal paymentMethod As String,
                           ByVal orderedItems As String) As Integer

        Dim newOrderId As Integer = 0

        Using con As New SqlConnection(connectionString)
            con.Open()

            Dim query As String =
                "INSERT INTO Orders (CustomerName, AddressLine1, AddressLine2, District, PinCode, Landmark, PaymentMethod, OrderedItems) " &
                "VALUES (@CustomerName, @AddressLine1, @AddressLine2, @District, @PinCode, @Landmark, @PaymentMethod, @OrderedItems); " &
                "SELECT SCOPE_IDENTITY();"

            Using cmd As New SqlCommand(query, con)
                cmd.Parameters.AddWithValue("@CustomerName", customerName)
                cmd.Parameters.AddWithValue("@AddressLine1", address1)

                If String.IsNullOrWhiteSpace(address2) Then
                    cmd.Parameters.AddWithValue("@AddressLine2", DBNull.Value)
                Else
                    cmd.Parameters.AddWithValue("@AddressLine2", address2)
                End If

                cmd.Parameters.AddWithValue("@District", district)
                cmd.Parameters.AddWithValue("@PinCode", pinCode)

                If String.IsNullOrWhiteSpace(landmark) Then
                    cmd.Parameters.AddWithValue("@Landmark", DBNull.Value)
                Else
                    cmd.Parameters.AddWithValue("@Landmark", landmark)
                End If

                cmd.Parameters.AddWithValue("@PaymentMethod", paymentMethod)
                cmd.Parameters.AddWithValue("@OrderedItems", orderedItems)

                ' Execute insert and get new OrderID
                newOrderId = Convert.ToInt32(cmd.ExecuteScalar())
            End Using
        End Using

        Return newOrderId
    End Function

End Class
