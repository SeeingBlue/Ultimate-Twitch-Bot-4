Public Class NotificationButton
    Public Enum NotifyType
        follower
        host
        newSub
        reSub
        subGift
        donation
        ritual
        raid
        communitySub
        bits
        bitstier
        giftpaidupgrade
    End Enum

    Sub New(type As NotifyType, args() As Object) ', v As Viewer, chan As Channel, Optional value As String = "0", Optional recip As Viewer = Nothing)
        '0 = viewer
        '1 = chan
        '2 = optional value
        '3 = optional recip viewer
        ' This call is required by the designer.
        InitializeComponent()
        Select Case type
            Case 0 'Follower
                btnMain.Text = "Follow: " & VerifyName(args(0))
            Case 1 'Host
                btnMain.Text = "Host: " & VerifyName(args(0))
            Case 2 'newSub
                btnMain.Text = "New Sub: " & VerifyName(args(0))
            Case 3 'Resub
                btnMain.Text = "Resub: " & VerifyName(args(0)) & ": " & args(2) & " Month(s)"
            Case 4 'SubGift
                btnMain.Text = VerifyName(args(0)) & " gifted sub to " & VerifyName(args(3))
            Case 5 'Donation
                btnMain.Text = "Donation: " & VerifyName(args(0)) & ": $" & args(2)
            Case 6 'Ritual
                btnMain.Text = "New Chatter: " & VerifyName(args(0))
            Case 7 'Raid
                btnMain.Text = "Raid: " & VerifyName(args(0)) & ": " & args(2)
            Case 8 'submysterygift
                btnMain.Text = "Community Gift: " & VerifyName(args(0)) & ": " & args(2)
            Case 9 'Bits
                btnMain.Text = "Bits: " & VerifyName(args(0)) & ": " & args(2)
            Case 10 'bitstier
                btnMain.Text = "Bits Tier Up: " & VerifyName(args(0)) & ": " & args(2)
            Case 11 'giftpaidupgrade
                btnMain.Text = "Sub Gift Renewed: " & VerifyName(args(0))
        End Select
        btnMain.ForeColor = args(1).NotifyColors.Item(type)
        ttNoti.SetToolTip(btnMain, btnMain.Text)
        '' Add any initialization after the InitializeComponent() call.
    End Sub

    Private Function VerifyName(v As Viewer)
        Dim name As String
        If v.display_name = "" Then
            name = v.login
        Else
            name = v.display_name
        End If
        Return name
    End Function

    Private Sub btnMain_Click(sender As Object, e As EventArgs) Handles btnMain.Click
        Me.Parent.Controls.Remove(Me)
        Me.Dispose()
    End Sub
End Class