Public Class FrmBoissons

    Private mth As New Methodes

    Private Sub Btfermer_Click(sender As Object, e As EventArgs) Handles Btfermer.Click
        Me.Close()
    End Sub

    Private Sub Btnouveau_Click(sender As Object, e As EventArgs) Handles Btnouveau.Click
        Me.TbIdBoisson.Text = ""
        Me.TbNom.Text = ""
        Me.CbType.Text = ""
        Me.TbPrix.Text = ""
        Me.TbDateMise.Text = ""
        Me.TbDateExp.Text = ""
        Me.TbIdBoisson.Focus()
    End Sub

    Private Sub Btenregistrer_Click(sender As Object, e As EventArgs) Handles Btenregistrer.Click
        Dim Bss As New ClsBoisson()
        Bss.IdBoisson = TbIdBoisson.Text
        Bss.Nom = TbNom.Text
        Bss.Type = CbType.Text
        Bss.Prix = TbPrix.Text
        Bss.DateMiseEnBouteille = TbDateMise.Text
        Bss.DateExpiration = TbDateExp.Text

        Dim result As Boolean = mth.AjouterBoisson(Bss)
        If result Then
            MessageBox.Show("Ajout réussi")
            GrilleBoissons.DataSource = Me.mth.RecupListeBoissons()
        Else
            MessageBox.Show("Ajout Echoué")
        End If
    End Sub

    Private Sub Btmodifier_Click(sender As Object, e As EventArgs) Handles Btmodifier.Click
        Dim Bss As New ClsBoisson()
        Bss.IdBoisson = TbIdBoisson.Text
        Bss.Nom = TbNom.Text
        Bss.Type = CbType.Text
        Bss.Prix = TbPrix.Text
        Bss.DateMiseEnBouteille = TbDateMise.Text
        Bss.DateExpiration = TbDateExp.Text

        Dim result As Boolean = Me.mth.ModifierBoisson(Bss)
        If result Then
            MessageBox.Show("Modification réussi")
            GrilleBoissons.DataSource = Me.mth.RecupListeBoissons()
        Else
            MessageBox.Show("Modification échoué")
        End If
    End Sub

    Private Sub Btsupprimer_Click(sender As Object, e As EventArgs) Handles Btsupprimer.Click
        Dim Bss As New ClsBoisson()
        Bss.IdBoisson = GrilleBoissons.CurrentRow.Cells("IdBoisson").Value.ToString

        Dim result As Boolean = Me.mth.SupprimerBoisson(Bss)
        If result Then
            MessageBox.Show("Suppression réussi")
            GrilleBoissons.DataSource = Me.mth.RecupListeBoissons()
        Else
            MessageBox.Show("Suppression Echoué")
        End If
    End Sub

    Private Sub FrmBoissons_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Dessingrilles()
        Me.GrilleBoissons.DataSource = Me.mth.RecupListeBoissons()
        Me.Selectionlignes()
    End Sub

    Private Sub Dessingrilles()
        Me.GrilleBoissons.Columns.Add("IdBoisson", "ID Boisson")
        Me.GrilleBoissons.Columns.Add("Nom", "Nom")
        Me.GrilleBoissons.Columns.Add("Type", "Type")
        Me.GrilleBoissons.Columns.Add("Prix", "Prix")
        Me.GrilleBoissons.Columns.Add("DateMiseEnBouteille", "Date Mise en Bouteille")
        Me.GrilleBoissons.Columns.Add("DateExpiration", "Date Expiration")
        Me.GrilleBoissons.Columns("IdBoisson").DataPropertyName = "id_boisson"
        Me.GrilleBoissons.Columns("Nom").DataPropertyName = "nom"
        Me.GrilleBoissons.Columns("Type").DataPropertyName = "type"
        Me.GrilleBoissons.Columns("Prix").DataPropertyName = "prix"
        Me.GrilleBoissons.Columns("DateMiseEnBouteille").DataPropertyName = "date_mise_en_bouteille"
        Me.GrilleBoissons.Columns("DateExpiration").DataPropertyName = "date_expiration"
    End Sub

    Private Sub Selectionlignes()
        If GrilleBoissons.RowCount = 0 Then Return
        Me.TbIdBoisson.Text = Me.GrilleBoissons.CurrentRow.Cells("IdBoisson").Value.ToString()
        Me.TbNom.Text = Me.GrilleBoissons.CurrentRow.Cells("Nom").Value.ToString()
        Me.CbType.Text = Me.GrilleBoissons.CurrentRow.Cells("Type").Value.ToString()
        Me.TbPrix.Text = Me.GrilleBoissons.CurrentRow.Cells("Prix").Value.ToString()
        Me.TbDateMise.Text = Me.GrilleBoissons.CurrentRow.Cells("DateMiseEnBouteille").Value.ToString()
        Me.TbDateExp.Text = Me.GrilleBoissons.CurrentRow.Cells("DateExpiration").Value.ToString()
    End Sub

    Private Sub GrilleBoissons_SelectionChanged(sender As Object, e As EventArgs) Handles GrilleBoissons.SelectionChanged
        Me.Selectionlignes()
    End Sub

    Private Sub Tbcherche_TextChanged(sender As Object, e As EventArgs) Handles Tbcherche.TextChanged
        If Me.Tbcherche.Text.Trim.Length = 0 Then
            Me.GrilleBoissons.ClearSelection()
        Else
            For Each dr As DataGridViewRow In Me.GrilleBoissons.Rows
                Dim _ref As String = dr.Cells("IdBoisson").Value.ToString.Trim()
                Dim _text As String = Me.Tbcherche.Text.Trim()
                Dim _textlen As Int32 = Me.Tbcherche.Text.Trim.Length
                If _ref.Length < _textlen Then
                    Me.GrilleBoissons.ClearSelection()
                Else
                    If _ref.Substring(0, _textlen).ToLower() = _text.ToLower() Then
                        dr.Selected = True
                        Me.GrilleBoissons.FirstDisplayedScrollingRowIndex = dr.Index
                        Selectionlignes()
                        Exit For
                    Else
                        dr.Selected = False
                    End If
                End If
            Next
        End If
    End Sub
End Class