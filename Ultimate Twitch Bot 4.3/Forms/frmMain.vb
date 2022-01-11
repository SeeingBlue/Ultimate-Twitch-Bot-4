Imports System
Imports System.IO
Imports System.Net.Sockets
Imports System.Text
Imports Microsoft.VisualBasic.FileIO
Imports TwitchChatSharp

Public Class frmMain

#Region "Global Variables"
    Private WithEvents botClient As TwitchConnection
    Private WithEvents casterClient As TwitchConnection
    Private Chan As New Channel

#End Region

#Region "Delegates"
    Delegate Sub ChangeStatusStripTextandForecolorDelegate(ByVal ctrl As StatusStrip, ByVal lbl As String, ByVal str As String, tt As ToolTip, ByVal _color As Color)
    Public Shared Sub ChangeStatusStripTextandForecolor(ByVal ctrl As StatusStrip, ByVal lbl As String, ByVal str As String, tt As ToolTip, Optional ByVal _color As Color = Nothing)
        If ctrl.InvokeRequired Then
            ctrl.Invoke(New ChangeStatusStripTextandForecolorDelegate(AddressOf ChangeStatusStripTextandForecolor), New Object() {ctrl, lbl, str, tt, _color})
            Return
        End If
        ctrl.Items.Item(lbl).Text = str
        If Not IsNothing(_color) Then ctrl.Items.Item(lbl).ForeColor = _color
        tt.SetToolTip(ctrl, str)
        ctrl.Update()
    End Sub

    Delegate Sub ChangeTextDelegate(ByVal ctrl As Label, ByVal str As String)
    Public Shared Sub ChangeText(ByVal ctrl As Label, ByVal str As String)
        If ctrl.InvokeRequired Then
            ctrl.Invoke(New ChangeTextDelegate(AddressOf ChangeText), New Object() {ctrl, str})
            Return
        End If
        ctrl.Text = str
    End Sub

    Delegate Sub NotificationDelegate(ctrl As FlowLayoutPanel, n As NotificationButton)
    Public Shared Sub Notification(ctrl As FlowLayoutPanel, n As NotificationButton)
        If ctrl.InvokeRequired Then
            ctrl.Invoke(New NotificationDelegate(AddressOf Notification), New Object() {ctrl, n})
            Return
        End If
        ctrl.Controls.Add(n)
        ctrl.Refresh()
    End Sub

#End Region

#Region "Loading/Unloading"
    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not Directory.Exists(Chan.UTBSettings) Then
            Chan.LaunchFirstTime()
        End If
        Chan.LoadAll()
    End Sub

    Private Sub frmMain_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        e.Cancel = True
        Dim result = MsgBox("Are you sure you want to exit?", MsgBoxStyle.YesNo, "Exit")
        If result = MsgBoxResult.Yes Then
            Me.Visible = False
            GlobalShutdown()
            Chan.WriteBotConfig()
            End
        End If
    End Sub


#End Region

