Imports System.Collections.Concurrent
Imports System.IO
Imports System.Text

Public Class Command
    Public Property _Name As String
    Public Property Enabled As Boolean
    Public Property Keyword As String
    Public Property Description As String
    Public Property PositiveResponse As String
    Public Property NegativeResponse As String
    Public Property ErrorResponse As String
    Public Property Cooldown As TimeSpan
    Public Property GlobalCooldown As TimeSpan
    Public Property LastCommand As Date
    Public Property LastCommands As New Dictionary(Of String, Date)
    Public Property Cost As Decimal = 0
    Public Property IndivPerms As List(Of String)
    Public Property Variables As List(Of String)
    Public Property Value As Object
    Public Property Target As String
    Public Property User As Integer
    Public Property Group As Int16
    Public Property GroupList As New List(Of String) ' Memory Only, do not save
    Public Property UsageCount As Integer
    Public Property chan As Channel

    Sub New(__name As String, key As String, enable As Boolean, desc As String, pResp As String, nResp As String, eResp As String, cd As TimeSpan, gcd As TimeSpan, _cost As Decimal, ip As List(Of String), vars As List(Of String), grp As Int16, _chan As Channel)
        _Name = __name
        chan = _chan
        Enabled = enable
        Keyword = key
        Description = desc
        PositiveResponse = pResp
        NegativeResponse = nResp
        ErrorResponse = eResp
        Cooldown = cd
        GlobalCooldown = gcd
        Cost = _cost
        IndivPerms = ip
        Variables = vars
        Group = grp
        LastCommand = Now.Subtract(GlobalCooldown + Cooldown)
    End Sub

    Public Function Permission(v As Viewer) As KeyValuePair(Of Boolean, String)
        Dim perm As Boolean = False
        Dim message As String = ""

        'Automatically approve bot commands.
        If v.user_id = chan.vBot.user_id Then Return New KeyValuePair(Of Boolean, String)(True, "")

        'Checking for user in existing DB.
        For Each cg In GroupList
            If chan.Groups.Item(cg).Members.Contains(v.login) Then
                'Check commands group list of user
                perm = True
            Else
                message = v.display_name & " does not have permission to use " & Me.Keyword
            End If
        Next
        If IndivPerms.Contains(v.login) Then
            'Check command individual perms
            perm = True
            message = ""
        Else
            message = v.display_name & " does not have permission to use " & Me.Keyword
        End If
        If perm = True Then
            If GlobalCooldown > New TimeSpan(0) Then
                Dim expired = Now.Subtract(LastCommand)
                If expired < GlobalCooldown Then
                    'global cooldown triggered
                    perm = False
                    message = Me.Keyword & " is on global cooldown for " & (Me.GlobalCooldown - expired).TotalSeconds & " seconds."
                End If
                If perm = True Then
                    If Cooldown > New TimeSpan(0) Then
                        If LastCommands.ContainsKey(v.login) Then
                            expired = Now.Subtract(LastCommands.Item(v.login))
                            If expired < Cooldown Then
                                'Individual cooldown triggered
                                perm = False
                                message = Me.Keyword & " is on cooldown from " & v.display_name & " for " & (Me.GlobalCooldown - expired).TotalSeconds & " seconds."
                            End If
                        End If
                        If perm = True Then
                            If Cost > 0 Then
                                If Not chan.ChargeCheck(Cost, v) Then
                                    'Not enough currency
                                    perm = False
                                    message = v.display_name & "cannot afford " & Me.Keyword & "."
                                End If
                            End If
                        End If
                    End If
                End If
            End If
        End If

        Return New KeyValuePair(Of Boolean, String)(perm, message)
    End Function

    Public Function CooldownCheck(sender As Viewer) As Boolean
        Dim elapsed As TimeSpan
        Dim globalElapsed As TimeSpan
        Dim cooldownresult As Boolean
        Dim globalcdresult As Boolean

        If sender.user_id = chan.vBot.user_id Then Return True

        If GlobalCooldown > New TimeSpan(0) Then
            globalElapsed = Now.Subtract(LastCommand)
            If globalElapsed >= GlobalCooldown Then
                globalcdresult = True
            Else
                globalcdresult = False
            End If
        Else
            globalcdresult = True
        End If

        If sender.CommandCooldowns.ContainsKey(Keyword) Then
            elapsed = Now.Subtract(sender.CommandCooldowns.Item(Keyword))
            If elapsed >= Cooldown Then
                cooldownresult = True
            Else
                cooldownresult = False
            End If
        Else
            cooldownresult = True
        End If

        If globalcdresult = True And cooldownresult = True Then
            Return True
        Else
            Return False
        End If
    End Function

    'Msg, keyword, target, other, num
    Public Function FormattedMsg(msg As String, keyword As String, target As String, other As String, num As Integer, sender As Viewer) As String
        Dim sb As New StringBuilder
        sb.Append(msg)
        If sb.ToString.Contains("[") And sb.ToString.Contains("]") Then 'Searching for variable indicators.
            Dim reg As New RegularExpressions.Regex("\[.*?\]")
            Dim splitVars = reg.Matches(sb.ToString) 'sb.ToString.Split(New String() {"[", "]"}, StringSplitOptions.RemoveEmptyEntries)
            For Each var In splitVars
                var = var.ToString.Remove(0, 1)
                var = var.ToString.Remove(var.ToString.Count - 1, 1)
                chan.ProcessPrivMsg(var.ToString, chan.vBot) 'Reprocessing nested cmd as the bot.

                If var.ToString.Contains("target") Then
                    var = var.Replace("target", target)
                End If
                'Reprocess variable if it contains [ and ]
                If var.ToString.Contains("[") And var.ToString.Contains("]") Then chan.ProcessPrivMsg(var.ToString, chan.vBot)
            Next
        End If
        Return sb.ToString
    End Function

    'msg, keyword, target
    'Custom Commands are passed here
    Public Function FormattedMsg(msg As String, keyword As String, target As String, sender As Viewer) As String
        Dim sb As New StringBuilder
        sb.Append(msg)
        sb.Replace("[user]", sender.display_name)
        sb.Replace("[target]", target)
        sb = CommonVariables(sb)

        If sb.ToString.Contains("[") And sb.ToString.Contains("]") Then 'Searching for variable indicators.
            Dim reg As New RegularExpressions.Regex("\[.*?\]")
            Dim splitVars = reg.Matches(sb.ToString) 'sb.ToString.Split(New String() {"[", "]"}, StringSplitOptions.RemoveEmptyEntries)
            For Each var In splitVars
                Dim moddedVar = var.ToString.Remove(0, 1).Remove(var.ToString.Count - 2, 1).ToString

                Dim nestedResponse As String = chan.ProcessNestedCmd(moddedVar, chan.vBot)
                If nestedResponse > "" Then sb.Replace(var.ToString, nestedResponse)

                'Reprocess variable if it contains [ and ]
                'If var.ToString.Contains("[") And var.ToString.Contains("]") Then chan.ProcessPrivMsg(var.ToString, chan.vBot)
            Next
        End If
        Return sb.ToString
    End Function

    'msg, keyword
    Public Function FormattedMsg(msg As String, keyword As String, sender As Viewer) As String
        Dim sb As New StringBuilder
        sb.Append(msg)

        If sb.ToString.Contains("[") And sb.ToString.Contains("]") Then 'Searching for variable indicators.
            Dim reg As New RegularExpressions.Regex("\[.*?\]")
            Dim splitVars = reg.Matches(sb.ToString) 'sb.ToString.Split(New String() {"[", "]"}, StringSplitOptions.RemoveEmptyEntries)
            For Each var In splitVars
                var = var.ToString.Remove(0, 1)
                var = var.ToString.Remove(var.ToString.Count - 1, 1)
                chan.ProcessPrivMsg(var.ToString, chan.vBot) 'Reprocessing nested cmd as the bot.

                If var.ToString.Contains("target") Then
                    var = var.Replace("target", Target)
                End If
                'Reprocess variable if it contains [ and ]
                If var.ToString.Contains("[") And var.ToString.Contains("]") Then chan.ProcessPrivMsg(var.ToString, chan.vBot)
            Next
        End If
        Return sb.ToString
    End Function

    'msg
    Public Function FormattedMsg(msg As String, sender As Viewer) As String
        Dim sb As New StringBuilder
        sb.Append(msg)

        If sb.ToString.Contains("[") And sb.ToString.Contains("]") Then 'Searching for variable indicators.
            Dim reg As New RegularExpressions.Regex("\[.*?\]")
            Dim splitVars = reg.Matches(sb.ToString) 'sb.ToString.Split(New String() {"[", "]"}, StringSplitOptions.RemoveEmptyEntries)
            For Each var In splitVars
                var = var.ToString.Remove(0, 1)
                var = var.ToString.Remove(var.ToString.Count - 1, 1)
                chan.ProcessPrivMsg(var.ToString, chan.vBot) 'Reprocessing nested cmd as the bot.

                If var.ToString.Contains("target") Then
                    var = var.Replace("target", Target)
                End If
                'Reprocess variable if it contains [ and ]
                If var.ToString.Contains("[") And var.ToString.Contains("]") Then chan.ProcessPrivMsg(var.ToString, chan.vBot)
            Next
        End If
        Return sb.ToString
    End Function

    Private Function CommonVariables(sb As StringBuilder)
        sb.Replace("[channel]", chan.vCaster.display_name)
        sb.Replace("[bot]", chan.vBot.display_name)
        sb.Replace("[currency]", chan.iCurrency.CurrencyName)
        sb.Replace("[keyword]", Me.Keyword)
        sb.Replace("[value]", Me.Value)
        sb.Replace("[uptime]", chan.Uptime)
        sb.Replace("[cmd]", Me._Name)
        sb.Replace("[title]", chan.vCaster.title)
        sb.Replace("[game]", chan.vCaster.game_name)
        Return sb
    End Function


End Class

