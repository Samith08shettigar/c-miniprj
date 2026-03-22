Public Class ADMINFORM

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        AddProductForm.Show()

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        AdminFeedbackForm.Show()
    End Sub

    Private Sub UserOrders_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UserOrders.Click
        UserOrdersForm.Show()
    End Sub
End Class