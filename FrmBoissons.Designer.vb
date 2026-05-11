<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmBoissons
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
        Label1 = New Label()
        GroupBox1 = New GroupBox()
        CbType = New ComboBox()
        ComboBox1 = New ComboBox()
        TbNom = New TextBox()
        Tbcherche = New TextBox()
        TbDateExp = New TextBox()
        TbDateMise = New TextBox()
        TbPrix = New TextBox()
        Label7 = New Label()
        Label6 = New Label()
        Label2 = New Label()
        Label5 = New Label()
        TbIdBoisson = New TextBox()
        Label3 = New Label()
        Label4 = New Label()
        Btnouveau = New Button()
        Btsupprimer = New Button()
        Btmodifier = New Button()
        Btfermer = New Button()
        Btenregistrer = New Button()
        CType(GrilleBoissons, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' GrilleBoissons
        ' 
        GrilleBoissons.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        GrilleBoissons.Location = New Point(15, 7)
        GrilleBoissons.Name = "GrilleBoissons"
        GrilleBoissons.Size = New Size(900, 174)
        GrilleBoissons.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(38, 29)
        Label1.Name = "Label1"
        Label1.Size = New Size(68, 15)
        Label1.TabIndex = 1
        Label1.Text = "ID Boisson :"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(CbType)
        GroupBox1.Controls.Add(ComboBox1)
        GroupBox1.Controls.Add(TbNom)
        GroupBox1.Controls.Add(Tbcherche)
        GroupBox1.Controls.Add(TbDateExp)
        GroupBox1.Controls.Add(TbDateMise)
        GroupBox1.Controls.Add(TbPrix)
        GroupBox1.Controls.Add(Label7)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Controls.Add(Label6)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(Label5)
        GroupBox1.Controls.Add(TbIdBoisson)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Location = New Point(15, 203)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(426, 401)
        GroupBox1.TabIndex = 2
        GroupBox1.TabStop = False
        GroupBox1.Text = "GroupBox1"
        ' 
        ' CbType
        ' 
        CbType.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        CbType.FormattingEnabled = True
        CbType.Items.AddRange(New Object() {"Eau", "Bière", "Sucrerie", "Panaché"})
        CbType.Location = New Point(235, 131)
        CbType.Name = "CbType"
        CbType.Size = New Size(121, 23)
        CbType.TabIndex = 3
        ' 
        ' ComboBox1
        ' 
        ComboBox1.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ComboBox1.FormattingEnabled = True
        ComboBox1.Location = New Point(479, 160)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(121, 23)
        ComboBox1.TabIndex = 3
        ' 
        ' TbNom
        ' 
        TbNom.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TbNom.Location = New Point(235, 68)
        TbNom.Multiline = True
        TbNom.Name = "TbNom"
        TbNom.Size = New Size(128, 32)
        TbNom.TabIndex = 13
        ' 
        ' Tbcherche
        ' 
        Tbcherche.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Tbcherche.Location = New Point(235, 346)
        Tbcherche.Multiline = True
        Tbcherche.Name = "Tbcherche"
        Tbcherche.Size = New Size(128, 32)
        Tbcherche.TabIndex = 12
        ' 
        ' TbDateExp
        ' 
        TbDateExp.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TbDateExp.Location = New Point(235, 290)
        TbDateExp.Multiline = True
        TbDateExp.Name = "TbDateExp"
        TbDateExp.Size = New Size(128, 32)
        TbDateExp.TabIndex = 11
        ' 
        ' TbDateMise
        ' 
        TbDateMise.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TbDateMise.Location = New Point(235, 240)
        TbDateMise.Multiline = True
        TbDateMise.Name = "TbDateMise"
        TbDateMise.Size = New Size(128, 32)
        TbDateMise.TabIndex = 10
        ' 
        ' TbPrix
        ' 
        TbPrix.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TbPrix.Location = New Point(235, 180)
        TbPrix.Multiline = True
        TbPrix.Name = "TbPrix"
        TbPrix.Size = New Size(128, 32)
        TbPrix.TabIndex = 9
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(50, 355)
        Label7.Name = "Label7"
        Label7.Size = New Size(68, 15)
        Label7.TabIndex = 8
        Label7.Text = "Recherche :"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(38, 300)
        Label6.Name = "Label6"
        Label6.Size = New Size(93, 15)
        Label6.TabIndex = 7
        Label6.Text = "Date Expiration :"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(49, 78)
        Label2.Name = "Label2"
        Label2.Size = New Size(40, 15)
        Label2.TabIndex = 3
        Label2.Text = "Nom :"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(19, 251)
        Label5.Name = "Label5"
        Label5.Size = New Size(130, 15)
        Label5.TabIndex = 6
        Label5.Text = "Date Mise en Bouteille :"
        ' 
        ' TbIdBoisson
        ' 
        TbIdBoisson.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TbIdBoisson.Location = New Point(235, 18)
        TbIdBoisson.Multiline = True
        TbIdBoisson.Name = "TbIdBoisson"
        TbIdBoisson.Size = New Size(128, 32)
        TbIdBoisson.TabIndex = 3
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(48, 134)
        Label3.Name = "Label3"
        Label3.Size = New Size(37, 15)
        Label3.TabIndex = 4
        Label3.Text = "Type :"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(52, 195)
        Label4.Name = "Label4"
        Label4.Size = New Size(33, 15)
        Label4.TabIndex = 5
        Label4.Text = "Prix :"
        ' 
        ' Btnouveau
        ' 
        Btnouveau.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Btnouveau.Location = New Point(546, 221)
        Btnouveau.Name = "Btnouveau"
        Btnouveau.Size = New Size(104, 32)
        Btnouveau.TabIndex = 3
        Btnouveau.Text = "NOUVEAU"
        Btnouveau.UseVisualStyleBackColor = True
        ' 
        ' Btsupprimer
        ' 
        Btsupprimer.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Btsupprimer.Location = New Point(546, 398)
        Btsupprimer.Name = "Btsupprimer"
        Btsupprimer.Size = New Size(104, 32)
        Btsupprimer.TabIndex = 4
        Btsupprimer.Text = "SUPPRIMER"
        Btsupprimer.UseVisualStyleBackColor = True
        ' 
        ' Btmodifier
        ' 
        Btmodifier.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Btmodifier.Location = New Point(546, 337)
        Btmodifier.Name = "Btmodifier"
        Btmodifier.Size = New Size(104, 32)
        Btmodifier.TabIndex = 5
        Btmodifier.Text = "MODIFIER"
        Btmodifier.UseVisualStyleBackColor = True
        ' 
        ' Btfermer
        ' 
        Btfermer.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Btfermer.Location = New Point(546, 454)
        Btfermer.Name = "Btfermer"
        Btfermer.Size = New Size(104, 32)
        Btfermer.TabIndex = 6
        Btfermer.Text = "FERMER"
        Btfermer.UseVisualStyleBackColor = True
        ' 
        ' Btenregistrer
        ' 
        Btenregistrer.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Btenregistrer.Location = New Point(546, 281)
        Btenregistrer.Name = "Btenregistrer"
        Btenregistrer.Size = New Size(104, 32)
        Btenregistrer.TabIndex = 7
        Btenregistrer.Text = "ENREGISTRER"
        Btenregistrer.UseVisualStyleBackColor = True
        ' 
        ' FrmBoissons
        ' 
        AutoScaleDimensions = New SizeF(664F, 1597F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1370, 749)
        Controls.Add(Btenregistrer)
        Controls.Add(Btfermer)
        Controls.Add(Btmodifier)
        Controls.Add(Btsupprimer)
        Controls.Add(Btnouveau)
        Controls.Add(GroupBox1)
        Controls.Add(GrilleBoissons)
        Font = New Font("Segoe UI", 900.6F)
        Margin = New Padding(285, 319, 285, 319)
        Name = "FrmBoissons"
        Text = "Administrateur - Gestion des Boissons"
        CType(GrilleBoissons, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents GrilleBoissons As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents TbNom As TextBox
    Friend WithEvents TbIdBoisson As TextBox
    Friend WithEvents TbPrix As TextBox
    Friend WithEvents TbDateMise As TextBox
    Friend WithEvents TbDateExp As TextBox
    Friend WithEvents Tbcherche As TextBox
    Friend WithEvents CbType As ComboBox
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Btnouveau As Button
    Friend WithEvents Btsupprimer As Button
    Friend WithEvents Btmodifier As Button
    Friend WithEvents Btfermer As Button
    Friend WithEvents Btenregistrer As Button
End Class
