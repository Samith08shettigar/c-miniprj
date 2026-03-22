Public Class Dashboard
    Private currentUsername As String

    Public Sub New(ByVal username As String)
        InitializeComponent()
        currentUsername = username
    End Sub


    Private Sub NIKE_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NIKE.Click
        Dim nf As New NikeForm(currentUsername)  ' pass username if needed
        nf.Show()

    End Sub

    Private Sub ADDIDAS_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ADDIDAS.Click
        Dim a As New Adidas(currentUsername)
        a.Show()
    End Sub

    
    Private Sub PUMA_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PUMA.Click
        Dim p As New PumaForm(currentUsername)
        p.Show()
    End Sub

    Private Sub NEWBALANCE_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NEWBALANCE.Click
        Dim n As New NewBalanceForm(currentUsername)
        n.Show()
    End Sub

    Private Sub SKECHERS_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SKECHERS.Click
        Dim s As New SkechersForm(currentUsername)
        s.Show()
    End Sub

    Private Sub OFFWHITE_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OFFWHITE.Click
        Dim o As New OffWhiteForm(currentUsername)
        o.Show()
    End Sub

    Private Sub GUCCI_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GUCCI.Click
        Dim g As New GucciForm(currentUsername)
        g.Show()
    End Sub

    Private Sub REEBOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles REEBOK.Click
        Dim r As New ReebokForm(currentUsername)
        r.Show()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim f2 As New LoginForm
        f2.Show()
        Me.Hide()
    End Sub
End Class