#Region "Menu"

    Private Sub mnuConnect_Click(sender As Object, e As EventArgs) Handles mnuConnect.Click
        'If both bot or caster clients are currently connected, ignore and exit.
        If Not IsNothing(botClient) Or Not IsNothing(casterClient) Then
            Exit Sub
            ' If botClient.IsConnected Or casterClient.IsConnected Then Exit Sub
        End If

        If Not IsNothing(Chan._frmTwitch) AndAlso Not Chan._frmTwitch.IsDisposed Then
            Chan._frmTwitch.Close()
        End If

        'Check if oauth is known.
        If Chan.vCaster.oauth > "" And Chan.vBot.oauth > "" Then
            'Found oauths, now verify them.
            SilentOauthCheck()
            'Check if both oauths were verified.
            If Chan.vCaster.login > "" And Chan.vBot.login > "" Then
                If bgFullLoad.IsBusy Then Exit Sub
                bgFullLoad.RunWorkerAsync()
            Else
                MsgBox("Check your Twitch accounts again.", MsgBoxStyle.OkOnly, "Error")
                mnuTwitchAccs.PerformClick()
            End If
        Else
            MsgBox("Must set your Twitch accounts first.", MsgBoxStyle.OkOnly, "Error")
            mnuTwitchAccs.PerformClick()
        End If
    End Sub

    Private Sub mnuDisconnect_Click(sender As Object, e As EventArgs) Handles mnuDisconnect.Click
        GlobalShutdown()
    End Sub

    Private Sub mnuTwitchAccs_Click(sender As Object, e As EventArgs) Handles mnuTwitchAccs.Click
        If Not IsNothing(botClient) Or Not IsNothing(casterClient) Then
            'If botClient.IsConnected Or casterClient.IsConnected Then
            MsgBox("Must disconnect before making changes to Twitch accounts.")
            Exit Sub
            'End If
        End If
        Chan.OpenTwitchAccounts()
    End Sub

    Private Sub mnuExit_Click(sender As Object, e As EventArgs) Handles mnuExit.Click
        Close()
    End Sub

    Private Sub mnuAllColor_Click(sender As Object, e As EventArgs)
        dlgColor.ShowDialog()
        Dim c As Color = dlgColor.Color
        Chan.NotifyColors.Item(0) = c
        Chan.NotifyColors.Item(1) = c
        Chan.NotifyColors.Item(2) = c
        Chan.NotifyColors.Item(3) = c
        Chan.NotifyColors.Item(4) = c
        Chan.NotifyColors.Item(5) = c
        Chan.NotifyColors.Item(6) = c
        Chan.NotifyColors.Item(7) = c
        Chan.NotifyColors.Item(8) = c
        Chan.NotifyColors.Item(9) = c
        Chan.NotifyColors.Item(10) = c
        Chan.NotifyColors.Item(11) = c
    End Sub

    Private Sub mnuFollowerColor_Click(sender As Object, e As EventArgs)
        dlgColor.ShowDialog()
        Dim c As Color = dlgColor.Color
        Chan.NotifyColors.Item(0) = c
    End Sub

    Private Sub mnuHostSetColor_Click(sender As Object, e As EventArgs)
        dlgColor.ShowDialog()
        Dim c As Color = dlgColor.Color
        Chan.NotifyColors.Item(1) = c
    End Sub

    Private Sub mnuSubColor_Click(sender As Object, e As EventArgs)
        dlgColor.ShowDialog()
        Dim c As Color = dlgColor.Color
        Chan.NotifyColors.Item(2) = c
    End Sub

    Private Sub mnuResubColor_Click(sender As Object, e As EventArgs)
        dlgColor.ShowDialog()
        Dim c As Color = dlgColor.Color
        Chan.NotifyColors.Item(3) = c
    End Sub

    Private Sub mnuGiftColor_Click(sender As Object, e As EventArgs)
        dlgColor.ShowDialog()
        Dim c As Color = dlgColor.Color
        Chan.NotifyColors.Item(4) = c
    End Sub

    Private Sub mnuDonationColor_Click(sender As Object, e As EventArgs)
        dlgColor.ShowDialog()
        Dim c As Color = dlgColor.Color
        Chan.NotifyColors.Item(5) = c
    End Sub

    Private Sub mnuNewColor_Click(sender As Object, e As EventArgs)
        dlgColor.ShowDialog()
        Dim c As Color = dlgColor.Color
        Chan.NotifyColors.Item(6) = c
    End Sub

    Private Sub mnuRaidColor_Click(sender As Object, e As EventArgs)
        dlgColor.ShowDialog()
        Dim c As Color = dlgColor.Color
        Chan.NotifyColors.Item(7) = c
    End Sub

    Private Sub mnuTestNotify_Click(sender As Object, e As EventArgs) Handles mnuTestNotify.Click
        Dim args() As Object = {Chan.vCaster, Chan}
        Chan.Notifications.Add(New KeyValuePair(Of Channel.Ircmsgtypes, Object())(Channel.Ircmsgtypes.follower, args))
    End Sub

    Private Sub mnuNotiClearAll_Click(sender As Object, e As EventArgs)
        flpAlerts.Visible = False
        flpAlerts.Refresh()
        flpAlerts.Controls.Clear()
        flpAlerts.Visible = True
        flpAlerts.Refresh()
    End Sub

    Private Sub mnuNotiAllOn_Click(sender As Object, e As EventArgs)
        Chan.NotifyToggle.Item(0) = True
        Chan.NotifyToggle.Item(1) = True
        Chan.NotifyToggle.Item(2) = True
        Chan.NotifyToggle.Item(3) = True
        Chan.NotifyToggle.Item(4) = True
        Chan.NotifyToggle.Item(5) = True
        Chan.NotifyToggle.Item(6) = True
        Chan.NotifyToggle.Item(7) = True
        Chan.NotifyToggle.Item(8) = True
        Chan.NotifyToggle.Item(9) = True
        Chan.NotifyToggle.Item(10) = True
        Chan.NotifyToggle.Item(11) = True
    End Sub

    Private Sub mnuNotiAllOff_Click(sender As Object, e As EventArgs)
        Chan.NotifyToggle.Item(0) = False
        Chan.NotifyToggle.Item(1) = False
        Chan.NotifyToggle.Item(2) = False
        Chan.NotifyToggle.Item(3) = False
        Chan.NotifyToggle.Item(4) = False
        Chan.NotifyToggle.Item(5) = False
        Chan.NotifyToggle.Item(6) = False
        Chan.NotifyToggle.Item(7) = False
        Chan.NotifyToggle.Item(8) = False
        Chan.NotifyToggle.Item(9) = False
        Chan.NotifyToggle.Item(10) = False
        Chan.NotifyToggle.Item(11) = False

    End Sub

    Private Sub mnuFollowerOn_Click(sender As Object, e As EventArgs)
        Chan.NotifyToggle.Item(0) = True
    End Sub

    Private Sub mnuFollowerOff_Click(sender As Object, e As EventArgs)
        Chan.NotifyToggle.Item(0) = False
    End Sub

    Private Sub mnuHostOn_Click(sender As Object, e As EventArgs)
        Chan.NotifyToggle.Item(2) = True
    End Sub

    Private Sub mnuHostOff_Click(sender As Object, e As EventArgs)
        Chan.NotifyToggle.Item(2) = False
    End Sub

    Private Sub mnuSubOn_Click(sender As Object, e As EventArgs)
        Chan.NotifyToggle.Item(2) = True
    End Sub

    Private Sub mnuSubOff_Click(sender As Object, e As EventArgs)
        Chan.NotifyToggle.Item(2) = False
    End Sub

    Private Sub mnuResubOn_Click(sender As Object, e As EventArgs)
        Chan.NotifyToggle.Item(3) = True
    End Sub

    Private Sub mnuResubOff_Click(sender As Object, e As EventArgs)
        Chan.NotifyToggle.Item(3) = False
    End Sub

    Private Sub mnuGiftSubOn_Click(sender As Object, e As EventArgs)
        Chan.NotifyToggle.Item(4) = True
    End Sub

    Private Sub mnuGiftSubOff_Click(sender As Object, e As EventArgs)
        Chan.NotifyToggle.Item(4) = False
    End Sub

    Private Sub mnuDonationOn_Click(sender As Object, e As EventArgs)
        Chan.NotifyToggle.Item(5) = True
    End Sub

    Private Sub mnuDonationOff_Click(sender As Object, e As EventArgs)
        Chan.NotifyToggle.Item(5) = False
    End Sub

    Private Sub mnuNewOn_Click(sender As Object, e As EventArgs)
        Chan.NotifyToggle.Item(6) = True
    End Sub

    Private Sub mnuNewOff_Click(sender As Object, e As EventArgs)
        Chan.NotifyToggle.Item(6) = False
    End Sub

    Private Sub mnuRaidOn_Click(sender As Object, e As EventArgs)
        Chan.NotifyToggle.Item(7) = True
    End Sub

    Private Sub mnuRaidOff_Click(sender As Object, e As EventArgs)
        Chan.NotifyToggle.Item(7) = False
    End Sub

    Private Sub mnuCommunityGiftsOn_Click(sender As Object, e As EventArgs)
        Chan.NotifyToggle.Item(8) = True
    End Sub

    Private Sub mnuCommunityGIftsOff_Click(sender As Object, e As EventArgs)
        Chan.NotifyToggle.Item(8) = False
    End Sub

    Private Sub mnuCommunityGiftsColor_Click(sender As Object, e As EventArgs)
        dlgColor.ShowDialog()
        Dim c As Color = dlgColor.Color
        Chan.NotifyColors.Item(8) = c
    End Sub

    Private Sub mnuBitsOn_Click(sender As Object, e As EventArgs)
        Chan.NotifyToggle.Item(9) = True
    End Sub

    Private Sub mnuBitsOff_Click(sender As Object, e As EventArgs)
        Chan.NotifyToggle.Item(9) = False
    End Sub

    Private Sub mnuBitsColor_Click(sender As Object, e As EventArgs)
        dlgColor.ShowDialog()
        Dim c As Color = dlgColor.Color
        Chan.NotifyColors.Item(9) = c
    End Sub

    Private Sub mnuBitsTierOn_Click(sender As Object, e As EventArgs)
        Chan.NotifyToggle.Item(10) = True
    End Sub

    Private Sub mnuBitsTierOff_Click(sender As Object, e As EventArgs)
        Chan.NotifyToggle.Item(10) = False
    End Sub

    Private Sub mnuBitsTierColor_Click(sender As Object, e As EventArgs)
        dlgColor.ShowDialog()
        Dim c As Color = dlgColor.Color
        Chan.NotifyColors.Item(10) = c
    End Sub

    Private Sub mnuGiftUpdateOn_Click(sender As Object, e As EventArgs)
        Chan.NotifyToggle.Item(11) = True
    End Sub

    Private Sub mnuGiftUpgradeOff_Click(sender As Object, e As EventArgs)
        Chan.NotifyToggle.Item(11) = False
    End Sub

    Private Sub mnuGiftUpgradeColor_Click(sender As Object, e As EventArgs)
        dlgColor.ShowDialog()
        Dim c As Color = dlgColor.Color
        Chan.NotifyColors.Item(11) = c
    End Sub

    Private Sub mnuFollowCheckOn_Click(sender As Object, e As EventArgs)
        Chan.FollowerCheck = True
    End Sub

    Private Sub mnuFollowCheckOff_Click(sender As Object, e As EventArgs)
        Chan.FollowerCheck = False
    End Sub

    Private Sub mnuTimeout_Click(sender As Object, e As EventArgs) Handles mnuTimeout.Click
        If Not IsNothing(casterClient) Then 'AndAlso casterClient.IsConnected Then
            Dim user As String
            user = InputBox("Username to Timeout?", "Timeout")
            If user = "" Then Exit Sub
            Dim time As Integer
            time = InputBox("How long to timeout?(In minutes)", "Timeout", "0")
            If Not IsNumeric(time) Then Exit Sub
            If time < 0 Or time = "" Then Exit Sub
            'casterClient.SendRaw("PRIVMSG #" & vCaster.login & " :/timeout " & user & " " & time)
        End If
    End Sub

    Private Sub mnuBan_Click(sender As Object, e As EventArgs) Handles mnuBan.Click
        If Not IsNothing(casterClient) Then 'AndAlso casterClient.IsConnected Then
            Dim user As String
            user = InputBox("Username to ban?", "Ban")
            'casterClient.SendRaw("PRIVMSG #" & vCaster.login & " :/ban " & user)
        End If
    End Sub

    Private Sub mnuUnban_Click(sender As Object, e As EventArgs) Handles mnuUnban.Click
        If Not IsNothing(casterClient) Then 'AndAlso casterClient.IsConnected Then
            Dim user As String
            user = InputBox("Username to unban?", "Unban")
            'casterClient.SendRaw("PRIVMSG #" & vCaster.login & " :/unban " & user)
        End If
    End Sub

    Private Sub mnuHost_Click(sender As Object, e As EventArgs) Handles mnuHost.Click
        If Not IsNothing(casterClient) Then 'AndAlso casterClient.IsConnected Then
            Dim hosting As String
            hosting = InputBox("Channel to host?(blank = unhost)", "Hosting", "")
            If hosting > "" Then
                'casterClient.SendRaw("PRIVMSG #" & vCaster.login & " :/host " & hosting)
            Else
                'casterClient.SendRaw("PRIVMSG #" & vCaster.login & " :/unhost")
            End If
        End If
    End Sub

    Private Sub mnuRaid_Click(sender As Object, e As EventArgs) Handles mnuRaid.Click
        If Not IsNothing(casterClient) Then 'AndAlso casterClient.IsConnected Then
            Dim user As String
            user = InputBox("Channel to raid?(blank = unraid)", "Raiding", "")
            If user > "" Then
                If user > "" Then
                    'casterClient.SendRaw("PRIVMSG #" & vCaster.login & " :/raid " & user)
                Else
                    'casterClient.SendRaw("PRIVMSG #" & vCaster.login & " :/unraid")
                End If
            End If
        End If
    End Sub

    Private Sub mnuSubOnly_Click(sender As Object, e As EventArgs) Handles mnuSubOnly.Click
        If Not IsNothing(casterClient) Then 'AndAlso casterClient.IsConnected Then
            If Chan.SubOnly = True Then
                'casterClient.SendRaw("PRIVMSG #" & vCaster.login & " :/subscribersoff")
            Else
                'casterClient.SendRaw("PRIVMSG #" & vCaster.login & " :/subscribers")
            End If
        End If
    End Sub

    Private Sub mnuSlowMode_Click(sender As Object, e As EventArgs) Handles mnuSlowMode.Click
        If Not IsNothing(casterClient) Then 'AndAlso casterClient.IsConnected Then
            Dim secs As String = InputBox("How many seconds to enable slow mode for?" & vbNewLine & "Leave blank to disable.", "Slow Mode", "0")
            If secs = 0 Then
                'casterClient.SendRaw("PRIVMSG #" & vCaster.login & " :/slowoff")
            Else
                'casterClient.SendRaw("PRIVMSG #" & vCaster.login & " :/slow " & secs)
            End If
        End If
    End Sub

    Private Sub mnuFollowerOnly_Click(sender As Object, e As EventArgs) Handles mnuFollowerOnly.Click
        If Not IsNothing(casterClient) Then 'AndAlso casterClient.IsConnected Then
            Dim cmd As String
            cmd = InputBox("How long should viewers be required to follow before chatting?" & vbNewLine _
            & "(Ex: 2 days, 1 hours, 3 months OR 1h, 30m, 3m. Blank to disable.", "Follower Mode", "")
            If cmd = "" Then
                'casterClient.SendRaw("PRIVMSG #" & vCaster.login & " :/followersoff")
            Else
                'casterClient.SendRaw("PRIVMSG #" & vCaster.login & " :/followers " & cmd)
            End If
        End If
    End Sub

    Private Sub mnuR9KMode_Click(sender As Object, e As EventArgs) Handles mnuR9KMode.Click
        If Not IsNothing(casterClient) Then 'AndAlso casterClient.IsConnected Then
            If Chan.R9k = True Then
                'casterClient.SendRaw("PRIVMSG #" & vCaster.login & " :/r9kbetaoff")
            Else
                'casterClient.SendRaw("PRIVMSG #" & vCaster.login & " :/r9kbeta")
            End If
        End If
    End Sub

    Private Sub mnuEmoteOnly_Click(sender As Object, e As EventArgs) Handles mnuEmoteOnly.Click
        If Not IsNothing(casterClient) Then 'AndAlso casterClient.IsConnected Then
            If Chan.EmoteOnly = True Then
                'casterClient.SendRaw("PRIVMSG #" & vCaster.login & " :/emoteonlyoff")
            Else
                'casterClient.SendRaw("PRIVMSG #" & vCaster.login & " :/emoteonly")
            End If
        End If
    End Sub

    Private Sub mnuClearChat_Click(sender As Object, e As EventArgs) Handles mnuClearChat.Click
        If Not IsNothing(casterClient) Then 'AndAlso casterClient.IsConnected Then
            'casterClient.SendMessage(vCaster.login, "/clear")
            'casterClient.SendRaw("PRIVMSG #" & vCaster.login & " :/clear")
        End If
    End Sub

    Private Sub mnuSetCustomChannel_Click(sender As Object, e As EventArgs) Handles mnuSetCustomChannel.Click
        Dim _name As String = InputBox("Channel Name")
        Chan.vCaster.login = _name
        Chan.vCaster.fakelogin = True
        Chan.vBot.login = _name
        Chan.vBot.fakelogin = True
    End Sub

    Private Sub mnuHomePage_Click(sender As Object, e As EventArgs) Handles mnuHomePage.Click


        MessageBox.Show("Would you like to visit our Website?",
    "Website",
    MessageBoxButtons.OK,
    MessageBoxIcon.Information,
    MessageBoxDefaultButton.Button1,
    0, '0 is default otherwise use MessageBoxOptions Enum, note for Josh from Tunc
    "https://seeingblue.us/utb",
    "keyword")

    End Sub

    Private Sub mnuDiscord_Click(sender As Object, e As EventArgs) Handles mnuDiscord.Click

    End Sub

    Private Sub mnuAbout_Click(sender As Object, e As EventArgs) Handles mnuAbout.Click
        MsgBox("Welcome to UTB 4 test text")
    End Sub

    Private Sub mnuRestoreDefault_Click(sender As Object, e As EventArgs)
        Chan.NotifyColors.Item(0) = Color.DeepSkyBlue
        Chan.NotifyColors.Item(1) = Color.DarkOrange
        Chan.NotifyColors.Item(2) = Color.Gold
        Chan.NotifyColors.Item(3) = Color.Yellow
        Chan.NotifyColors.Item(4) = Color.Khaki
        Chan.NotifyColors.Item(5) = Color.LimeGreen
        Chan.NotifyColors.Item(6) = Color.Cyan
        Chan.NotifyColors.Item(7) = Color.Red
        Chan.NotifyColors.Item(8) = Color.Beige
        Chan.NotifyColors.Item(9) = Color.MediumOrchid
        Chan.NotifyColors.Item(10) = Color.DarkViolet
        Chan.NotifyColors.Item(11) = Color.Goldenrod
    End Sub

    Private Sub mnuAccounts_Click(sender As Object, e As EventArgs) Handles mnuAccounts.Click
        Chan.OpenViewerAccounts()
    End Sub

    Private Sub picLogo_Click(sender As Object, e As EventArgs) Handles picLogo.Click
        Process.Start("https://twitch.tv/" & Chan.vCaster.login)
    End Sub

    Private Sub mnuStreamInfo_Click(sender As Object, e As EventArgs) Handles mnuStreamInfo.Click
        'https://www.twitch.tv/popout/seeingblue/dashboard/live/stream-info
    End Sub

    Private Sub mnuStreamHealth_Click(sender As Object, e As EventArgs) Handles mnuStreamHealth.Click
        'https://www.twitch.tv/popout/seeingblue/dashboard/live/stream-health
    End Sub

    Private Sub mnuStreamPreview_Click(sender As Object, e As EventArgs) Handles mnuStreamPreview.Click
        'https://www.twitch.tv/popout/seeingblue/dashboard/live/video-preview
    End Sub

    Private Sub mnuStreamMarkers_Click(sender As Object, e As EventArgs) Handles mnuStreamMarkers.Click
        'https://www.twitch.tv/popout/seeingblue/dashboard/live/stream-marker
    End Sub

    Private Sub mnuStreamStats_Click(sender As Object, e As EventArgs) Handles mnuStreamStats.Click
        'https://www.twitch.tv/popout/seeingblue/dashboard/live/stats
    End Sub

    Private Sub mnuStreamChat_Click(sender As Object, e As EventArgs) Handles mnuStreamChat.Click
        'https://www.twitch.tv/popout/seeingblue/dashboard/live/chat
    End Sub

    Private Sub mnuStreamRaidHost_Click(sender As Object, e As EventArgs) Handles mnuStreamRaidHost.Click
        'https://www.twitch.tv/popout/seeingblue/dashboard/live/collab
    End Sub

    Private Sub mnuCurrencyRates_Click(sender As Object, e As EventArgs)
        Chan.OpenCurrencyRates()
    End Sub

    Private Sub mnuDevDash_Click(sender As Object, e As EventArgs) Handles mnuDevDash.Click
        Chan.OpenDevDash()
    End Sub

    Private Sub mnuCommands_Click(sender As Object, e As EventArgs) Handles mnuCommands.Click
        Chan.OpenCommands()

    End Sub

