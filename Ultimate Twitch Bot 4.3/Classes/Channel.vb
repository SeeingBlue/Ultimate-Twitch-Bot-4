Imports System.Collections.Concurrent

Public Class Channel
    Public OnlineViewers As New Dictionary(Of String, Viewer)
    Public existingLogins As New Dictionary(Of String, Integer)
    Public existingIDs As New Dictionary(Of Integer, String)
    Public vCaster As New Viewer
    Public vBot As New Viewer
    Public Property OnlineCount As Integer
    Public _api As New API
    Public _frmAccounts As frmOmlineAccounts
    Public _frmTwitch As frmTwitch
    Public _devDash As devDash
    Public _frmStream As frmStream
    Public _frmCurrency As frmCurrency
    Public _frmCommands As frmCommands
    Public UTBSettings As String = FileIO.SpecialDirectories.MyDocuments & "\Ultimate Twitch Bot 4\"
    Public UTBTxtDir As String = FileIO.SpecialDirectories.MyDocuments & "\Ultimate Twitch Bot 4\text\"
    Public _sql As New SQL(Me)
    Public HoldList As New Dictionary(Of String, Date)
    Public Property OutgoingHost As New Dictionary(Of Date, KeyValuePair(Of String, Integer))
    Public Property IncomingHost As New Dictionary(Of Date, KeyValuePair(Of Viewer, Integer))
    Public Property totalFollowers As Integer = 0
    Public Property totalSubscribers As Integer = 0
    Public Property last100Follows As New Dictionary(Of String, Viewer)
    Public Notifications As New List(Of KeyValuePair(Of Ircmsgtypes, Object()))
    Public NotifyColors As New Dictionary(Of Ircmsgtypes, Color)
    Public NotifyToggle As New Dictionary(Of Ircmsgtypes, Boolean)
    Public UnknownVs As New ConcurrentDictionary(Of String, KeyValuePair(Of Viewer, Boolean))
    Public FollowerCheck As Boolean = True
    Public Property SubOnly As Boolean
    Public Property R9k As Boolean
    Public Property EmoteOnly As Boolean
    Public Property FollowerOnly As Integer
    Public Property SlowMode As Boolean
    Public Property Hosting As Boolean
    Public Property iCurrency As New Currency("Point", 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0)
    Public Property Commands As New ConcurrentDictionary(Of String, Command)
    Public Property Variables As New ConcurrentDictionary(Of String, String)
    Public Property Groups As New ConcurrentDictionary(Of String, Group)
    Public Property OutgoingMsgQueue As New ConcurrentQueue(Of String)
    Public Property lastViewerProcess As Date = Now
    Public Property Uptime As String

    Public Enum Ircmsgtypes
        follower
        host
        _sub
        resub
        gift
        donation
        ritual
        raid
        communitygift
        bits
        bitstier
        giftrenewal
        _mod
    End Enum

    'Used for user joining/parting
    Public Sub IrcViewerCheck(ByRef login As String, joining As Boolean)
        If joining = True Then
            If OnlineViewers.ContainsKey(login) Then
                'user is already online, do nothing
            ElseIf existingLogins.ContainsKey(login) Then
                'known user joining, currently offline.
                'SQL poll for user, cast into viewer, put online.
                Dim v As Viewer = _sql.LoadViewer(login)
                v.foundfrom = "existingJoin/Part"
                PutViewerOnline(v)
            Else
                'unknown user joining, add to unknown list of API poll, then put online.
                Dim v As New Viewer
                v.login = login
                v.Online = True
                v.foundfrom = "newJoin/part"
                PutViewerOnline(v)
                UnknownVs.TryAdd(v.login, New KeyValuePair(Of Viewer, Boolean)(v, True))
            End If
        Else 'User is parting
            If OnlineViewers.ContainsKey(login) Then
                If Not HoldList.ContainsKey(login) Then HoldList.Add(login, Now)
            ElseIf existingLogins.ContainsKey(login) Then
                'Known user offline, but found parting.
                'Just ignore.
            Else
                'Unknown viewer found parting. Add to unknown list, put offline.
                Dim v As New Viewer
                v.login = login
                v.Online = False
                UnknownVs.TryAdd(v.login, New KeyValuePair(Of Viewer, Boolean)(v, False))
            End If
        End If

    End Sub

    'Users joining via 353/chatters
    Public Sub IrcViewerCheck(ByRef users() As String)
        Dim existViewers As New List(Of String)
        For Each user In users
            If OnlineViewers.ContainsKey(user) Then
                'user is already online, do nothing
            ElseIf existingLogins.ContainsKey(user) Then
                'known user joining, currently offline.
                'SQL poll for user, cast into viewer, put online.
                existViewers.Add(user)
            Else
                'unknown user joining, add to unknown list of API poll, then put online.
                Dim v As New Viewer
                v.login = user
                v.Online = True
                v.foundfrom = "new353/Chatter"
                UnknownVs.TryAdd(v.login, New KeyValuePair(Of Viewer, Boolean)(v, True))
                'PutViewerOnline(v)
            End If
        Next
        For Each v As Viewer In _sql.LoadViewers(existViewers)
            v.foundfrom = "existing353/Chatter"
            PutViewerOnline(v)
        Next
    End Sub

    'Mod update
    Public Sub IrcViewerCheck(ByRef v As Viewer, arg1 As Ircmsgtypes, arg2 As Boolean)
        Select Case arg1
            Case Ircmsgtypes._mod
                If OnlineViewers.ContainsKey(v.login) Then
                    OnlineViewers.Item(v.login)._mod = arg2
                ElseIf existingLogins.ContainsKey(v.login) Then
                    'use user in cold storage with mod status.
                Else
                    'add to user update list
                    v._mod = arg2
                    UnknownVs.TryAdd(v.login, New KeyValuePair(Of Viewer, Boolean)(v, False))
                End If
            Case Ircmsgtypes.gift
                If OnlineViewers.ContainsKey(v.login) Then
                    OnlineViewers.Item(v.login).subscriber = arg2
                ElseIf existingLogins.ContainsKey(v.login) Then
                    'use user in cold storage with sub status.
                Else
                    'add to user update list
                    v.subscriber = arg2
                    UnknownVs.TryAdd(v.login, New KeyValuePair(Of Viewer, Boolean)(v, False))
                End If
        End Select
    End Sub

    'Badge only update
    Public Sub IrcViewerCheck(ByRef v As Viewer) ', _badges As Dictionary(Of String, Integer))
        BadgeUpdate(v)
        If OnlineViewers.ContainsKey(v.login) Then
            OnlineViewers.Item(v.login) = v 'See if v already update automatically first through reference.
        ElseIf existingLogins.ContainsKey(v.login) Then
            _sql.SaveAccount(v)
        End If
    End Sub

    Public Function FetchViewers(login As String) As Viewer
        If OnlineViewers.ContainsKey(login) Then
            Return OnlineViewers.Item(login)
        ElseIf existingLogins.ContainsKey(login) Then
            Return _sql.LoadViewer(login)
        Else
            Dim v As New Viewer
            v.login = login
            If Not v.login = "ananonymousgifter" Then UnknownVs.TryAdd(v.login, New KeyValuePair(Of Viewer, Boolean)(v, False))
            Return v
        End If
    End Function

    Public Function FetchViewers(v As Viewer) As Viewer
        If OnlineViewers.ContainsKey(v.login) Then
            Return OnlineViewers.Item(v.login)
        ElseIf existingLogins.ContainsKey(v.login) Then
            Return _sql.LoadViewer(v.login)
        Else
            UnknownVs.TryAdd(v.login, New KeyValuePair(Of Viewer, Boolean)(v, False))
            Return v
        End If
    End Function

    Public Function CheckIfViewerExist(login As String) As Boolean
        If OnlineViewers.ContainsKey(login) Then
            Return True
        ElseIf existingLogins.ContainsKey(login) Then
            Return True
        Else
            Return False
        End If
    End Function

    'Public Function ChatterViewerCheck(ByRef v As Viewer)
    '    If OnlineViewers.ContainsKey(v.login) Then 'bylogin had the data
    '        Dim _v As Viewer = OnlineViewers.Item(v.login)
    '        _v.vip = v.vip
    '        _v._mod = v._mod
    '        _v.staff = v.staff
    '        _v.admin = v.admin
    '        _v.global_mod = v.global_mod
    '        v = _v
    '    Else
    '        'add to user update list
    '        If Not UnknownVs.ContainsKey(v.login) Then
    '            UnknownVs.Add(v.login, New KeyValuePair(Of Viewer, Boolean)(v, ))
    '        End If
    '    End If
    '    Return v
    'End Function

    Public Sub PutViewersOffline(ByRef dict As Dictionary(Of String, Viewer))
        For Each v In dict.Values
            If OnlineViewers.ContainsKey(v.login) Then
                OnlineViewers.Remove(v.login)
            End If
        Next
        _sql.SaveAccounts(dict)
    End Sub

    Public Sub PutViewerOnline(ByRef v As Viewer)
        If Not OnlineViewers.ContainsKey(v.login) Then
            OnlineViewers.Add(v.login, v)
        End If
    End Sub

    Public Function GetViewer(user As String) As Viewer
        If OnlineViewers.ContainsKey(user) Then
            Return OnlineViewers.Item(user)
        Else
            Return _sql.LoadViewer(user)
        End If
    End Function

    Public Sub BadgeUpdate(ByRef v As Viewer)
        v.subscriber = 0
        v._mod = 0
        v.turbo = 0
        v.admin = 0
        v.global_mod = 0
        v.staff = 0
        v.prime = 0
        v.vip = 0
        For Each bdg In v.badges
            Select Case bdg.Key
                Case "admin"
                    v.admin = True
                Case "bits"
                    v.bits = bdg.Value
                Case "broadcaster"
                Case "global_mod"
                    v.global_mod = True
                Case "moderator"
                    v._mod = True
                Case "subscriber"
                    v.subscriber = True
                Case "staff"
                    v.staff = True
                Case "turbo"
                    v.turbo = True
                Case "premium"
                    v.prime = True
                Case "vip"
                    v.vip = True
            End Select
        Next
    End Sub

    Public Sub OpenTwitchAccounts()
        If IsNothing(_frmTwitch) OrElse _frmTwitch.IsDisposed Then
            _frmTwitch = New frmTwitch(Me)
            _frmTwitch.Show()
        Else
            _frmTwitch.Show()
        End If
        _frmTwitch.Focus()
    End Sub

    Public Sub OpenDevDash()
        If IsNothing(_devDash) OrElse _devDash.IsDisposed Then
            _devDash = New devDash(Me)
            _devDash.Show()
        Else
            _devDash.Show()
        End If
        _devDash.Focus()
    End Sub

    Public Sub OpenViewerAccounts()
        If IsNothing(_frmAccounts) Then
            _frmAccounts = New frmOmlineAccounts(Me)
        ElseIf _frmAccounts.IsDisposed Then
            _frmAccounts = New frmOmlineAccounts(Me)
        End If
        _frmAccounts.Show()
        _frmAccounts.Focus()
    End Sub

    Public Sub OpenCurrencyRates()
        If IsNothing(_frmCurrency) Then
            _frmCurrency = New frmCurrency(Me)
        ElseIf _frmCurrency.IsDisposed Then
            _frmCurrency = New frmCurrency(Me)
        End If
        _frmCurrency.Show()
        _frmCurrency.Focus()
    End Sub

    Public Sub OpenCommands()
        If IsNothing(_frmCommands) Then
            _frmCommands = New frmCommands(Me)
        ElseIf _frmCommands.IsDisposed Then
            _frmCommands = New frmCommands(Me)
        End If
        _frmCommands.Show()
        _frmCommands.Focus()
    End Sub

    Public Sub OpenStream()
        If IsNothing(_frmStream) Then
            _frmStream = New frmStream(Me)
        ElseIf _frmStream.IsDisposed Then
            _frmStream = New frmStream(Me)
        End If
        _frmStream.Show()
        _frmStream.Focus()
    End Sub

    Public Sub LaunchFirstTime()
        IO.Directory.CreateDirectory(UTBSettings)
        _sql.CreateAccountsDB()
        _sql.CreateSettingsDB()
        WriteBotConfig()
        IO.Directory.CreateDirectory(UTBTxtDir)
    End Sub

    Public Sub LoadAll()
        If IO.File.Exists(UTBSettings & "config.ini") Then
            LoadBotConfig()
        Else
            WriteBotConfig()
        End If
        If IO.File.Exists(UTBSettings & "accounts.db") Then
            PopulateKnownViewers()
        Else
            _sql.CreateAccountsDB()
        End If
        If IO.File.Exists(UTBSettings & "settings.db") Then
            _sql.LoadSettingsDB()
        Else
            _sql.CreateSettingsDB()
            _sql.LoadSettingsDB()
        End If
    End Sub

    Public Sub WriteBotConfig()
        Using w As New IO.StreamWriter(UTBSettings & "config.ini", False)
            w.WriteLine("BotOauth=" & vBot.oauth)
            w.WriteLine("CasterOauth=" & vCaster.oauth)
            For Each dict In NotifyColors
                w.WriteLine(dict.Key & "Color=" & dict.Value.ToArgb)
            Next
            For Each dict In NotifyToggle
                w.WriteLine(dict.Key & "Toggle=" & dict.Value)
            Next
            w.WriteLine("0Check=" & FollowerCheck)
        End Using
    End Sub

    Public Sub LoadBotConfig()
        If IO.File.Exists(UTBSettings & "config.ini") Then
            Dim line
            Using r As New IO.StreamReader(UTBSettings & "config.ini") 'Load bot config
                Do While r.Peek() <> -1 'Read file until end.
                    line = r.ReadLine
                    Select Case Split(line, "=", 2)(0) 'split line
                        Case "BotOauth"
                            vBot.oauth = Split(line, "=", 2)(1)
                        Case "CasterOauth"
                            vCaster.oauth = Split(line, "=", 2)(1)
                        Case "0Color"
                            NotifyColors.Add(0, Color.FromArgb(Split(line, "=", 2)(1)))
                        Case "1Color"
                            NotifyColors.Add(1, Color.FromArgb(Split(line, "=", 2)(1)))
                        Case "2Color"
                            NotifyColors.Add(2, Color.FromArgb(Split(line, "=", 2)(1)))
                        Case "3Color"
                            NotifyColors.Add(3, Color.FromArgb(Split(line, "=", 2)(1)))
                        Case "4Color"
                            NotifyColors.Add(4, Color.FromArgb(Split(line, "=", 2)(1)))
                        Case "5Color"
                            NotifyColors.Add(5, Color.FromArgb(Split(line, "=", 2)(1)))
                        Case "6Color"
                            NotifyColors.Add(6, Color.FromArgb(Split(line, "=", 2)(1)))
                        Case "7Color"
                            NotifyColors.Add(7, Color.FromArgb(Split(line, "=", 2)(1)))
                        Case "8Color"
                            NotifyColors.Add(8, Color.FromArgb(Split(line, "=", 2)(1)))
                        Case "9Color"
                            NotifyColors.Add(9, Color.FromArgb(Split(line, "=", 2)(1)))
                        Case "10Color"
                            NotifyColors.Add(10, Color.FromArgb(Split(line, "=", 2)(1)))
                        Case "11Color"
                            NotifyColors.Add(11, Color.FromArgb(Split(line, "=", 2)(1)))
                        Case "0Toggle"
                            NotifyToggle.Add(0, Split(line, "=", 2)(1))
                        Case "1Toggle"
                            NotifyToggle.Add(1, Split(line, "=", 2)(1))
                        Case "2Toggle"
                            NotifyToggle.Add(2, Split(line, "=", 2)(1))
                        Case "3Toggle"
                            NotifyToggle.Add(3, Split(line, "=", 2)(1))
                        Case "4Toggle"
                            NotifyToggle.Add(4, Split(line, "=", 2)(1))
                        Case "5Toggle"
                            NotifyToggle.Add(5, Split(line, "=", 2)(1))
                        Case "6Toggle"
                            NotifyToggle.Add(6, Split(line, "=", 2)(1))
                        Case "7Toggle"
                            NotifyToggle.Add(7, Split(line, "=", 2)(1))
                        Case "8Toggle"
                            NotifyToggle.Add(8, Split(line, "=", 2)(1))
                        Case "9Toggle"
                            NotifyToggle.Add(9, Split(line, "=", 2)(1))
                        Case "10Toggle"
                            NotifyToggle.Add(10, Split(line, "=", 2)(1))
                        Case "11Toggle"
                            NotifyToggle.Add(11, Split(line, "=", 2)(1))
                        Case "0Check"
                            FollowerCheck = Split(line, "=", 2)(1)
                    End Select
                Loop
            End Using
            NotificationDictVerification()
        End If
    End Sub

    Public Sub PopulateKnownViewers()
        existingLogins.Clear()
        existingIDs.Clear()
        existingLogins = _sql.LoadExistingLogins
        existingIDs = _sql.LoadExistingIDs
    End Sub

    Private Sub NotificationDictVerification()
        If Not NotifyColors.ContainsKey(Ircmsgtypes.follower) Then NotifyColors.Add(0, Color.DeepSkyBlue)
        If Not NotifyColors.ContainsKey(Ircmsgtypes.host) Then NotifyColors.Add(1, Color.DarkOrange)
        If Not NotifyColors.ContainsKey(Ircmsgtypes._sub) Then NotifyColors.Add(2, Color.Gold)
        If Not NotifyColors.ContainsKey(Ircmsgtypes.resub) Then NotifyColors.Add(3, Color.Yellow)
        If Not NotifyColors.ContainsKey(Ircmsgtypes.gift) Then NotifyColors.Add(4, Color.Khaki)
        If Not NotifyColors.ContainsKey(Ircmsgtypes.donation) Then NotifyColors.Add(5, Color.LimeGreen)
        If Not NotifyColors.ContainsKey(Ircmsgtypes.ritual) Then NotifyColors.Add(6, Color.Cyan)
        If Not NotifyColors.ContainsKey(Ircmsgtypes.raid) Then NotifyColors.Add(7, Color.Red)
        If Not NotifyColors.ContainsKey(Ircmsgtypes.communitygift) Then NotifyColors.Add(8, Color.Beige)
        If Not NotifyColors.ContainsKey(Ircmsgtypes.bits) Then NotifyColors.Add(9, Color.MediumOrchid)
        If Not NotifyColors.ContainsKey(Ircmsgtypes.bitstier) Then NotifyColors.Add(10, Color.DarkViolet)
        If Not NotifyColors.ContainsKey(Ircmsgtypes.giftrenewal) Then NotifyColors.Add(11, Color.Goldenrod)

        If Not NotifyToggle.ContainsKey(Ircmsgtypes.follower) Then NotifyToggle.Add(0, True)
        If Not NotifyToggle.ContainsKey(Ircmsgtypes.host) Then NotifyToggle.Add(1, True)
        If Not NotifyToggle.ContainsKey(Ircmsgtypes._sub) Then NotifyToggle.Add(2, True)
        If Not NotifyToggle.ContainsKey(Ircmsgtypes.resub) Then NotifyToggle.Add(3, True)
        If Not NotifyToggle.ContainsKey(Ircmsgtypes.gift) Then NotifyToggle.Add(4, True)
        If Not NotifyToggle.ContainsKey(Ircmsgtypes.donation) Then NotifyToggle.Add(5, True)
        If Not NotifyToggle.ContainsKey(Ircmsgtypes.ritual) Then NotifyToggle.Add(6, True)
        If Not NotifyToggle.ContainsKey(Ircmsgtypes.raid) Then NotifyToggle.Add(7, True)
        If Not NotifyToggle.ContainsKey(Ircmsgtypes.communitygift) Then NotifyToggle.Add(8, True)
        If Not NotifyToggle.ContainsKey(Ircmsgtypes.bits) Then NotifyToggle.Add(9, True)
        If Not NotifyToggle.ContainsKey(Ircmsgtypes.bitstier) Then NotifyToggle.Add(10, True)
        If Not NotifyToggle.ContainsKey(Ircmsgtypes.giftrenewal) Then NotifyToggle.Add(11, True)
    End Sub

    Public Sub ProcessChatterData(viewers As Dictionary(Of String, Viewer))
        'Dim incommon = OnlineViewers.Keys.Intersect(viewers.Keys)
        Dim goingOffline = OnlineViewers.Keys.ToList.Except(viewers.Keys.ToList)
        Dim comingOnline = viewers.Keys.ToList.Except(OnlineViewers.Keys.ToList)
        For Each offline In goingOffline
            If Not HoldList.ContainsKey(offline) Then HoldList.Add(offline, Now)
        Next

        Dim users() As String = comingOnline.ToArray
        IrcViewerCheck(users)

    End Sub

    Public Sub ProcessHoldList()
        Dim dict As New Dictionary(Of String, Viewer)
        For Each v In HoldList.ToList
            Dim elapsed = Now.Subtract(v.Value)
            If elapsed >= New TimeSpan(0, 0, 2, 0, 0) Then
                If OnlineViewers.ContainsKey(v.Key) Then
                    Dim _v As Viewer = OnlineViewers.Item(v.Key)
                    dict.Add(_v.login, _v)
                    HoldList.Remove(v.Key)
                End If
            End If
        Next
        PutViewersOffline(dict)
    End Sub

    Public Sub ProcessViewers()
        Dim elapsed = Now.Subtract(lastViewerProcess)
        If elapsed >= New TimeSpan(0, 0, 1, 0, 0) Then
            For Each v In OnlineViewers.ToList

                'Update Viewer Times & Currency
                If vCaster.Live = True Then
                    v.Value.LiveTime += New TimeSpan(0, 1, 0)
                    v.Value.Currency += iCurrency.OnlineRate
                ElseIf Hosting = True Then
                    v.Value.HostingTime += New TimeSpan(0, 1, 0)
                    v.Value.Currency += iCurrency.HostingRate
                Else
                    v.Value.OfflineTime += New TimeSpan(0, 1, 0)
                    v.Value.Currency += iCurrency.OfflineRate
                End If

            Next
            lastViewerProcess = Now
            _sql.SaveAccounts(OnlineViewers)
        End If
    End Sub

    Public Sub SaveSettings()
        _sql.SaveSettings()
    End Sub

    Public Sub ProcessPrivMsg(msg As String, sender As Viewer)
        'This is the command gatekeeper1. It determines if your message is an enabled command worthy of processing.
        If Commands.ContainsKey(msg.Split(" ")(0).ToLower) Then
            Dim cmd As Command = Commands.Item(msg.Split(" ")(0).ToLower)
            If cmd.Enabled = True Then
                OutgoingMsgQueue.Enqueue(ProcessCommand(msg, cmd, sender))
            End If
        End If
    End Sub

    Public Function ProcessNestedCmd(msg As String, sender As Viewer)
        'This is the command gatekeeper1. It determines if your message is an enabled command worthy of processing.
        If Commands.ContainsKey(msg.Split(" ")(0).ToLower) Then
            Dim cmd As Command = Commands.Item(msg.Split(" ")(0).ToLower)
            If cmd.Enabled = True Then
                Return ProcessCommand(msg, cmd, sender, True)
            End If
        End If
        Return ""
    End Function

    Public Function ProcessCommand(msg As String, cmd As Command, sender As Viewer, Optional nested As Boolean = False)
        'Gatekeeper2 handles addition checks and executes the command.
        Dim permission As KeyValuePair(Of Boolean, String) = cmd.Permission(sender)
        If permission.Key = True Then
            If cmd.CooldownCheck(sender) = True Then
                If ChargeHoldings(cmd.Cost, sender) = True Then
                    Dim spltMsg = msg.Split(" ")
                    Select Case cmd._Name
                        Case "Shoutout"
                            If spltMsg.Count = 2 Then
                                Return Shoutout(cmd, msg, sender)
                            Else
                                UndoHoldings(cmd.Cost, sender)
                                Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
                            End If
                        Case "AddCmd"
                            If spltMsg.Count >= 3 Then
                                If Not Commands.ContainsKey(spltMsg(1)) Then
                                    Return AddCmd(cmd, msg, sender)
                                Else
                                    UndoHoldings(cmd.Cost, sender)
                                    Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
                                End If
                            Else
                                UndoHoldings(cmd.Cost, sender)
                                Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
                            End If
                        Case "DelCmd"
                            If spltMsg.Count = 2 Then
                                If Commands.ContainsKey(spltMsg(1)) Then
                                    Return DelCmd(cmd, msg, sender)
                                Else
                                    UndoHoldings(cmd.Cost, sender)
                                    Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
                                End If
                            Else
                                UndoHoldings(cmd.Cost, sender)
                                Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
                            End If
                        Case "EditCmd"
                            If spltMsg.Count >= 3 Then
                                If Not Commands.ContainsKey(spltMsg(1)) Then
                                    Return EditCmd(cmd, msg, sender)
                                Else
                                    UndoHoldings(cmd.Cost, sender)
                                    Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
                                End If
                            Else
                                UndoHoldings(cmd.Cost, sender)
                                Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
                            End If
                        Case "EditCmdCost"
                            If spltMsg.Count = 3 Then
                                If Not Commands.ContainsKey(spltMsg(1)) Then
                                    Return EditCmdCost(cmd, msg, sender)
                                Else
                                    UndoHoldings(cmd.Cost, sender)
                                    Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
                                End If
                            Else
                                UndoHoldings(cmd.Cost, sender)
                                Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
                            End If
                        Case "EditCmdCooldown"
                            If spltMsg.Count = 3 Then
                                If Not Commands.ContainsKey(spltMsg(1)) Then
                                    Return EditCmdCooldown(cmd, msg, sender)
                                Else
                                    UndoHoldings(cmd.Cost, sender)
                                    Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
                                End If
                            Else
                                UndoHoldings(cmd.Cost, sender)
                                Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
                            End If
                        Case "EditCmdGlobalCD"
                            If spltMsg.Count = 3 Then
                                If Not Commands.ContainsKey(spltMsg(1)) Then
                                    Return EditCmdGCD(cmd, msg, sender)
                                Else
                                    UndoHoldings(cmd.Cost, sender)
                                    Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
                                End If
                            Else
                                UndoHoldings(cmd.Cost, sender)
                                Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
                            End If
                        Case "NewText"
                            If spltMsg.Count >= 3 Then
                                If Not Commands.ContainsKey(spltMsg(1)) Then
                                    Return NewText(cmd, msg, sender)
                                Else
                                    UndoHoldings(cmd.Cost, sender)
                                    Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
                                End If
                            Else
                                UndoHoldings(cmd.Cost, sender)
                                Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
                            End If
                        Case "EditText"
                            If spltMsg.Count >= 4 Then
                                If Not Commands.ContainsKey(spltMsg(1)) Then
                                    Return EditText(cmd, msg, sender)
                                Else
                                    UndoHoldings(cmd.Cost, sender)
                                    Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
                                End If
                            Else
                                UndoHoldings(cmd.Cost, sender)
                                Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
                            End If
                        Case "Share"
                            If spltMsg.Count = 3 Then
                                If Not Commands.ContainsKey(spltMsg(1)) Then
                                    Return Share(cmd, msg, sender)
                                Else
                                    UndoHoldings(cmd.Cost, sender)
                                    Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
                                End If
                            Else
                                UndoHoldings(cmd.Cost, sender)
                                Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
                            End If
                        Case "AddCurrency"
                            If spltMsg.Count = 3 Then
                                If Not Commands.ContainsKey(spltMsg(1)) Then
                                    Return AddCurrency(cmd, msg, sender)
                                Else
                                    UndoHoldings(cmd.Cost, sender)
                                    Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
                                End If
                            Else
                                UndoHoldings(cmd.Cost, sender)
                                Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
                            End If
                        Case "DelCurrency"
                            If spltMsg.Count = 3 Then
                                If Not Commands.ContainsKey(spltMsg(1)) Then
                                    Return RemCurrency(cmd, msg, sender)
                                Else
                                    UndoHoldings(cmd.Cost, sender)
                                    Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
                                End If
                            Else
                                UndoHoldings(cmd.Cost, sender)
                                Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
                            End If
                        Case "SetCurrency"
                            If spltMsg.Count = 3 Then
                                If Not Commands.ContainsKey(spltMsg(1)) Then
                                    Return SetCurrency(cmd, msg, sender)
                                Else
                                    UndoHoldings(cmd.Cost, sender)
                                    Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
                                End If
                            Else
                                UndoHoldings(cmd.Cost, sender)
                                Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
                            End If
                        Case "AddtoGroup"
                            If spltMsg.Count = 3 Then
                                If Not Commands.ContainsKey(spltMsg(1)) Then
                                    Return AddtoGroup(cmd, msg, sender)
                                Else
                                    UndoHoldings(cmd.Cost, sender)
                                    Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
                                End If
                            Else
                                UndoHoldings(cmd.Cost, sender)
                                Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
                            End If
                        Case "DelfromGroup"
                            If spltMsg.Count = 3 Then
                                If Not Commands.ContainsKey(spltMsg(1)) Then
                                    Return RemfromGroup(cmd, msg, sender)
                                Else
                                    UndoHoldings(cmd.Cost, sender)
                                    Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
                                End If
                            Else
                                UndoHoldings(cmd.Cost, sender)
                                Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
                            End If
                        Case Else
                            Return CustomCommand(cmd, msg, sender)
                    End Select

                End If
            End If
        Else
            Return permission.Value
        End If
    End Function

    Public Function NameUpdate(oldLogin As String)
        Dim v As Viewer
        If OnlineViewers.ContainsKey(oldLogin) Then
            v = OnlineViewers.Item(oldLogin)
            OnlineViewers.Remove(oldLogin)
            existingLogins.Remove(oldLogin)
        Else
            v = _sql.LoadViewer(oldLogin)
        End If
        _sql.DeleteViewer(oldLogin)
        Return v
    End Function

    Public Function ChargeCheck(cost As Decimal, v As Viewer) As Boolean
        Dim result As Boolean = False
        If v.user_id = vBot.user_id Then Return True
        If v.Currency >= cost + v.Holdings Then
            result = True
        End If

        Return result
    End Function

    Public Function ChargeHoldings(cost As Decimal, v As Viewer) As Boolean
        Dim result As Boolean = False
        If v.user_id = vBot.user_id Then Return True
        If v.Currency >= cost + v.Holdings Then
            v.Holdings += cost
            result = True
        End If

        Return result
    End Function

    Public Sub UndoHoldings(cost As Decimal, v As Viewer)

        If v.user_id = vBot.user_id Then Exit Sub
        v.Holdings -= cost
    End Sub

    Public Function ChargeCurrency(cost As Decimal, v As Viewer) As Boolean
        Dim result As Boolean = False
        If v.user_id = vBot.user_id Then Return True
        v.Currency -= cost
        v.Holdings -= cost
        result = True

        Return result
    End Function

    Private Sub RemFromGroup(v As Viewer, g As Group)
        If g.Members.Contains(v.login) Then
            g.Members.Remove(v.login)
        End If
        If OnlineViewers.ContainsKey(v.login) Then
            v.GroupList.Remove(g.Name)
        End If
    End Sub

    Private Sub AddtoGroup(v As Viewer, g As Group)
        If Not g.Members.Contains(v.login) Then
            g.Members.Add(v.login)
        End If
        If OnlineViewers.ContainsKey(v.login) Then
            v.GroupList.Add(g.Name)
        End If
    End Sub

