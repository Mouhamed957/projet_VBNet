Public Class Form1
    Private Sub BoissonsToolStripMenuItem_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub QuitterToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles QuitterToolStripMenuItem.Click
        Application.Exit()
    End Sub

    Private Sub BienvenueToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BienvenueToolStripMenuItem.Click
        Dim Frm As New FrmBienvenue()
        Frm.ShowDialog()
    End Sub

    Private Sub VérifiéConnexionToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VérifiéConnexionToolStripMenuItem.Click
        Dim mth As New Methodes()
        Dim bresult As Boolean = mth.Verificonnexion()
        MessageBox.Show(bresult.ToString)
    End Sub

    Private Sub BoissonsToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles BoissonsToolStripMenuItem1.Click
        Dim Frm As New FrmBoissons()
        Frm.ShowDialog()
    End Sub

    Private Sub VendeurToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles VendeurToolStripMenuItem1.Click
        Dim Frm As New Frmvendeur()
        Frm.ShowDialog()
    End Sub
End Class