#End Region

#Region "Caster"

    Private Sub ConnectCasterAccount()
        picLogo.Image = Chan.vCaster.logo
        casterClient = New TwitchConnection(Chan.vCaster.login, Chan.vCaster.oauth, ChatEdgeCluster.Aws, 6697, New String(2) {"twitch.tv/tags", "twitch.tv/commands", "twitch.tv/membership"}, 1500, True)
        casterClient.ConnectAsync()
    End Sub

    Private Sub casterClient_OnConnected(ByVal sender As Object, ByVal e As IrcConnectedEventArgs) Handles casterClient.Connected
        Console.WriteLine($"Caster onConnected Triggered")
        casterClient.JoinChannel(Chan.vCaster.login)
        ChangeStatusStripTextandForecolor(MainBotStatus, "lblCasterStatus", "Joining Channel", ttMain, Color.Orange)
        ConnectBotAccount()
    End Sub

    Private Sub casterClient_OnMessageReceived(ByVal sender As Object, ByVal e As IrcMessageEventArgs) Handles casterClient.MessageReceived
        'Console.WriteLine("BCR " & e.Message.ToString)
        Select Case e.Message.Command
            Case IrcCommand.Unknown
                IRCLogger(e.Message.ToString, 0)
            Case IrcCommand.PrivMsg
                casterClient_OnPrivMsgReceived(e.Message)
            Case IrcCommand.Notice
            Case IrcCommand.Join
            Case IrcCommand.Part
            Case IrcCommand.HostTarget
            Case IrcCommand.ClearChat
            Case IrcCommand.ClearMsg
            Case IrcCommand.UserState
                casterClient_OnUserState(e.Message)
            Case IrcCommand.GlobalUserState
            Case IrcCommand.RPL_353
            Case IrcCommand.RPL_366
            Case IrcCommand.Whisper
            Case IrcCommand.RoomState
            Case IrcCommand.Mode
            Case IrcCommand.UserNotice
            Case IrcCommand.Pong
            Case IrcCommand.Ping
            Case IrcCommand.RPL_001
            Case IrcCommand.RPL_002
            Case IrcCommand.RPL_003
            Case IrcCommand.RPL_004
            Case IrcCommand.RPL_372
            Case IrcCommand.RPL_375
            Case IrcCommand.RPL_376
            Case IrcCommand.Cap
            Case IrcCommand.Nick
                IRCLogger(e.Message.ToString, 2)
            Case IrcCommand.Pass
                IRCLogger(e.Message.ToString, 3)
            Case IrcCommand.Reconnect
                IRCLogger(e.Message.ToString, 4)
            Case IrcCommand.ServerChange
                IRCLogger(e.Message.ToString, 5)
            Case Else
                IRCLogger(e.Message.ToString, 1)
        End Select
    End Sub

    Private Sub casterClient_OnDisconnect() '(sender As Object, ByVal e As EventArgs) Handles casterClient.Disconnected
        Console.WriteLine($"Caster disconnected")
        ChangeStatusStripTextandForecolor(MainBotStatus, "lblCasterStatus", "Disconnected", ttMain, Color.Red)
        'casterClient.SendRaw("QUIT")
        casterClient = Nothing
    End Sub

    Private Sub casterClient_OnUserState(e As IrcMessage) '(ByVal sender As Object, ByVal e As OnChannelStateChangedArgs)
        Console.WriteLine($"Caster onJoinedChannel Triggered")
        ChangeStatusStripTextandForecolor(MainBotStatus, "lblCasterStatus", "Connected", ttMain, Color.LimeGreen)
    End Sub

    Private Sub casterClient_OnPrivMsgReceived(e As IrcMessage)
        'e.Message "Ellelarondelle is now hosting you."
        If e.User = "jtv" Then
            Dim name As String = e.Message.Split(" ")(0)
            Dim v As New Viewer
            v.display_name = name
            'Dim n As New NotificationButton(NotificationButton.NotifyType.host, v, Chan)
            Dim args() As Object = {v, Chan}
            Chan.Notifications.Add(New KeyValuePair(Of Channel.Ircmsgtypes, Object())(Channel.Ircmsgtypes.host, args))
            Chan.IncomingHost.Add(Now, New KeyValuePair(Of Viewer, Integer)(v, 0)) 'Need testing to determine if income host count is supplied
        End If
    End Sub

