Public Class Frmvendeur

    Private mth As New Methodes

    Private Sub Btfermer_Click(sender As Object, e As EventArgs) Handles Btfermer.Click
        Me.Close()
    End Sub

    Private Sub BtReinitialiser_Click(sender As Object, e As EventArgs) Handles BtReinitialiser.Click
        Me.TbQuantite.Text = ""
        Me.TbTotal.Text = "0"
        Me.TbQuantite.Focus()
    End Sub

    Private Sub BtVendre_Click(sender As Object, e As EventArgs) Handles BtVendre.Click
        If Me.TbQuantite.Text.Trim.Length = 0 Then
            MessageBox.Show("Veuillez saisir une quantite")
            Me.TbQuantite.Focus()
            Return
        End If
        If Me.TbIdBoisson.Text.Trim.Length = 0 Then
            MessageBox.Show("Veuillez selectionner une boisson")
            Return
        End If
        Dim msg As String = "Vente enregistree :" & vbCrLf
        msg = msg & "Boisson : " & Me.TbNom.Text & vbCrLf
        msg = msg & "Quantite : " & Me.TbQuantite.Text & vbCrLf
        msg = msg & "Total : " & Me.TbTotal.Text & " FCFA"
        MessageBox.Show(msg, "Vente reussie")
        Me.TbQuantite.Text = ""
        Me.TbTotal.Text = "0"
        Me.TbQuantite.Focus()
    End Sub

    Private Sub Frmvendeur_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
        Me.TbType.Text = Me.GrilleBoissons.CurrentRow.Cells("Type").Value.ToString()
        Me.TbPrix.Text = Me.GrilleBoissons.CurrentRow.Cells("Prix").Value.ToString()
    End Sub

    Private Sub GrilleBoissons_SelectionChanged(sender As Object, e As EventArgs) Handles GrilleBoissons.SelectionChanged
        Me.Selectionlignes()
        Me.CalculerTotal()
    End Sub

    Private Sub CalculerTotal()
        If Me.TbPrix.Text.Trim.Length > 0 And Me.TbQuantite.Text.Trim.Length > 0 Then
            Try
                Dim prix As Double = Convert.ToDouble(Me.TbPrix.Text)
                Dim qte As Integer = Convert.ToInt32(Me.TbQuantite.Text)
                Me.TbTotal.Text = (prix * qte).ToString()
            Catch ex As Exception
                Me.TbTotal.Text = "0"
            End Try
        Else
            Me.TbTotal.Text = "0"
        End If
    End Sub

    Private Sub TbQuantite_TextChanged(sender As Object, e As EventArgs) Handles TbQuantite.TextChanged
        Me.CalculerTotal()
    End Sub

    Private Sub Tbcherche_TextChanged(sender As Object, e As EventArgs) Handles Tbcherche.TextChanged
        If Me.Tbcherche.Text.Trim.Length = 0 Then
            Me.GrilleBoissons.ClearSelection()
        Else
            For Each dr As DataGridViewRow In Me.GrilleBoissons.Rows
                Dim _ref As String = dr.Cells("Nom").Value.ToString.Trim()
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