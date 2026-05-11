Public Class ClsBoisson
    Private _IdBoisson As String = ""
    Private _Nom As String = ""
    Private _Type As String = ""
    Private _Prix As String = ""
    Private _DateMiseEnBouteille As String = ""
    Private _DateExpiration As String = ""

    Public Property IdBoisson
        Set(ByVal value)
            Me._IdBoisson = value
        End Set
        Get
            Return Me._IdBoisson
        End Get
    End Property

    Public Property Nom
        Set(ByVal value)
            Me._Nom = value
        End Set
        Get
            Return Me._Nom
        End Get
    End Property

    Public Property Type
        Set(ByVal value)
            Me._Type = value
        End Set
        Get
            Return Me._Type
        End Get
    End Property

    Public Property Prix
        Set(ByVal value)
            Me._Prix = value
        End Set
        Get
            Return Me._Prix
        End Get
    End Property

    Public Property DateMiseEnBouteille
        Set(ByVal value)
            Me._DateMiseEnBouteille = value
        End Set
        Get
            Return Me._DateMiseEnBouteille
        End Get
    End Property

    Public Property DateExpiration
        Set(ByVal value)
            Me._DateExpiration = value
        End Set
        Get
            Return Me._DateExpiration
        End Get
    End Property
End Class