#End Region

#Region "Bot"
    Private Sub ConnectBotAccount()
        botClient = New TwitchConnection(Chan.vBot.login, Chan.vBot.oauth, ChatEdgeCluster.Aws, 6697, New String(2) {"twitch.tv/tags", "twitch.tv/commands", "twitch.tv/membership"}, 1500, True)
        Threading.Thread.Sleep(350)
        botClient.ConnectAsync()
    End Sub

    Private Sub botClient_onConnected(ByVal sender As Object, ByVal e As IrcConnectedEventArgs) Handles botClient.Connected
        Console.WriteLine($"Bot onConnect Triggered")
        ChangeStatusStripTextandForecolor(MainBotStatus, "lblBotStatus", "Joining Channel", ttMain, Color.Orange)
        botClient.JoinChannel(Chan.vCaster.login)
    End Sub

    Private Sub botClient_onMessageReceived(ByVal sender As Object, ByVal e As IrcMessageEventArgs) Handles botClient.MessageReceived
        'Console.WriteLine("BOT " & e.Message.ToString)
        Select Case e.Message.Command
            Case IrcCommand.Unknown
                IRCLogger(e.Message.ToString, 0)
            Case IrcCommand.PrivMsg
                botClient_OnPrivmsgReceived(e.Message)
            Case IrcCommand.Notice
                botClient_OnNotice(e.Message)
            Case IrcCommand.Join
                botClient_OnUserJoin(e.Message)
            Case IrcCommand.Part
                botClient_OnUserPart(e.Message)
            Case IrcCommand.HostTarget
                botClient_OutgoingHost(e.Message)
            Case IrcCommand.ClearChat
                botClient_OnClearChat(e.Message)
            Case IrcCommand.ClearMsg
                botClient_OnClearChat(e.Message)
            Case IrcCommand.UserState
                botClient_OnUserState(e.Message)
            Case IrcCommand.GlobalUserState
            Case IrcCommand.RPL_353
                botClient_OnCmd353(e.Message)
            Case IrcCommand.RPL_366
            Case IrcCommand.Whisper
                botClient_OnWhisper(e.Message)
            Case IrcCommand.RoomState
                botClient_OnChannelStateChanged(e.Message)
            Case IrcCommand.Mode
                botClient_OnMode(e.Message)
            Case IrcCommand.UserNotice
                botClient_onSub_Raid_Ritual(e.Message)
            Case IrcCommand.Pong
            Case IrcCommand.Ping
            Case IrcCommand.RPL_001
            Case IrcCommand.RPL_002
            Case IrcCommand.RPL_003
            Case IrcCommand.RPL_004
            Case IrcCommand.RPL_372
            Case IrcCommand.RPL_375
            Case IrcCommand.RPL_376
            Case IrcCommand.Cap
            Case IrcCommand.Nick
                IRCLogger(e.Message.ToString, 2)
            Case IrcCommand.Pass
                IRCLogger(e.Message.ToString, 3)
            Case IrcCommand.Reconnect
                IRCLogger(e.Message.ToString, 4)
            Case IrcCommand.ServerChange
                IRCLogger(e.Message.ToString, 5)
            Case Else
                IRCLogger(e.Message.ToString, 1)
        End Select
    End Sub

    Private Sub botClient_onDisconnected() '(ByVal sender As Object, ByVal e As EventArgs) Handles botClient.Disconnected
        Console.WriteLine($"Bot disconnected")
        ChangeStatusStripTextandForecolor(MainBotStatus, "lblBotStatus", "Disconnected", ttMain, Color.Red)
        'botClient.SendRaw("QUIT")
        botClient = Nothing
    End Sub

    Private Sub botClient_OnMode(e As IrcMessage)
        Dim data() As String = e.Channel.Split(" ")
        If Not data.Count = 3 Then Exit Sub
        Dim action As String = data(1)
        Dim user As String = data(2)
        Dim _mod As Boolean
        Select Case action
            Case "+o"
                _mod = True
            Case "-o"
                _mod = False
        End Select
        Dim v As New Viewer
        v.login = user
        Chan.IrcViewerCheck(v, Channel.Ircmsgtypes._mod, _mod)
    End Sub

    Private Sub botClient_OnPrivmsgReceived(e As IrcMessage) '(ByVal sender As Object, ByVal e As OnWhisperCommandReceivedArgs)
        Dim v As Viewer = Chan.FetchViewers(e.User)

        Dim badges() As String = e.Tags.Item("badges").Split(",")
        v.badges.Clear()

        For Each bdg In badges
            If bdg = "" Then Continue For
            Dim data = bdg.Split("/")
            v.badges.Add(data(0), data(1))
        Next
        v.display_name = e.Tags.Item("display-name")
        v.user_id = e.Tags.Item("user-id")
        v.user_type = e.Tags.Item("user-type")

        If e.Tags.ContainsKey("bits") Then
            'bits only msg
            v.bits += CInt(e.Tags.Item("bits"))
            v.Currency += Chan.iCurrency.BitRate * CInt(e.Tags.Item("bits"))
            Chan.IrcViewerCheck(v)
            botClient_OnBits(v, e)
        Else
            'actual user talking  
            v.Currency += Chan.iCurrency.ChatRate
            Chan.IrcViewerCheck(v)
            Chan.ProcessPrivMsg(e.Message, v)
        End If
    End Sub

    Private Sub botClient_onWhisperReceived() '(ByVal sender As Object, ByVal e As OnWhisperReceivedArgs)
        'e.WhisperMessage = WhisperMessage
    End Sub

    Private Sub botClient_OnNotice(e As IrcMessage) '(ByVal sender As Object, ByVal e As OnBeingHostedArgs)
        For Each id In e.Tags
            Select Case id.Value
                Case "already_banned"
                    ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", e.Message, ttMain, Color.LimeGreen)
                Case "already_emote_only_off"
                    ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", e.Message, ttMain, Color.LimeGreen)
                Case "already_emote_only_on"
                    ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", e.Message, ttMain, Color.LimeGreen)
                Case "already_r9k_off"
                    ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", e.Message, ttMain, Color.LimeGreen)
                Case "already_r9k_on"
                    ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", e.Message, ttMain, Color.LimeGreen)
                Case "already_subs_off"
                    ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", e.Message, ttMain, Color.LimeGreen)
                Case "already_subs_on"
                    ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", e.Message, ttMain, Color.LimeGreen)
                Case "bad_host_hosting"
                    ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", e.Message, ttMain, Color.LimeGreen)
                Case "bad_unban_no_ban"
                    ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", e.Message, ttMain, Color.LimeGreen)
                Case "ban_success"
                    ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", e.Message, ttMain, Color.LimeGreen)
                Case "emote_only_off"
                    ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", e.Message, ttMain, Color.LimeGreen)
                    Chan.EmoteOnly = False
                Case "emote_only_on"
                    ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", e.Message, ttMain, Color.LimeGreen)
                    Chan.EmoteOnly = True
                Case "host_off"
                    ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", e.Message, ttMain, Color.LimeGreen)
                    Chan.Hosting = False
                Case "host_on"
                    ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", e.Message, ttMain, Color.LimeGreen)
                    Chan.Hosting = True
                Case "hosts_remaining"
                    ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", e.Message, ttMain, Color.LimeGreen)
                Case "host_target_went_offline"
                    ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", e.Message, ttMain, Color.LimeGreen)
                    Chan.Hosting = False
                Case "msg_channel_suspended"
                    ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", e.Message, ttMain, Color.LimeGreen)
                Case "r9k_off"
                    ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", e.Message, ttMain, Color.LimeGreen)
                    Chan.R9k = False
                Case "r9k_on"
                    ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", e.Message, ttMain, Color.LimeGreen)
                    Chan.R9k = True
                Case "slow_off"
                    ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", e.Message, ttMain, Color.LimeGreen)
                    Chan.SlowMode = False
                Case "slow_on"
                    ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", e.Message, ttMain, Color.LimeGreen)
                    Chan.SlowMode = True
                Case "subs_off"
                    ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", e.Message, ttMain, Color.LimeGreen)
                    Chan.SubOnly = False
                Case "subs_on"
                    ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", e.Message, ttMain, Color.LimeGreen)
                    Chan.SubOnly = True
                Case "timeout_success"
                    ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", e.Message, ttMain, Color.LimeGreen)
                Case "unban_success"
                    ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", e.Message, ttMain, Color.LimeGreen)
                Case "followers_off"
                    ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", e.Message, ttMain, Color.LimeGreen)
                Case "followers_on"
                    ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", e.Message, ttMain, Color.LimeGreen)
                Case "unrecognized_cmd"
                    IRCLogger(e.ToString, 6)
            End Select

        Next

    End Sub

    Private Sub botClient_OnUserJoin(e As IrcMessage) '(ByVal sender As Object, ByVal e As OnRaidNotificationArgs)
        Chan.IrcViewerCheck(e.User, True)
    End Sub

    Private Sub botClient_OnUserPart(e As IrcMessage) '(ByVal sender As Object, ByVal e As OnRaidNotificationArgs)
        Chan.IrcViewerCheck(e.User, False)
    End Sub

    Private Sub botClient_OutgoingHost(e As IrcMessage) 'This is an outgoing host.
        'e.message.message = user count

        Dim data() As String = e.Message.Split(" ")
        Dim hostee As String = data(0)
        Dim count = data(1)
        If Not count = "-" Then
            Chan.OutgoingHost.Add(Now, New KeyValuePair(Of String, Integer)(hostee, count))
        End If
    End Sub

    Private Sub botClient_OnClearChat(e As IrcMessage) '(ByVal sender As Object, ByVal e As OnChannelStateChangedArgs)

    End Sub

    Private Sub botClient_OnClearMsg(e As IrcMessage) '(ByVal sender As Object, ByVal e As OnChannelStateChangedArgs)

    End Sub

    Private Sub botClient_OnUserState(e As IrcMessage) '(ByVal sender As Object, ByVal e As OnChannelStateChangedArgs)
        Console.WriteLine($"Bot onJoinedChannel Triggered")
        ChangeStatusStripTextandForecolor(MainBotStatus, "lblBotStatus", "Connected", ttMain, Color.LimeGreen)
        Chan.vBot._mod = e.Tags.Item("mod")

        If Not bgMain.IsBusy Then
            bgMain.RunWorkerAsync()
            bgMsgs.RunWorkerAsync()
        End If
        ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", "Idle...", ttMain, Color.LimeGreen)
    End Sub

    Private Sub botClient_OnCmd353(e As IrcMessage) '(ByVal sender As Object, ByVal e As OnChannelStateChangedArgs)
        Dim users() As String = e.Message.Split(" ")
        Chan.IrcViewerCheck(users)
    End Sub

    Private Sub botClient_OnWhisper(e As IrcMessage) '(ByVal sender As Object, ByVal e As OnChannelStateChangedArgs)

    End Sub

    Private Sub botClient_onSub_Raid_Ritual(e As IrcMessage) '(ByVal sender As Object, ByVal e As OnNewSubscriberArgs)
        Dim v As Viewer = Chan.FetchViewers(e.Tags.Item("login"))

        Dim badges() As String = e.Tags.Item("badges").Split(",")
        v.badges.Clear()

        For Each bdg In badges
            If bdg = "" Then Continue For
            Dim data = bdg.Split("/")
            v.badges.Add(data(0), data(1))
        Next
        v.display_name = e.Tags.Item("display-name")
        v.user_id = e.Tags.Item("user-id")
        v.user_type = e.Tags.Item("user-type")


        Select Case e.Tags.Item("msg-id")
            Case "bitsbadgetier"
                botClient_OnBitsBadgeTier(v, e)
            Case "giftpaidupgrade"
                botClient_OnGiftPaidUpgrade(v, e)
                v.Currency += Chan.iCurrency.SubGiftRate
            Case "raid"
                botClient_OnRaid(v, e)
                v.Currency += Chan.iCurrency.RaidRate * CInt(e.Tags.Item("msg-param-viewerCount"))
            Case "resub"
                botClient_OnReSub(v, e)
                v.Currency += Chan.iCurrency.SubRate
            Case "ritual"
                botClient_OnRitual(v, e)
            Case "sub"
                botClient_OnSub(v, e)
                v.Currency += Chan.iCurrency.SubRate
            Case "subgift"
                botClient_OnSubGift(v, e)
                v.Currency += Chan.iCurrency.SubGiftRate
            Case "submysterygift"
                botClient_OnSubMysteryGift(v, e)
                If v.login <> "ananonymousgifter" Then v.Currency += (Chan.iCurrency.SubGiftRate * CInt(e.Tags.Item("msg-param-mass-gift-count")))
        End Select

        Chan.IrcViewerCheck(v)

    End Sub

    Private Sub botClient_OnBitsBadgeTier(v As Viewer, e As IrcMessage)
        'Dim n As New NotificationButton(NotificationButton.NotifyType.bitstier, v, Chan, e.Tags.Item("msg-param-threshold"))
        Dim args() As Object = {v, Chan, e.Tags.Item("msg-param-threshold")}
        Chan.Notifications.Add(New KeyValuePair(Of Channel.Ircmsgtypes, Object())(Channel.Ircmsgtypes.bitstier, args))
    End Sub

    Private Sub botClient_OnBits(v As Viewer, e As IrcMessage)
        'Dim n As New NotificationButton(NotificationButton.NotifyType.bits, v, Chan)

        Dim args() As Object = {v, Chan, e.Tags.Item("bits")}
        Chan.Notifications.Add(New KeyValuePair(Of Channel.Ircmsgtypes, Object())(Channel.Ircmsgtypes.bits, args))
    End Sub

    Private Sub botClient_OnGiftPaidUpgrade(v As Viewer, e As IrcMessage)
        'Dim n As New NotificationButton(NotificationButton.NotifyType.giftpaidupgrade, v, Chan)
        Dim args() As Object = {v, Chan}
        Chan.Notifications.Add(New KeyValuePair(Of Channel.Ircmsgtypes, Object())(Channel.Ircmsgtypes.giftrenewal, args))
    End Sub

    Private Sub botClient_OnRaid(v As Viewer, e As IrcMessage)
        'Dim n As New NotificationButton(NotificationButton.NotifyType.raid, v, Chan, e.Tags.Item("msg-param-viewerCount"))
        Dim args() As Object = {v, Chan, e.Tags.Item("msg-param-viewerCount")}
        Chan.Notifications.Add(New KeyValuePair(Of Channel.Ircmsgtypes, Object())(Channel.Ircmsgtypes.raid, args))
    End Sub

    Private Sub botClient_OnReSub(v As Viewer, e As IrcMessage)
        'Dim n As New NotificationButton(NotificationButton.NotifyType.reSub, v, Chan, e.Tags.Item("msg-param-cumulative-months"))
        Dim args() As Object = {v, Chan, e.Tags.Item("msg-param-cumulative-months")}
        Chan.Notifications.Add(New KeyValuePair(Of Channel.Ircmsgtypes, Object())(Channel.Ircmsgtypes.resub, args))
    End Sub

    Private Sub botClient_OnRitual(v As Viewer, e As IrcMessage)
        'Dim n As New NotificationButton(NotificationButton.NotifyType.ritual, v, Chan)
        Dim args() As Object = {v, Chan}
        Chan.Notifications.Add(New KeyValuePair(Of Channel.Ircmsgtypes, Object())(Channel.Ircmsgtypes.ritual, args))
    End Sub

    Private Sub botClient_OnSub(v As Viewer, e As IrcMessage)
        'Dim n As New NotificationButton(NotificationButton.NotifyType.newSub, v, Chan)
        Dim args() As Object = {v, Chan}
        Chan.Notifications.Add(New KeyValuePair(Of Channel.Ircmsgtypes, Object())(Channel.Ircmsgtypes._sub, args))
    End Sub

    Private Sub botClient_OnSubGift(v As Viewer, e As IrcMessage)
        Dim giftedV As New Viewer
        giftedV.login = e.Tags.Item("msg-param-recipient-user-name")
        Chan.IrcViewerCheck(giftedV, Channel.Ircmsgtypes.gift, True)

        'Dim n As New NotificationButton(NotificationButton.NotifyType.subGift, v, Chan, 0, v2)
        Dim args() As Object = {v, Chan, 0, giftedV}
        Chan.Notifications.Add(New KeyValuePair(Of Channel.Ircmsgtypes, Object())(Channel.Ircmsgtypes.gift, args))
    End Sub

    Private Sub botClient_OnSubMysteryGift(v As Viewer, e As IrcMessage)
        Dim totalGifts As String
        If v.login = "ananonymousgifter" Then
            totalGifts = e.Tags.Item("msg-param-mass-gift-count")
        Else
            totalGifts = e.Tags.Item("msg-param-mass-gift-count") & "/" & e.Tags.Item("msg-param-sender-count")
        End If
        'Dim n As New NotificationButton(NotificationButton.NotifyType.communitySub, v, Chan, totalGifts)
        Dim args() As Object = {v, Chan, totalGifts}
        Chan.Notifications.Add(New KeyValuePair(Of Channel.Ircmsgtypes, Object())(Channel.Ircmsgtypes.communitygift, args))
    End Sub

    Private Sub botClient_OnChannelStateChanged(e As IrcMessage) '(ByVal sender As Object, ByVal e As OnChannelStateChangedArgs)
        If e.Tags.Count > 8 Then
            For Each _tag In e.Tags
                Select Case _tag.Key
                    Case "emote-only"
                        Chan.EmoteOnly = _tag.Value
                    Case "followers-only"
                        Chan.FollowerOnly = _tag.Value
                    Case "r9k"
                        Chan.R9k = _tag.Value
                    Case "slow"
                        Chan.SlowMode = _tag.Value
                    Case "subs-only"
                        Chan.SubOnly = _tag.Value
                End Select
            Next
        ElseIf e.Tags.Count = 2 Then
            For Each _tag In e.Tags
                Select Case _tag.Key
                    Case "emote-only"
                        Chan.EmoteOnly = _tag.Value
                    Case "followers-only"
                        Chan.FollowerOnly = _tag.Value
                    Case "r9k"
                        Chan.R9k = _tag.Value
                    Case "slow"
                        Chan.SlowMode = _tag.Value
                    Case "subs-only"
                        Chan.SubOnly = _tag.Value
                End Select
            Next
        End If
    End Sub

