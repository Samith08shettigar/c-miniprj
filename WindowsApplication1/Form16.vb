Imports System.Linq

Public Class CartManager
    Public Shared CartItems As New List(Of Product)()

    Public Shared Sub AddToCart(ByVal item As Product)
        ' If same product (name + brand + size) already exists, just increase quantity
        Dim existing = CartItems.FirstOrDefault(Function(p) p.Name = item.Name AndAlso p.Size = item.Size AndAlso p.Brand = item.Brand)
        If existing IsNot Nothing Then
            existing.SelectedQuantity += item.SelectedQuantity
        Else
            CartItems.Add(item)
        End If
    End Sub

    Public Shared Sub RemoveFromCart(ByVal item As Product)
        CartItems.Remove(item)
    End Sub
End Class