#Region "Commands"
    Private Function CustomCommand(cmd As Command, msg As String, sender As Viewer)
        ChargeCurrency(cmd.Cost, sender)
        Dim data As String() = msg.Split(" ")
        Select Case data.Count
            Case 0
                Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
            Case 1
                Return cmd.FormattedMsg(cmd.PositiveResponse, sender)
            Case 2
                Return cmd.FormattedMsg(cmd.PositiveResponse, data(0), data(1), sender)
            Case Else
                Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
        End Select
        Return cmd.FormattedMsg(cmd.ErrorResponse, sender)

    End Function

    Private Function Shoutout(cmd As Command, msg As String, sender As Viewer)
        ChargeCurrency(cmd.Cost, sender)
        Dim data As String() = msg.Split(" ")
        If data.Count = 2 Then
            Return cmd.FormattedMsg(cmd.PositiveResponse, data(0), data(1), sender)
        End If
        Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
    End Function

    Private Function AddCmd(cmd As Command, msg As String, sender As Viewer)

        Dim data = Split(msg, " ", 3)
        If Commands.TryAdd(data(1), New Command(data(1), data(1), True, "Custom command created via AddCmd by " & sender.display_name, data(2), "", "Command not used properly.", New TimeSpan(0, 0, 0, 0), New TimeSpan(0, 0, 0, 0), 0, New List(Of String), New List(Of String), 2, Me)) = True Then
            ChargeCurrency(cmd.Cost, sender)
            Return cmd.FormattedMsg(cmd.PositiveResponse, sender)
        Else
            UndoHoldings(cmd.Cost, sender)
            Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
        End If
    End Function

    Private Function DelCmd(cmd As Command, msg As String, sender As Viewer)
        Dim data = Split(msg, " ")
        If Commands.TryRemove(data(1), cmd) = True Then
            ChargeCurrency(cmd.Cost, sender)
            Return cmd.FormattedMsg(cmd.PositiveResponse, sender)
        Else
            UndoHoldings(cmd.Cost, sender)
            Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
        End If
    End Function

    Private Function EditCmd(cmd As Command, msg As String, sender As Viewer)
        Dim data = Split(msg, " ")
        Dim oldcmd = cmd
        cmd.PositiveResponse = data(2)

        If Commands.TryUpdate(data(1), cmd, oldcmd) = True Then
            ChargeCurrency(cmd.Cost, sender)
            Return cmd.FormattedMsg(cmd.PositiveResponse, sender)
        Else
            UndoHoldings(cmd.Cost, sender)
            Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
        End If
    End Function

    Private Function EditCmdCost(cmd As Command, msg As String, sender As Viewer)
        Dim data = Split(msg, " ")
        Dim oldcmd = cmd
        cmd.Cost = data(2)

        If Commands.TryUpdate(data(1), cmd, oldcmd) = True Then
            ChargeCurrency(cmd.Cost, sender)
            Return cmd.FormattedMsg(cmd.PositiveResponse, sender)
        Else
            UndoHoldings(cmd.Cost, sender)
            Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
        End If
    End Function

    Private Function EditCmdCooldown(cmd As Command, msg As String, sender As Viewer)
        Dim data = Split(msg, " ")
        Dim oldcmd = cmd
        cmd.Cooldown = New TimeSpan(0, 0, data(2))

        If Commands.TryUpdate(data(1), cmd, oldcmd) = True Then
            ChargeCurrency(cmd.Cost, sender)
            Return cmd.FormattedMsg(cmd.PositiveResponse, sender)
        Else
            UndoHoldings(cmd.Cost, sender)
            Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
        End If
    End Function

    Private Function EditCmdGCD(cmd As Command, msg As String, sender As Viewer)
        Dim data = Split(msg, " ")
        Dim oldcmd = cmd
        cmd.GlobalCooldown = New TimeSpan(0, 0, data(2))

        If Commands.TryUpdate(data(1), cmd, oldcmd) = True Then
            ChargeCurrency(cmd.Cost, sender)
            Return cmd.FormattedMsg(cmd.PositiveResponse, sender)
        Else
            UndoHoldings(cmd.Cost, sender)
            Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
        End If
    End Function

    Private Function NewText(cmd As Command, msg As String, sender As Viewer)
        Dim data = Split(msg, " ", 3)
        Dim path As String = SetPath(data(1).Split(".")(0).ToLower)
        If Not IO.File.Exists(path & ".txt") Then
            IO.File.WriteAllText(path & ".txt", data(2))
            ChargeCurrency(cmd.Cost, sender)
            Return cmd.FormattedMsg(cmd.PositiveResponse, sender)
        Else
            UndoHoldings(cmd.Cost, sender)
            Return cmd.FormattedMsg(cmd.NegativeResponse, sender)
        End If
    End Function

    Private Function EditText(cmd As Command, msg As String, sender As Viewer)
        Dim data = Split(msg, " ", 4)
        If IsNumeric(data(2)) AndAlso data.Count = 4 Then ' Format: !keyword file line text
            Dim path As String = SetPath(data(1).Split(".")(0).ToLower)

            If IO.File.Exists(path & ".txt") Then
                Dim lArray As New List(Of String) 'IO.File.ReadAllLines(data(1))
                For Each line In IO.File.ReadLines(path & ".txt")
                    lArray.Add(line)
                Next
                If IsNumeric(data(2)) Then
                    If lArray.Count >= data(2) Then
                        lArray.Item(data(2) - 1) = data(3)
                    Else
                        lArray.Add(data(3))
                    End If
                    IO.File.WriteAllLines(path & ".txt", lArray)
                    ChargeCurrency(cmd.Cost, sender)
                    Return cmd.FormattedMsg(cmd.PositiveResponse, sender)
                End If
            Else
                UndoHoldings(cmd.Cost, sender)
                Return cmd.FormattedMsg(cmd.NegativeResponse, sender)
            End If

        Else
            data = Split(msg, " ", 3)
            If data.Count = 3 Then
                Dim path As String = SetPath(data(1).Split(".")(0).ToLower)
                If IO.File.Exists(path & ".txt") Then
                    Dim sw As New IO.StreamWriter(path & ".txt")
                    sw.WriteLine(data(2))
                    sw.Close()
                    ChargeCurrency(cmd.Cost, sender)
                    Return cmd.FormattedMsg(cmd.PositiveResponse, sender)
                Else
                    UndoHoldings(cmd.Cost, sender)
                    Return cmd.FormattedMsg(cmd.NegativeResponse, sender)
                End If

            End If
        End If
        UndoHoldings(cmd.Cost, sender)
        Return cmd.FormattedMsg(cmd.ErrorResponse, sender)

    End Function

    Private Function Share(cmd As Command, msg As String, sender As Viewer)
        Dim data As String() = msg.Split(" ")
        If IsNumeric(data(2)) Then
            If existingLogins.ContainsKey(data(1)) Then
                If ChargeCheck(data(2), sender) = True Then
                    ChargeHoldings(data(2), sender)
                    If OnlineViewers.ContainsKey(data(1)) Then
                        OnlineViewers.Item(data(1)).Currency += data(2)
                    Else
                        Dim v As Viewer = GetViewer(data(1))
                        v.Currency += data(2)
                        _sql.SaveAccount(v)
                    End If
                    ChargeCurrency(cmd.Cost + data(2), sender)
                    Return cmd.FormattedMsg(cmd.PositiveResponse, sender)
                End If
            Else
                UndoHoldings(cmd.Cost, sender)
                Return cmd.FormattedMsg(cmd.NegativeResponse, sender)
            End If
        Else
            UndoHoldings(cmd.Cost, sender)
            Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
        End If

    End Function

    Private Function AddCurrency(cmd As Command, msg As String, sender As Viewer)
        Dim data As String() = msg.Split(" ")
        If IsNumeric(data(2)) Then
            If existingLogins.ContainsKey(data(1)) Then
                If OnlineViewers.ContainsKey(data(1)) Then
                    OnlineViewers.Item(data(1)).Currency += data(2)
                Else
                    Dim v As Viewer = GetViewer(data(1))
                    v.Currency += data(2)
                    _sql.SaveAccount(v)
                End If
                ChargeCurrency(cmd.Cost, sender)
                Return cmd.FormattedMsg(cmd.PositiveResponse, sender)
            Else
                UndoHoldings(cmd.Cost, sender)
                Return cmd.FormattedMsg(cmd.NegativeResponse, sender)
            End If
        Else
            UndoHoldings(cmd.Cost, sender)
            Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
        End If
    End Function

    Private Function RemCurrency(cmd As Command, msg As String, sender As Viewer)
        Dim data As String() = msg.Split(" ")
        If IsNumeric(data(2)) Then
            If existingLogins.ContainsKey(data(1)) Then
                If OnlineViewers.ContainsKey(data(1)) Then
                    OnlineViewers.Item(data(1)).Currency += data(2)
                Else
                    Dim v As Viewer = GetViewer(data(1))
                    v.Currency -= data(2)
                    _sql.SaveAccount(v)
                End If
                ChargeCurrency(cmd.Cost, sender)
                Return cmd.FormattedMsg(cmd.PositiveResponse, sender)
            Else
                UndoHoldings(cmd.Cost, sender)
                Return cmd.FormattedMsg(cmd.NegativeResponse, sender)
            End If
        Else
            UndoHoldings(cmd.Cost, sender)
            Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
        End If
    End Function

    Private Function SetCurrency(cmd As Command, msg As String, sender As Viewer)
        Dim data As String() = msg.Split(" ")
        If IsNumeric(data(2)) Then
            If existingLogins.ContainsKey(data(1)) Then
                If OnlineViewers.ContainsKey(data(1)) Then
                    OnlineViewers.Item(data(1)).Currency += data(2)
                Else
                    Dim v As Viewer = GetViewer(data(1))
                    v.Currency = data(2)
                    _sql.SaveAccount(v)
                End If
                ChargeCurrency(cmd.Cost, sender)
                Return cmd.FormattedMsg(cmd.PositiveResponse, sender)
            Else
                UndoHoldings(cmd.Cost, sender)
                Return cmd.FormattedMsg(cmd.NegativeResponse, sender)
            End If
        Else
            UndoHoldings(cmd.Cost, sender)
            Return cmd.FormattedMsg(cmd.ErrorResponse, sender)
        End If

    End Function

    Private Function AddtoGroup(cmd As Command, msg As String, sender As Viewer)
        Dim data As String() = msg.Split(" ")
        If existingLogins.ContainsKey(data(1)) And Groups.ContainsKey(data(2)) Then
            Dim g As Group = Groups.Item(data(2))
            AddtoGroup(GetViewer(data(1)), g)
            ChargeCurrency(cmd.Cost, sender)
            Return cmd.FormattedMsg(cmd.PositiveResponse, sender)
        End If

        UndoHoldings(cmd.Cost, sender)
        Return cmd.FormattedMsg(cmd.NegativeResponse, sender)
    End Function

    Private Function RemFromGroup(cmd As Command, msg As String, sender As Viewer)
        Dim data As String() = msg.Split(" ")

        If existingLogins.ContainsKey(data(1)) Then
            Dim g As Group = Groups.Item(data(2))
            RemFromGroup(GetViewer(data(1)), g)
            ChargeCurrency(cmd.Cost, sender)
            Return cmd.FormattedMsg(cmd.PositiveResponse, sender)
        End If

        UndoHoldings(cmd.Cost, sender)
        Return cmd.FormattedMsg(cmd.NegativeResponse, sender)
    End Function

    Private Function SetPath(path As String)
        If path.Contains(":\") Or path.Contains(":/") Then
            Return path
        Else
            Return UTBSettings & path
        End If
    End Function
#End Region
End Class