#End Region

#Region "Sub Collection"

    Private Sub SilentOauthCheck()
        Chan._api.OauthCheck(Chan.vCaster, Chan.vCaster.oauth)
        Threading.Thread.Sleep(1000)
        Chan._api.OauthCheck(Chan.vBot, Chan.vBot.oauth)
    End Sub

    Private Sub GlobalShutdown()
        If Not IsNothing(botClient) Then
            'If botClient.Then Then
            'botClient.PartChannel(vCaster.login)
            'botClient.SendRaw("QUIT")
            botClient_onDisconnected()
            'End If
        End If
        If Not IsNothing(casterClient) Then
            'If casterClient.IsConnected Then
            'casterClient.PartChannel(vCaster.login)
            'casterClient.SendRaw("QUIT")
            casterClient_OnDisconnect()
            'End If
        End If
        ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", "Closing all threads...", ttMain, Color.Orange)
        bgMain.CancelAsync()
        Do While bgMain.IsBusy
            Application.DoEvents()
            Threading.Thread.Sleep(100)
        Loop
        Chan.ProcessViewers()
        Chan.OnlineViewers.Clear()
        Chan.SaveSettings()
        ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", "Disconnected", ttMain, Color.Red)
    End Sub

    Private Sub IRCLogger(msg As String, type As Int16)
        Dim sw As StreamWriter
        Select Case type
            Case 0
                sw = New StreamWriter("cmdUnknown.txt", True)
            Case 1
                sw = New StreamWriter("cmdNotFound.txt", True)
            Case 2
                sw = New StreamWriter("nick.txt", True)
            Case 3
                sw = New StreamWriter("pass.txt", True)
            Case 4
                sw = New StreamWriter("reconnect.txt", True)
            Case 5
                sw = New StreamWriter("serverChange.txt", True)
            Case 6
                sw = New StreamWriter("noticeUnknown.txt", True)
            Case Else
                sw = Nothing
        End Select
        If Not IsNothing(sw) Then
            sw.WriteLine(msg.ToString)
            sw.Close()
        End If
    End Sub

