Public Class Group
    'General Properties
    Public Property Name As String
    Public Property Description As String
    Public Property Members As New List(Of String)
    Public Property Commands As New List(Of String)
    Public Property Multiplier As Decimal
    Public Property Duration As TimeSpan
    Public Property ChannelGreeting As String
    Public Property JoinedGreeting As String
    Public Property LeftGreeting As String

    'Auto Join/Leave Properties
    Public Property EntryFee As Decimal
    Public Property Onlinetime As TimeSpan
    Public Property Hostingtime As TimeSpan
    Public Property Offlinetime As TimeSpan
    Public Property CurrencyMax As Decimal
    Public Property CurrencyMin As Decimal
    Public Property _Sub As Boolean
    Public Property SubMonthsMax As Integer
    Public Property SubMonthsMin As Integer
    Public Property Follower As Boolean
    Public Property _Mod As Boolean
    Public Property DonationMax As Decimal
    Public Property DonationMin As Decimal
    Public Property GiftsMax As Decimal
    Public Property GiftsMin As Decimal
    Public Property BitsMax As Integer
    Public Property BitsMin As Integer

    'Options
    Public Property FreezeCurrency As Boolean
    Public Property FreezeOnlineTIme As Boolean
    Public Property FreezeOfflinetime As Boolean
    Public Property FreezeHostingTime As Boolean
    Public Property Whitelisted As Boolean
    Public Property Invisible As Boolean
    Public Property Everyone As Boolean


End Class
