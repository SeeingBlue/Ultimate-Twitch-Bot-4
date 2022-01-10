Public Class frmCurrency
    Dim chan As Channel
    Sub New(_chan As Channel)

        ' This call is required by the designer.
        InitializeComponent()
        chan = _chan
        ' Add any initialization after the InitializeComponent() call.

    End Sub


    Private Sub frmCurrency_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        txtName.Text = chan.iCurrency.CurrencyName
        numOnlineCurrency.Value = chan.iCurrency.OnlineRate
        numHostingCurrency.Value = chan.iCurrency.HostingRate
        numOfflineCurrency.Value = chan.iCurrency.OfflineRate
        numDollarCurrency.Value = chan.iCurrency.DonationRate
        numGiftCurrency.Value = chan.iCurrency.SubGiftRate
        numHostCurrency.Value = chan.iCurrency.HostRate
        numRaidCurrency.Value = chan.iCurrency.RaidRate
        numFollowCurrency.Value = chan.iCurrency.FollowRate
        numSubCurrency.Value = chan.iCurrency.SubRate
        numBitCurrency.Value = chan.iCurrency.BitRate
        numChatCurrency.Value = chan.iCurrency.ChatRate
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        chan.iCurrency.CurrencyName = txtName.Text
        chan.iCurrency.OnlineRate = numOnlineCurrency.Value
        chan.iCurrency.HostingRate = numHostingCurrency.Value
        chan.iCurrency.OfflineRate = numOfflineCurrency.Value
        chan.iCurrency.DonationRate = numDollarCurrency.Value
        chan.iCurrency.SubGiftRate = numGiftCurrency.Value
        chan.iCurrency.HostRate = numHostCurrency.Value
        chan.iCurrency.RaidRate = numRaidCurrency.Value
        chan.iCurrency.FollowRate = numFollowCurrency.Value
        chan.iCurrency.SubRate = numSubCurrency.Value
        chan.iCurrency.BitRate = numBitCurrency.Value
        chan.iCurrency.ChatRate = numChatCurrency.Value
    End Sub

    Private Sub frmCurrency_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class

Public Class Currency
    Public Property CurrencyName As String
    Public Property OnlineRate As Decimal
    Public Property HostingRate As Decimal
    Public Property OfflineRate As Decimal
    Public Property DonationRate As Decimal
    Public Property SubGiftRate As Decimal
    Public Property HostRate As Decimal
    Public Property RaidRate As Decimal
    Public Property FollowRate As Decimal
    Public Property SubRate As Decimal
    Public Property BitRate As Decimal
    Public Property ChatRate As Decimal

    Sub New(name As String, online As Decimal, hosting As Decimal, offline As Decimal, donation As Decimal, subgift As Decimal, host As Decimal, raid As Decimal, follow As Decimal, _sub As Decimal, bit As Decimal, chat As Decimal)
        CurrencyName = name
        OnlineRate = online
        HostingRate = hosting
        OfflineRate = offline
        DonationRate = donation
        SubGiftRate = subgift
        HostRate = host
        raidrate = raid
        FollowRate = follow
        SubRate = _sub
        BitRate = bit
        ChatRate = chat
    End Sub

End Class