#End Region

    Private Sub bgMain_DoWork(sender As Object, e As ComponentModel.DoWorkEventArgs) Handles bgMain.DoWork
        Do While bgMain.CancellationPending = False

            'Live Check
            If bgMain.CancellationPending = False Then
                Chan._api.LiveCheck(Chan.vCaster)
                ChangeText(lblTitle, Chan.vCaster.title)
                ChangeText(lblViewers, Chan.vCaster.viewer_count)
                ChangeText(lblGame, Chan.vCaster.game_name)
                If Not (Chan.vCaster.started_at.Year = 1) Then
                    Dim t = "00 Hr(s) 00 Min(s)"
                    Dim _uptime As TimeSpan = Now.Subtract(Chan.vCaster.started_at)
                    t = If(_uptime.Days > 0, _uptime.Days & " Day(s) ", "") & If(_uptime.Hours > 0, _uptime.Hours & " Hr(s) ", "") & If(_uptime.Days > 0, "", _uptime.Minutes & " Min(s)")
                    If t <> lblUptime.Text Then ChangeText(lblUptime, t)
                    Chan.Uptime = t
                Else
                    ChangeText(lblUptime, "00 Hr(s) 00 Min(s)")
                End If
            End If

            'Game Update
            If bgMain.CancellationPending = False And Chan.vCaster.Live = True Then
                Chan._api.GameUpdate(Chan.vCaster)
                ChangeText(lblGame, Chan.vCaster.game_name)
            End If

            'Chatters list
            If bgMain.CancellationPending = False Then
                Dim result = Chan._api.GetChatters(Chan)
                If Not IsNothing(result) Then Chan.ProcessChatterData(result)
            End If

            'Unknown Viewer Check
            If bgMain.CancellationPending = False Then
                If Chan.UnknownVs.Count > 0 Then Chan._api.UpdateUnknownVs(Chan)
            End If

            If bgMain.CancellationPending = False Then
                If Chan.OnlineViewers.Count > 0 Then Chan.ProcessViewers()
            End If

            'Process HoldList for Parting viewers
            If bgMain.CancellationPending = False Then
                If Chan.HoldList.Count > 0 Then Chan.ProcessHoldList()
            End If

            'Follower Check
            If bgMain.CancellationPending = False Then
                If Chan.FollowerCheck = True Then Chan._api.FollowerCheck(Chan)
            End If

            'Notification Triggering
            If bgMain.CancellationPending = False Then
                For Each follow In Chan.last100Follows.ToList
                    Dim args() As Object = {follow.Value, Chan}
                    Chan.Notifications.Add(New KeyValuePair(Of Channel.Ircmsgtypes, Object())(Channel.Ircmsgtypes.follower, args))
                    Chan.last100Follows.Remove(follow.Key)
                Next
                For Each item In Chan.Notifications.ToList
                    Dim n As New NotificationButton(item.Key, item.Value)
                    Notification(flpAlerts, n)
                    Chan.Notifications.Remove(item)
                Next
            End If

            'Interface Updating
            ChangeText(lblNotificationCount, flpAlerts.Controls.Count)
            ChangeText(lblChatters, Chan.OnlineCount)

        Loop
        e.Cancel = True

    End Sub

    Private Sub bgFullLoad_DoWork(sender As Object, e As ComponentModel.DoWorkEventArgs) Handles bgFullLoad.DoWork
        Dim foundviewers As New Dictionary(Of String, Viewer)


        '================Loading all followers===================
        '============Add to dict(id,(login,date)=================
        '========================================================
        If Chan._sql.GetKnownCountIfColumnTrue("Follower") = 0 Then
            'ask if we should poll them all.
            Dim fResult = MsgBox("Would you like to update all of your followers now?", MsgBoxStyle.YesNo, "Load Followers")
            'Polling all Followers
            If fResult = MsgBoxResult.Yes Then
                'Make sure users has follows to get from API
                Chan.totalFollowers = Chan._api.GetFollowerCount(Chan.vCaster)

                If Not Chan.totalFollowers = 0 Then
                    Dim mins As Integer
                    Dim pages As Integer
                    Dim percentComplete As Decimal = 0
                    Dim page As Integer = -1
                    Dim cursor As String = " "
                    Dim dict As New Dictionary(Of String, KeyValuePair(Of String, Date))
                    Dim root As Newtonsoft.Json.Linq.JToken
                    'Determine how many minutes this will take.
                    mins = Math.Ceiling((((Chan.totalFollowers / 100) * 1.5) / 60) * 2)
                    MsgBox("You have " & Chan.totalFollowers.ToString & " followers. This will take about " & mins.ToString & " minute(s).")
                    ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", "Loading all followers, may take " & mins & " minute(s).", ttMain, Color.LimeGreen)
                    'Get total pages of followers
                    pages = Math.Ceiling(Chan.totalFollowers / 100)
                    'Download first follower page to get cursor
                    root = Chan._api.LoadAllFollowers(Chan, cursor)
                    'As long as we have a cursor, loop through all pages.
                    Do While Not cursor = Nothing
                        root = Chan._api.LoadAllFollowers(Chan, cursor)
                        'Setting cursor
                        If IsNothing(root("pagination")("cursor")) Then
                            cursor = Nothing
                        Else
                            cursor = root("pagination")("cursor")
                        End If
                        'Adding page data to dictionary of results
                        For Each item As Newtonsoft.Json.Linq.JToken In root("data")
                            Dim data As New KeyValuePair(Of String, Date)(item("from_name"), Convert.ToDateTime(item("followed_at")).ToLocalTime)
                            If Not dict.ContainsKey(item("from_id")) Then dict.Add(item("from_id"), data)
                        Next
                        'Reporting progress
                        page += 1
                        Dim percentage As Integer = Math.Ceiling((page / pages) * 100)
                        bgFullLoad.ReportProgress(percentage, "Loading all follows - ")
                    Loop

                    '========================================================
                    '====================Lookup dicts========================
                    '================Move to found viewers===================
                    page = -1
                    Dim sb As New StringBuilder
                    Dim delimiter As String = ""
                    'Cycle through API found followers list
                    Dim deadweight As New List(Of String)
                    Do While dict.Count <> 0
                        'Build a string of followers to update via API.
                        sb.Clear()
                        delimiter = ""
                        For Each i In dict.ToList.Take(100)
                            sb.Append(delimiter)
                            sb.Append(i.Key)
                            delimiter = "&id="
                            deadweight.Add(i.Key)
                        Next
                        'Poll for unknown followers
                        root = Chan._api.LookupByID(Chan, sb.ToString)
                        'As long as results are not empty, procress data.
                        If Not (root("data").Count = 0) Then
                            For Each item As Newtonsoft.Json.Linq.JToken In root("data")
                                Dim v As New Viewer
                                'Cast found follower into viewer
                                v.user_id = item("id")
                                v.login = item("login")
                                v.display_name = item("display_name")
                                v.type = item("type")
                                Select Case v.type
                                    Case "staff"
                                        v.staff = True
                                    Case "admin"
                                        v.admin = True
                                    Case "global_mod"
                                        v.global_mod = True
                                End Select
                                v.broadcaster_type = item("broadcaster_type")
                                v.description = item("description")
                                v.profile_image_url = item("profile_image_url")
                                v.offline_image_url = item("offline_image_url")
                                v.view_count = item("view_count")
                                v.follower = True
                                v.followed_at = dict.Item(v.user_id).Value
                                'Load viewer into dictionary
                                foundviewers.Add(v.login, v)
                                dict.Remove(v.user_id)
                                deadweight.Remove(v.user_id)
                            Next
                        End If
                        'shed deadweight if not found in API check, probably banned.
                        For Each i In deadweight
                            dict.Remove(i)
                        Next
                        deadweight.Clear()
                        'Reporting progress
                        page += 1
                        Dim percentage As Integer = Math.Ceiling((page / pages) * 100)
                        bgFullLoad.ReportProgress(percentage, "Creating follower accounts - ")
                    Loop
                End If
                Chan._sql.ResetColumn("Follower")
            End If
        Else

            '========================================================
            '==================Update Followers=====================
            '========================================================
            Chan.totalFollowers = Chan._api.GetFollowerCount(Chan.vCaster)

            If Not Chan.totalFollowers = 0 Then
                Dim cursor As String = " "
                Dim dict As New Dictionary(Of String, KeyValuePair(Of String, Date))
                Dim root As Newtonsoft.Json.Linq.JToken
                ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", "Updating new followers...", ttMain, Color.LimeGreen)
                'Download first follower page to get cursor
                root = Chan._api.LoadAllFollowers(Chan, cursor)
                'As long as we have a cursor, loop through all pages.
                Dim _continue As Boolean = True
                Do While _continue = True
                    root = Chan._api.LoadAllFollowers(Chan, cursor)
                    'Setting cursor
                    If IsNothing(root("pagination")("cursor")) Then
                        cursor = Nothing
                    Else
                        cursor = root("pagination")("cursor")
                    End If
                    'Adding page data to dictionary of results
                    For Each item As Newtonsoft.Json.Linq.JToken In root("data")
                        If Chan.existingLogins.ContainsValue(item("from_id")) Then
                            If Chan._sql.ReturnBoolean("SELECT Follower FROM Accounts WHERE UserID = " & item("from_id").ToString) = False Then
                                Dim data As New KeyValuePair(Of String, Date)(item("from_name"), Convert.ToDateTime(item("followed_at")).ToLocalTime)
                                If Not dict.ContainsKey(item("from_id")) Then dict.Add(item("from_id"), data)
                            Else
                                _continue = False
                            End If
                        Else
                            Dim data As New KeyValuePair(Of String, Date)(item("from_name"), Convert.ToDateTime(item("followed_at")).ToLocalTime)
                            If Not dict.ContainsKey(item("from_id")) Then dict.Add(item("from_id"), data)
                        End If
                    Next
                Loop

                '========================================================
                '====================Lookup dicts========================
                '================Move to found viewers===================
                Dim sb As New StringBuilder
                Dim delimiter As String = ""
                'Cycle through API found followers list
                Dim deadweight As New List(Of String)
                Do While dict.Count <> 0
                    'Build a string of followers to update via API.
                    sb.Clear()
                    delimiter = ""
                    For Each i In dict.ToList.Take(100)
                        sb.Append(delimiter)
                        sb.Append(i.Key)
                        delimiter = "&id="
                        deadweight.Add(i.Key)
                    Next
                    'Poll for unknown followers
                    root = Chan._api.LookupByID(Chan, sb.ToString)
                    'As long as results are not empty, procress data.
                    If Not (root("data").Count = 0) Then
                        For Each item As Newtonsoft.Json.Linq.JToken In root("data")
                            If Chan.existingLogins.ContainsKey(item("login")) Then
                                Dim v As Viewer = Chan._sql.LoadViewer(item("login"))
                                v.follower = True
                                v.followed_at = dict.Item(v.user_id).Value
                                foundviewers.Add(v.login, v)
                                dict.Remove(v.user_id)
                                deadweight.Remove(v.user_id)
                            Else
                                Dim v As New Viewer
                                'Cast found follower into viewer
                                v.user_id = item("id")
                                v.login = item("login")
                                v.display_name = item("display_name")
                                v.type = item("type")
                                Select Case v.type
                                    Case "staff"
                                        v.staff = True
                                    Case "admin"
                                        v.admin = True
                                    Case "global_mod"
                                        v.global_mod = True
                                End Select
                                v.broadcaster_type = item("broadcaster_type")
                                v.description = item("description")
                                v.profile_image_url = item("profile_image_url")
                                v.offline_image_url = item("offline_image_url")
                                v.view_count = item("view_count")
                                v.follower = True
                                v.followed_at = dict.Item(v.user_id).Value
                                'Load viewer into dictionary
                                foundviewers.Add(v.login, v)
                                dict.Remove(v.user_id)
                                deadweight.Remove(v.user_id)
                            End If

                        Next
                    End If
                    'shed deadweight if not found in API check, probably banned.
                    For Each i In deadweight
                        dict.Remove(i)
                    Next
                    deadweight.Clear()
                Loop
            End If

        End If


        '========================================================
        '====================Update Subs======================
        '========================================================
        If Chan.vCaster.broadcaster_type <> "" Then
            Dim sResult = MsgBox("Would you like to update your Subscribers now?", MsgBoxStyle.YesNo, "Load Subscribers")
            'Polling all Subscribers
            If sResult = MsgBoxResult.Yes Then
                Dim pages As Integer
                Dim percentComplete As Decimal = 0
                Dim page As Integer = 0
                Dim cursor As String = " "
                Dim dict As New List(Of String)
                Dim root As Newtonsoft.Json.Linq.JToken

                ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", "Loading all subscribers. Time unknown.", ttMain, Color.LimeGreen)

                'Download first follower page to get cursor
                root = Chan._api.LoadAllSubscribers(Chan, cursor)
                'As long as we have a cursor, loop through all pages.
                Do While Not root("data").Count = 0
                    root = Chan._api.LoadAllSubscribers(Chan, cursor)
                    'Setting cursor
                    If IsNothing(root("pagination")("cursor")) Then
                        cursor = Nothing
                    Else
                        cursor = root("pagination")("cursor")
                    End If
                    'Adding page data to dictionary of results
                    For Each item As Newtonsoft.Json.Linq.JToken In root("data")
                        If Chan.existingLogins.ContainsValue(item("user_id")) Then
                            If Chan._sql.ReturnBoolean("SELECT Subscriber FROM Accounts WHERE UserID = " & item("user_id").ToString) = False Then
                                If Not dict.Contains(item("user_id")) Then dict.Add(item("user_id"))
                            End If
                        Else
                            If Not dict.Contains(item("user_id")) Then dict.Add(item("user_id"))
                        End If
                    Next
                Loop

                '========================================================
                '===================Lookup found subs=====================
                '========================================================
                page = 0
                Dim sb As New StringBuilder
                Dim delimiter As String = ""
                Dim deadweight As New List(Of String)
                pages = Math.Ceiling(dict.Count / 100)
                'Cycle through API found subs list
                Do While dict.Count <> 0
                    'Build a string of subs to update via API.
                    For Each i In dict.ToList.Take(100)
                        sb.Append(delimiter)
                        sb.Append(i)
                        delimiter = "&id="
                        deadweight.Add(i)
                    Next
                    'Poll for unknown subs
                    root = Chan._api.LookupByID(Chan, sb.ToString)
                    'As long as results are not empty, procress data.
                    If Not (root("data").Count = 0) Then
                        For Each item As Newtonsoft.Json.Linq.JToken In root("data")
                            If Chan.existingLogins.ContainsKey(item("login")) Then
                                Dim v As Viewer = Chan._sql.LoadViewer(item("login"))
                                v.subscriber = True
                                dict.Remove(v.user_id)
                                deadweight.Remove(v.user_id)
                                'Load viewer into dictionary
                                If foundviewers.ContainsKey(v.login) Then
                                    foundviewers.Item(v.login).subscriber = True
                                Else
                                    foundviewers.Add(v.login, v)
                                End If
                            Else
                                Dim v As New Viewer
                                'Cast found sub into viewer
                                v.user_id = item("id")
                                v.login = item("login")
                                v.display_name = item("display_name")
                                v.type = item("type")
                                Select Case v.type
                                    Case "staff"
                                        v.staff = True
                                    Case "admin"
                                        v.admin = True
                                    Case "global_mod"
                                        v.global_mod = True
                                End Select
                                v.broadcaster_type = item("broadcaster_type")
                                v.description = item("description")
                                v.profile_image_url = item("profile_image_url")
                                v.offline_image_url = item("offline_image_url")
                                v.view_count = item("view_count")
                                v.subscriber = True
                                dict.Remove(v.user_id)
                                deadweight.Remove(v.user_id)
                                'Load viewer into dictionary
                                If foundviewers.ContainsKey(v.login) Then
                                    foundviewers.Item(v.login).subscriber = True
                                Else
                                    foundviewers.Add(v.login, v)
                                End If
                            End If
                        Next
                    End If
                    'shed deadweight if not found in API check, probably banned.
                    For Each i In deadweight
                        dict.Remove(i)
                    Next
                    deadweight.Clear()
                    'Reporting progress
                    page += 1
                    Dim percentage As Integer = Math.Ceiling((page / pages) * 100)
                    bgFullLoad.ReportProgress(percentage, "Creating subscriber accounts - ")
                Loop
                Chan._sql.ResetColumn("Subscriber")
            End If
        End If

        Chan._sql.SaveAccounts(foundviewers)
        Chan.PopulateKnownViewers()
    End Sub

    Private Sub bgSub_FollowCheck_ProgresssChanged(sender As Object, e As ComponentModel.ProgressChangedEventArgs) Handles bgFullLoad.ProgressChanged
        ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", e.UserState & e.ProgressPercentage & "% done...", ttMain, Color.LimeGreen)
    End Sub

    Private Sub bgSub_FollowCheck_RunWorkerCompleted(sender As Object, e As ComponentModel.RunWorkerCompletedEventArgs) Handles bgFullLoad.RunWorkerCompleted
        ChangeStatusStripTextandForecolor(MainSystemStatus, "lblSystemStatus", "Connecting to IRC...", ttMain, Color.LimeGreen)
        ConnectCasterAccount()
    End Sub

    Private Sub bgMsgs_DoWork(sender As Object, e As ComponentModel.DoWorkEventArgs) Handles bgMsgs.DoWork
        Do While bgMain.CancellationPending = False
            'Outgoing Message Queue
            If bgMain.CancellationPending = False Then
                If Not Chan.OutgoingMsgQueue.IsEmpty Then
                    Dim limit As Decimal = 0
                    If Chan.vBot._mod = True Then
                        limit = 301
                    Else
                        limit = 1501
                    End If
                    For Each msg In Chan.OutgoingMsgQueue.ToList
                        botClient.SendMessage("#" & Chan.vCaster.login, msg)
                        Chan.OutgoingMsgQueue.TryDequeue(msg)
                        Threading.Thread.Sleep(limit)
                    Next
                End If
            Else
                bgMsgs.CancelAsync()
            End If
            Threading.Thread.Sleep(1000)
        Loop
        e.Cancel = True
    End Sub

    Private Sub mnuCurrencyRates_Click_1(sender As Object, e As EventArgs) Handles mnuCurrencyRates.Click


        Chan.OpenCurrencyRates()

    End Sub
End Class
