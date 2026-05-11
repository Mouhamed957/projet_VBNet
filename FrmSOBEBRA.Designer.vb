<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        MenuStrip1 = New MenuStrip()
        AccueilToolStripMenuItem = New ToolStripMenuItem()
        BienvenueToolStripMenuItem = New ToolStripMenuItem()
        VérifiéConnexionToolStripMenuItem = New ToolStripMenuItem()
        QuitterToolStripMenuItem = New ToolStripMenuItem()
        ToolStripMenuItem1 = New ToolStripMenuItem()
        BoissonsToolStripMenuItem1 = New ToolStripMenuItem()
        VendeurToolStripMenuItem1 = New ToolStripMenuItem()
        AideToolStripMenuItem = New ToolStripMenuItem()
        AProposToolStripMenuItem = New ToolStripMenuItem()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.Items.AddRange(New ToolStripItem() {AccueilToolStripMenuItem, ToolStripMenuItem1, AideToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(800, 24)
        MenuStrip1.TabIndex = 0
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' AccueilToolStripMenuItem
        ' 
        AccueilToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {BienvenueToolStripMenuItem, VérifiéConnexionToolStripMenuItem, QuitterToolStripMenuItem})
        AccueilToolStripMenuItem.Name = "AccueilToolStripMenuItem"
        AccueilToolStripMenuItem.Size = New Size(58, 20)
        AccueilToolStripMenuItem.Text = "Accueil"
        ' 
        ' BienvenueToolStripMenuItem
        ' 
        BienvenueToolStripMenuItem.Name = "BienvenueToolStripMenuItem"
        BienvenueToolStripMenuItem.Size = New Size(180, 22)
        BienvenueToolStripMenuItem.Text = "Bienvenue"
        ' 
        ' VérifiéConnexionToolStripMenuItem
        ' 
        VérifiéConnexionToolStripMenuItem.Name = "VérifiéConnexionToolStripMenuItem"
        VérifiéConnexionToolStripMenuItem.Size = New Size(180, 22)
        VérifiéConnexionToolStripMenuItem.Text = "Vérifié Connexion"
        ' 
        ' QuitterToolStripMenuItem
        ' 
        QuitterToolStripMenuItem.Name = "QuitterToolStripMenuItem"
        QuitterToolStripMenuItem.Size = New Size(180, 22)
        QuitterToolStripMenuItem.Text = "Quitter"
        ' 
        ' ToolStripMenuItem1
        ' 
        ToolStripMenuItem1.DropDownItems.AddRange(New ToolStripItem() {BoissonsToolStripMenuItem1, VendeurToolStripMenuItem1})
        ToolStripMenuItem1.Name = "ToolStripMenuItem1"
        ToolStripMenuItem1.Size = New Size(77, 20)
        ToolStripMenuItem1.Text = "Connexion"
        ' 
        ' BoissonsToolStripMenuItem1
        ' 
        BoissonsToolStripMenuItem1.Name = "BoissonsToolStripMenuItem1"
        BoissonsToolStripMenuItem1.Size = New Size(180, 22)
        BoissonsToolStripMenuItem1.Text = "Boissons"
        ' 
        ' VendeurToolStripMenuItem1
        ' 
        VendeurToolStripMenuItem1.Name = "VendeurToolStripMenuItem1"
        VendeurToolStripMenuItem1.Size = New Size(180, 22)
        VendeurToolStripMenuItem1.Text = "Vendeur"
        ' 
        ' AideToolStripMenuItem
        ' 
        AideToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {AProposToolStripMenuItem})
        AideToolStripMenuItem.Name = "AideToolStripMenuItem"
        AideToolStripMenuItem.Size = New Size(43, 20)
        AideToolStripMenuItem.Text = "Aide"
        ' 
        ' AProposToolStripMenuItem
        ' 
        AProposToolStripMenuItem.Name = "AProposToolStripMenuItem"
        AProposToolStripMenuItem.Size = New Size(180, 22)
        AProposToolStripMenuItem.Text = "A propos"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        MaximizeBox = False
        MinimizeBox = False
        Name = "Form1"
        Text = "GESOBEBRA - Gestion des Boissons"
        WindowState = FormWindowState.Maximized
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents AccueilToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BienvenueToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VérifiéConnexionToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents QuitterToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AideToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AProposToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents BoissonsToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents VendeurToolStripMenuItem1 As ToolStripMenuItem

End Class
