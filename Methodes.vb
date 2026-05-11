Imports System.Data.OleDb
Public Class Methodes
    Private Source As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\ADJOU-MOUMOUNI\Documents\Projet_VBNet\SOBEBRA.accdb"
    Private Cmd As OleDbCommand = Nothing
    Private Adapter As OleDbDataAdapter = Nothing
    Private Dtable As DataTable = Nothing
    Private Cnx As OleDbConnection = Nothing

    Public Function Verificonnexion() As Boolean
        Try
            If IsNothing(Me.Cnx) Then
                Me.Cnx = New OleDbConnection(Me.Source)
                Me.Cnx.Open()
            ElseIf Me.Cnx.State = ConnectionState.Closed Or
                Me.Cnx.State = ConnectionState.Broken Then
                Me.Cnx = New OleDbConnection(Me.Source)
                Me.Cnx.Open()
            End If
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

    'Fonction de recuperation
    Public Function RecupListeBoissons() As DataTable
        Me.Verificonnexion()
        Me.Cmd = New OleDbCommand()
        Me.Cmd.Connection = Me.Cnx
        Me.Cmd.CommandType = CommandType.StoredProcedure
        Me.Cmd.CommandText = "PS_Afficher_Boissons"
        Me.Adapter = New OleDbDataAdapter(Me.Cmd)
        Me.Dtable = New DataTable()
        Me.Adapter.Fill(Me.Dtable)
        Return Me.Dtable
    End Function

    'Fonction d'ajout
    Public Function AjouterBoisson(ByVal Boisson As ClsBoisson) As Boolean
        Try
            Me.Verificonnexion()
            Me.Cmd = New OleDbCommand()
            Me.Cmd.Connection = Me.Cnx
            Me.Cmd.CommandType = CommandType.StoredProcedure
            Me.Cmd.CommandText = "PS_Ajouter_Boissons"
            Me.Cmd.Parameters.AddWithValue("id_boisson", GetType(String)).Value = Boisson.IdBoisson
            Me.Cmd.Parameters.AddWithValue("nom", GetType(String)).Value = Boisson.Nom
            Me.Cmd.Parameters.AddWithValue("type", GetType(String)).Value = Boisson.Type
            Me.Cmd.Parameters.AddWithValue("prix", GetType(String)).Value = Boisson.Prix
            Me.Cmd.Parameters.AddWithValue("date_mise_en_bouteille", GetType(String)).Value = Boisson.DateMiseEnBouteille
            Me.Cmd.Parameters.AddWithValue("date_expiration", GetType(String)).Value = Boisson.DateExpiration
            Me.Cmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

    'Fonction de suppression
    Public Function SupprimerBoisson(ByVal Boisson As ClsBoisson) As Boolean
        Try
            Me.Verificonnexion()
            Me.Cmd = New OleDbCommand()
            Me.Cmd.Connection = Me.Cnx
            Me.Cmd.CommandType = CommandType.StoredProcedure
            Me.Cmd.CommandText = "PS_Supprimer_Boissons"
            Me.Cmd.Parameters.AddWithValue("id_boisson", GetType(String)).Value = Boisson.IdBoisson
            Me.Cmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

    'Fonction de modification
    Public Function ModifierBoisson(ByVal Boisson As ClsBoisson) As Boolean
        Try
            Me.Verificonnexion()
            Me.Cmd = New OleDbCommand()
            Me.Cmd.Connection = Me.Cnx
            Me.Cmd.CommandType = CommandType.StoredProcedure
            Me.Cmd.CommandText = "PS_Modifier_Boissons"
            Me.Cmd.Parameters.AddWithValue("id_boisson", GetType(String)).Value = Boisson.IdBoisson
            Me.Cmd.Parameters.AddWithValue("nom", GetType(String)).Value = Boisson.Nom
            Me.Cmd.Parameters.AddWithValue("type", GetType(String)).Value = Boisson.Type
            Me.Cmd.Parameters.AddWithValue("prix", GetType(String)).Value = Boisson.Prix
            Me.Cmd.Parameters.AddWithValue("date_mise_en_bouteille", GetType(String)).Value = Boisson.DateMiseEnBouteille
            Me.Cmd.Parameters.AddWithValue("date_expiration", GetType(String)).Value = Boisson.DateExpiration
            Me.Cmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function
End Class
