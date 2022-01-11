Public Class frmTwitch
    Private chan As Channel

    Sub New(_chan As Channel)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        chan = _chan

    End Sub


    Private Sub btnBot_Click(sender As Object, e As EventArgs) Handles btnBot.Click
        If txtBotOauth.Text = "" Then
            Dim wbOauth As New frmBrowser("https://id.twitch.tv/oauth2/authorize?response_type=token&client_id=o5lkyfwd92ozert9mfm1eoei0jdjffb&redirect_uri=http://seeingblue.us/blog/thank-using-ultimate-twitch-bot/&scope=user:read:email+channel:moderate+chat:edit+chat:read+whispers:read+whispers:edit", Me, True)
            wbOauth.Show()
            wbOauth.Focus()
        Else
            Dim loweredStrg = txtBotOauth.Text.ToLower
            txtBotOauth.Text = loweredStrg.Replace("oauth:", "")
            SetBotAcc()
        End If
    End Sub
    Private Sub btnBroadcaster_Click(sender As Object, e As EventArgs) Handles btnBroadcaster.Click
        If txtBroadcasterOauth.Text = "" Then
            Dim wbOauth As New frmBrowser("https://id.twitch.tv/oauth2/authorize?response_type=token&client_id=o5lkyfwd92ozert9mfm1eoei0jdjffb&redirect_uri=http://seeingblue.us/blog/thank-using-ultimate-twitch-bot/&scope=user:read:email+channel:moderate+chat:edit+chat:read+whispers:read+whispers:edit+analytics:read:extensions+analytics:read:games+bits:read+channel:read:subscriptions+clips:edit+user:edit+user:edit:broadcast+user:read:broadcast", Me, False)
            wbOauth.Show()
            wbOauth.Focus()
        Else
            Dim loweredStrg = txtBroadcasterOauth.Text.ToLower
            txtBroadcasterOauth.Text = loweredStrg.Replace("oauth:", "")
            SetBroadcasterAcc()
        End If
    End Sub

    Private Sub SetBotAcc()
        chan._api.OauthCheck(chan.vBot, txtBotOauth.Text)
        If chan.vBot.login > "" Then
            lblBotName.Text = chan.vBot.display_name
            chan.vBot.oauth = txtBotOauth.Text
            'MsgBox("Congratulation! Account Verified.", MsgBoxStyle.OkOnly, "Verified")
        Else
            lblBotName.Text = ""
            txtBotOauth.Clear()
            MsgBox("Oauth is empty or invalid format.", MsgBoxStyle.OkOnly, "Error")
        End If
    End Sub

    Private Sub SetBroadcasterAcc()
        chan._api.OauthCheck(chan.vCaster, txtBroadcasterOauth.Text)
        If chan.vCaster.login > "" Then
            lblBroadcasterName.Text = chan.vCaster.display_name
            chan.vCaster.oauth = txtBroadcasterOauth.Text
            'MsgBox("Congratulation! Account Verified.", MsgBoxStyle.OkOnly, "Verified")
        Else
            lblBroadcasterName.Text = ""
            txtBroadcasterOauth.Clear()
            MsgBox("Oauth is empty or invalid format.", MsgBoxStyle.OkOnly, "Error")
        End If
    End Sub

#Region "GUI Functions"
    Private Sub chkBot_CheckedChanged(sender As Object, e As EventArgs) Handles chkBotChars.CheckedChanged
        If chkBotChars.Checked Then
            txtBotOauth.UseSystemPasswordChar = False
        Else
            txtBotOauth.UseSystemPasswordChar = True
        End If
    End Sub
    Private Sub chkBroadcaster_CheckedChanged(sender As Object, e As EventArgs) Handles chkBroadcasterChars.CheckedChanged
        If chkBroadcasterChars.Checked Then
            txtBroadcasterOauth.UseSystemPasswordChar = False
        Else
            txtBroadcasterOauth.UseSystemPasswordChar = True
        End If
    End Sub
    Private Sub txtBot_TextChanged(sender As Object, e As EventArgs) Handles txtBotOauth.TextChanged
        If txtBotOauth.Text = "" Then
            btnBot.Text = "Generate"
            chan.vBot.oauth = ""
        Else
            btnBot.Text = "Verify"
            chan.vBot.oauth = txtBotOauth.Text
        End If
    End Sub
    Private Sub txtbroadcaster_TextChanged(sender As Object, e As EventArgs) Handles txtBroadcasterOauth.TextChanged
        If txtBroadcasterOauth.Text = "" Then
            btnBroadcaster.Text = "Generate"
            chan.vCaster.oauth = ""
        Else
            btnBroadcaster.Text = "Verify"
            chan.vCaster.oauth = txtBroadcasterOauth.Text
        End If
    End Sub

    Private Sub lblLogout_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lblLogout.LinkClicked
        Process.Start("iexplore.exe", "https://www.twitch.tv")
    End Sub

    Private Sub TwitchAccsGUI_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        lblBotName.Text = chan.vBot.display_name
        lblBroadcasterName.Text = chan.vCaster.display_name
        txtBotOauth.Text = chan.vBot.oauth
        txtBroadcasterOauth.Text = chan.vCaster.oauth
    End Sub

    Private Sub frmTwitch_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

#End Region

End Class