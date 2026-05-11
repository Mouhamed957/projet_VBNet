<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frmvendeur
    Inherits System.Windows.Forms.Form

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requise par le Concepteur Windows Form
    Private components As System.ComponentModel.IContainer

    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.  
    'Ne la modifiez pas à l'aide de l'éditeur de code.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        GrilleBoissons = New DataGridView()
        GroupBox1 = New GroupBox()
        TbIdBoisson = New TextBox()
        TbNom = New TextBox()
        TbType = New TextBox()
        TbPrix = New TextBox()
        TbQuantite = New TextBox()
        TbTotal = New TextBox()
        Label6 = New Label()
        Label1 = New Label()
        Label5 = New Label()
        Label2 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        BtVendre = New Button()
        BtReinitialiser = New Button()
        Btfermer = New Button()
        Label7 = New Label()
        Tbcherche = New TextBox()
        CType(GrilleBoissons, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' GrilleBoissons
        ' 
        GrilleBoissons.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        GrilleBoissons.Location = New Point(12, 12)
        GrilleBoissons.Name = "GrilleBoissons"
        GrilleBoissons.Size = New Size(776, 188)
        GrilleBoissons.TabIndex = 0
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(TbIdBoisson)
        GroupBox1.Controls.Add(TbNom)
        GroupBox1.Controls.Add(TbType)
        GroupBox1.Controls.Add(TbPrix)
        GroupBox1.Controls.Add(TbQuantite)
        GroupBox1.Controls.Add(TbTotal)
        GroupBox1.Controls.Add(Label6)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Controls.Add(Label5)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Location = New Point(12, 218)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(341, 296)
        GroupBox1.TabIndex = 1
        GroupBox1.TabStop = False
        GroupBox1.Text = "Fiche de vente"
        ' 
        ' TbIdBoisson
        ' 
        TbIdBoisson.Location = New Point(162, 22)
        TbIdBoisson.Multiline = True
        TbIdBoisson.Name = "TbIdBoisson"
        TbIdBoisson.ReadOnly = True
        TbIdBoisson.Size = New Size(114, 31)
        TbIdBoisson.TabIndex = 2
        ' 
        ' TbNom
        ' 
        TbNom.Location = New Point(162, 72)
        TbNom.Multiline = True
        TbNom.Name = "TbNom"
        TbNom.ReadOnly = True
        TbNom.Size = New Size(114, 31)
        TbNom.TabIndex = 3
        ' 
        ' TbType
        ' 
        TbType.Location = New Point(162, 117)
        TbType.Multiline = True
        TbType.Name = "TbType"
        TbType.ReadOnly = True
        TbType.Size = New Size(114, 31)
        TbType.TabIndex = 4
        ' 
        ' TbPrix
        ' 
        TbPrix.Location = New Point(162, 161)
        TbPrix.Multiline = True
        TbPrix.Name = "TbPrix"
        TbPrix.ReadOnly = True
        TbPrix.Size = New Size(114, 31)
        TbPrix.TabIndex = 5
        ' 
        ' TbQuantite
        ' 
        TbQuantite.Location = New Point(162, 205)
        TbQuantite.Multiline = True
        TbQuantite.Name = "TbQuantite"
        TbQuantite.Size = New Size(114, 31)
        TbQuantite.TabIndex = 6
        ' 
        ' TbTotal
        ' 
        TbTotal.Location = New Point(162, 249)
        TbTotal.Multiline = True
        TbTotal.Name = "TbTotal"
        TbTotal.Size = New Size(114, 31)
        TbTotal.TabIndex = 7
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(10, 258)
        Label6.Name = "Label6"
        Label6.Size = New Size(76, 15)
        Label6.TabIndex = 7
        Label6.Text = "Total (FCFA) :"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(18, 30)
        Label1.Name = "Label1"
        Label1.Size = New Size(68, 15)
        Label1.TabIndex = 2
        Label1.Text = "ID Boisson :"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(19, 213)
        Label5.Name = "Label5"
        Label5.Size = New Size(59, 15)
        Label5.TabIndex = 6
        Label5.Text = "Quantite :"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(28, 81)
        Label2.Name = "Label2"
        Label2.Size = New Size(40, 15)
        Label2.TabIndex = 3
        Label2.Text = "Nom :"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(26, 171)
        Label4.Name = "Label4"
        Label4.Size = New Size(33, 15)
        Label4.TabIndex = 5
        Label4.Text = "Prix :"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(26, 125)
        Label3.Name = "Label3"
        Label3.Size = New Size(37, 15)
        Label3.TabIndex = 4
        Label3.Text = "Type :"
        ' 
        ' BtVendre
        ' 
        BtVendre.Location = New Point(377, 277)
        BtVendre.Name = "BtVendre"
        BtVendre.Size = New Size(75, 23)
        BtVendre.TabIndex = 2
        BtVendre.Text = "VENDRE"
        BtVendre.UseVisualStyleBackColor = True
        ' 
        ' BtReinitialiser
        ' 
        BtReinitialiser.Location = New Point(371, 334)
        BtReinitialiser.Name = "BtReinitialiser"
        BtReinitialiser.Size = New Size(89, 23)
        BtReinitialiser.TabIndex = 3
        BtReinitialiser.Text = "REINITIALISER"
        BtReinitialiser.UseVisualStyleBackColor = True
        ' 
        ' Btfermer
        ' 
        Btfermer.Location = New Point(377, 395)
        Btfermer.Name = "Btfermer"
        Btfermer.Size = New Size(75, 23)
        Btfermer.TabIndex = 4
        Btfermer.Text = "FERMER"
        Btfermer.UseVisualStyleBackColor = True
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(456, 218)
        Label7.Name = "Label7"
        Label7.Size = New Size(68, 15)
        Label7.TabIndex = 5
        Label7.Text = "Recherche :"
        ' 
        ' Tbcherche
        ' 
        Tbcherche.Location = New Point(530, 211)
        Tbcherche.Multiline = True
        Tbcherche.Name = "Tbcherche"
        Tbcherche.Size = New Size(217, 31)
        Tbcherche.TabIndex = 6
        ' 
        ' Frmvendeur
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 526)
        Controls.Add(Tbcherche)
        Controls.Add(Label7)
        Controls.Add(Btfermer)
        Controls.Add(BtReinitialiser)
        Controls.Add(BtVendre)
        Controls.Add(GroupBox1)
        Controls.Add(GrilleBoissons)
        Name = "Frmvendeur"
        Text = "Vendeur - Gestion des Ventes"
        CType(GrilleBoissons, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents GrilleBoissons As DataGridView
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents TbIdBoisson As TextBox
    Friend WithEvents TbNom As TextBox
    Friend WithEvents TbType As TextBox
    Friend WithEvents TbPrix As TextBox
    Friend WithEvents TbQuantite As TextBox
    Friend WithEvents TbTotal As TextBox
    Friend WithEvents BtVendre As Button
    Friend WithEvents BtReinitialiser As Button
    Friend WithEvents Btfermer As Button
    Friend WithEvents Label7 As Label
    Friend WithEvents Tbcherche As TextBox
End Class
