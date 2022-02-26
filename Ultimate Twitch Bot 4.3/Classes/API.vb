Imports System.Net
Imports Newtonsoft.Json.Linq
Imports System.Collections.Generic
Imports System.Threading.Tasks
Imports System.IO
Imports System.Text
Imports System.Collections.Concurrent

Public Class API
    Private Client_ID As String = "nuwijak695ht13nw8cl4a1d0qaj0xq4"
    Private Accept As String = "application/vnd.twitchtv.v5+json"
    Private lastapi As Date = Now
    Private lastGameUpdate As Date = Now
    Private lastLiveUpdate As Date = Now
    Private lastFollowCheck As Date = Now
    Public lastLimit As String
    Public lastRemaining As String
    Public lastReset As DateTime
    Public apiLogs As New ConcurrentQueue(Of String)

    Private lastChattersCheck As Date = Now

    Private Function APICall(url As String, oauth As String, sender As String) As String
        Dim wc As New WebClient
        wc.Headers.Add("Client-ID", Client_ID)
        wc.Headers.Add("Authorization", "Bearer " & oauth)
        Dim elapsed = Now.Subtract(lastapi)
        If Not elapsed >= New TimeSpan(0, 0, 0, 1, 100) Then
            Threading.Thread.Sleep(New TimeSpan(0, 0, 0, 1, 100) - elapsed)
        End If
        'elapsed = Now.Subtract(lastapi)
        Dim response As String
        Try 'Bad auths throw exception instead of just returning nothing?
            response = wc.DownloadString(url)
        Catch ex As Exception
            apiLogs.Enqueue("Error - " & Date.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") & " - " & sender & " " & ex.Message)
            response = Nothing
        End Try
        lastapi = Now
        If Not sender = "GetChatters" Then
            Dim headers As WebHeaderCollection = wc.ResponseHeaders
            lastLimit = headers.Get(CInt(2))
            lastRemaining = headers.Get(3)
            Dim epoch As New DateTime(1970, 1, 1, 0, 0, 0, 0)
            epoch = epoch.AddSeconds(headers.Get(4))
            lastReset = epoch
        End If
        apiLogs.Enqueue("Info - " & Date.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") & " - " & sender)
        Return response
    End Function

    Public Sub OauthCheck(ByRef v As Viewer, auth As String)

        Dim json As String = Nothing
        Dim root As JToken
        json = APICall("https://api.twitch.tv/helix/users", auth, "OauthCheck") 'wc.DownloadString("https://api.twitch.tv/helix/users")
        If IsNothing(json) Then
            Exit Sub
        End If
        root = JToken.Parse(json)
        v.user_id = root("data")(0)("id")
        If v.fakelogin = False Then v.login = root("data")(0)("login").ToString
        v.display_name = root("data")(0)("display_name").ToString
        v.type = root("data")(0)("type").ToString
        Select Case v.type
            Case "staff"
                v.staff = True
            Case "admin"
                v.admin = True
            Case "global_mod"
                v.global_mod = True
        End Select
        v.broadcaster_type = root("data")(0)("broadcaster_type").ToString
        v.description = root("data")(0)("description").ToString
        v.profile_image_url = root("data")(0)("profile_image_url").ToString
        v.offline_image_url = root("data")(0)("offline_image_url").ToString
        v.view_count = root("data")(0)("view_count")
        Try
            v.email = root("data")(0)("email").ToString
        Catch ex As Exception

        End Try
        Dim wc As New WebClient()
        Dim bytes As Byte() = wc.DownloadData(v.profile_image_url)
        v.logo = Image.FromStream(New MemoryStream(bytes))
    End Sub

    Public Sub LiveCheck(ByRef caster As Viewer)
        Static firstpass As Boolean = True
        If firstpass = False Then
            Dim elapsed = Now.Subtract(lastLiveUpdate)
            If elapsed < New TimeSpan(0, 0, 1, 0, 0) Then Exit Sub
        Else
            firstpass = False
        End If

        Dim json As String = Nothing
        Dim root As JToken
        Dim url = "https://api.twitch.tv/helix/streams?user_login=" & caster.login
        json = APICall(url, caster.oauth, "LiveCheck")
        lastLiveUpdate = Now
        If IsNothing(json) Then
            Exit Sub
        End If
        root = JToken.Parse(json)
        If Not root("data").Count = 0 Then
            caster.game_id = root("data")(0)("game_id")
            caster.liveType = root("data")(0)("type")
            caster.title = root("data")(0)("title")
            caster.viewer_count = root("data")(0)("viewer_count")
            caster.started_at = Convert.ToDateTime(root("data")(0)("started_at")).ToLocalTime
            caster.Live = True
        Else
            caster.viewer_count = 0
            caster.game_id = 0
            caster.title = "-- No Title --"
            caster.game_name = "-- No Game --"
            caster.started_at = Nothing
            caster.Live = False
        End If
    End Sub

    Public Sub GameUpdate(ByRef caster As Viewer)
        Static firstpass As Boolean = True
        If firstpass = False Then
            Dim elapsed = Now.Subtract(lastGameUpdate)
            If elapsed < New TimeSpan(0, 0, 1, 0, 0) Then Exit Sub
        Else
            firstpass = False
        End If

        Dim json As String = Nothing
        Dim root As JToken
        Dim url = "https://api.twitch.tv/helix/games?id=" & caster.game_id 'Mass Live Check | info not used
        json = APICall(url, caster.oauth, "GameUpdate")
        lastGameUpdate = Now
        If IsNothing(json) Then
            Exit Sub
        End If
        root = JToken.Parse(json)
        Try
            caster.game_name = root("data")(0)("name")
        Catch ex As Exception
            caster.game_name = ""
        End Try
    End Sub

#Region "Follower Stuff"

    Public Sub FollowerCheck(chan As Channel)
        'Check last time followers polled
        Static loopcount As Integer = 1
        Dim elapsed = Now.Subtract(lastFollowCheck)
        If elapsed < New TimeSpan(0, 0, 0, 2, 0) Then Exit Sub
        Dim json As String = Nothing
        Dim root As JToken
        Dim url = "https://api.twitch.tv/helix/users/follows?first=100&to_id=" & chan.vCaster.user_id 'Mass Follow Check | info not used

        json = APICall(url, chan.vCaster.oauth, "FollowerCheck")
        lastFollowCheck = Now
        If IsNothing(json) Then
            Exit Sub
        End If

        root = JToken.Parse(json)
        Dim repeatCount As Integer = 0
        chan.totalFollowers = root("total")
        For Each item As JToken In root("data")
            If chan.existingIDs.ContainsKey(item("from_id")) Then
                If chan.OnlineViewers.ContainsKey(chan.existingIDs.Item(item("from_id"))) Then
                    If chan.OnlineViewers.Item(chan.existingIDs.Item(item("from_id"))).follower = False Then
                        chan.OnlineViewers.Item(chan.existingIDs.Item(item("from_id"))).follower = True
                        chan.OnlineViewers.Item(chan.existingIDs.Item(item("from_id"))).followed_at = item("followed_at")
                        chan.OnlineViewers.Item(chan.existingIDs.Item(item("from_id"))).Currency += chan.iCurrency.FollowRate
                        chan.last100Follows.Add(chan.OnlineViewers.Item(chan.existingIDs.Item(item("from_id"))).login, chan.OnlineViewers.Item(chan.existingIDs.Item(item("from_id"))))
                    Else
                        'After 3rd existing follower found, stop looking
                        repeatCount += 1
                        If repeatCount = 3 Then Exit For
                    End If
                Else
                    Dim v As Viewer = chan._sql.LoadViewer(chan.existingIDs.Item(item("from_id")))
                    If v.follower = False Then
                        v.follower = True
                        v.followed_at = item("followed_at")
                        v.Currency += chan.iCurrency.FollowRate
                        chan._sql.SaveAccount(v)
                        chan.last100Follows.Add(v.login, v)
                    Else
                        repeatCount += 1
                        If repeatCount = 3 Then Exit For
                    End If
                End If
            Else
                Dim v As New Viewer
                v.user_id = item("from_id")
                v.display_name = item("from_name")
                v.followed_at = item("followed_at")
                v.follower = True
                Dim response = chan._api.LookupByID(chan, v.user_id)
                If Not (response("data").Count = 0) Then
                    For Each item2 As JToken In response("data")
                        If Not chan.UnknownVs.ContainsKey(item2("login")) Then
                            v.login = item2("login")
                            v.type = item2("type")
                            Select Case v.type
                                Case "staff"
                                    v.staff = True
                                Case "admin"
                                    v.admin = True
                                Case "global_mod"
                                    v.global_mod = True
                            End Select
                            v.broadcaster_type = item2("broadcaster_type")
                            v.description = item2("description")
                            v.profile_image_url = item2("profile_image_url")
                            v.offline_image_url = item2("offline_image_url")
                            v.view_count = item2("view_count")
                            v.Currency += chan.iCurrency.FollowRate
                            chan.UnknownVs.TryAdd(v.login, New KeyValuePair(Of Viewer, Boolean)(v, False))
                            chan.last100Follows.Add(v.login, v)
                        End If
                    Next
                End If
            End If
        Next
    End Sub

    Public Function GetFollowerCount(caster As Viewer)
        Dim json As String = Nothing
        Dim root As JToken
        Dim url = "https://api.twitch.tv/helix/users/follows?first=100&to_id=" & caster.user_id 'Mass Follow Check | info not used

        json = APICall(url, caster.oauth, "GetFollowerCount")
        If IsNothing(json) Then
            Return Nothing
        End If

        root = JToken.Parse(json)
        Return root("total")
    End Function

    Public Function LoadAllFollowers(chan As Channel, cursor As String) As JToken
        Dim json As String = Nothing
        Dim root As JToken

        Dim url = "https://api.twitch.tv/helix/users/follows?first=100&to_id=" & chan.vCaster.user_id & "&after=" & cursor 'Mass Follow Check | info not used

        json = APICall(url, chan.vCaster.oauth, "LoadAllFollowers")
        If IsNothing(json) Then
            Return Nothing
        End If

        root = JToken.Parse(json)
        Return root
    End Function

    Public Function LoadAllSubscribers(chan As Channel, cursor As String) As JToken
        Dim json As String = Nothing
        Dim root As JToken

        Dim url = "https://api.twitch.tv/helix/subscriptions?first=100&broadcaster_id=" & chan.vCaster.user_id & "&after=" & cursor 'Mass sub Check | info not used

        json = APICall(url, chan.vCaster.oauth, "LoadAllSubscribers")
        If IsNothing(json) Then
            Return Nothing
        End If

        root = JToken.Parse(json)
        Return root
    End Function

    Public Function LookupByID(chan As Channel, url As String) As JToken

        Dim json As String = Nothing
        Dim root As JToken
        json = APICall("https://api.twitch.tv/helix/users?id=" & url, chan.vCaster.oauth, "LookupByID")
        If IsNothing(json) Then
            Threading.Thread.Sleep(1000)
            json = APICall("https://api.twitch.tv/helix/users?id=" & url, chan.vCaster.oauth, "LookupByID 2nd Try")
            If IsNothing(json) Then
                Return Nothing
            End If
        End If
        root = JToken.Parse(json)
        Return root
    End Function

#End Region

    Public Sub UpdateUnknownVs(chan As Channel)
        Dim sb As New StringBuilder
        Dim delimiter As String = ""
        Dim tempList As New Dictionary(Of String, KeyValuePair(Of Viewer, Boolean)) 'used for banned users with no API data.
        Dim accs2save As New Dictionary(Of String, Viewer)
        For Each n In chan.UnknownVs.ToList.Take(100)
            sb.Append(delimiter)
            sb.Append(n.Key)
            delimiter = "&login="
            tempList.Add(n.Key, New KeyValuePair(Of Viewer, Boolean)(n.Value.Key, n.Value.Value))
        Next
        Dim json As String = Nothing
        Dim root As JToken
        json = APICall("https://api.twitch.tv/helix/users?login=" & sb.ToString, chan.vCaster.oauth, "UpdateUnknownVs - " & chan.UnknownVs.Count & " left")
        If IsNothing(json) Then
            Exit Sub
        End If
        root = JToken.Parse(json)
        For Each item As JToken In root("data")
            Dim v As Viewer = chan.UnknownVs.Item(item("login")).Key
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
            tempList.Remove(v.login)
            Dim oldV As Viewer
            If chan.existingIDs.ContainsKey(v.user_id) Then
                oldV = chan.NameUpdate(chan.existingIDs.Item(v.user_id))
                v.Currency = oldV.Currency
                v.LiveTime = oldV.LiveTime
                v.OfflineTime = oldV.OfflineTime
                v.HostingTime = oldV.HostingTime
                v.Donations = oldV.Donations
                v.badges = oldV.badges
                v.bits = oldV.bits
                v.follower = oldV.follower
                v.followed_at = oldV.followed_at
                chan.existingIDs.Item(v.user_id) = v.login
            Else
                chan.existingIDs.Add(v.user_id, v.login)
            End If
            chan.existingLogins.Add(v.login, v.user_id)

            If chan.UnknownVs.Item(v.login).Value = True Then
                If Not chan.OnlineViewers.ContainsKey(v.login) Then chan.OnlineViewers.Add(v.login, v) 'Need to know if v updating is done automatically through reference | Looks like it did update automatically.
            Else
                accs2save.Add(v.login, v)
            End If
            chan.UnknownVs.TryRemove(v.login, New KeyValuePair(Of Viewer, Boolean)(v, vbNull))
        Next
        'Remove banned users
        For Each v In tempList
            If chan.OnlineViewers.ContainsKey(v.Key) Then
                chan.OnlineViewers.Remove(v.Key)
            End If
            If chan.existingLogins.ContainsKey(v.Key) Then
                chan.existingLogins.Remove(v.Key)
            End If
            If chan.existingIDs.ContainsKey(v.Value.Key.user_id) Then
                chan.existingIDs.Remove(v.Value.Key.user_id)
            End If
            chan.UnknownVs.TryRemove(v.Key, New KeyValuePair(Of Viewer, Boolean)(v.Value.Key, vbNull))
        Next
        chan._sql.SaveAccounts(accs2save)
    End Sub

    Public Function GetChatters(chan As Channel) As Dictionary(Of String, Viewer)
        Dim elapsed = Now.Subtract(lastChattersCheck)
        If elapsed < New TimeSpan(0, 0, 1, 0, 0) Then Return Nothing
        Dim json As String = Nothing
        Dim root As JToken
        Dim url = "http://tmi.twitch.tv/group/user/" & chan.vCaster.login & "/chatters"
        json = APICall(url, chan.vCaster.oauth, "GetChatters")
        lastChattersCheck = Now
        If IsNothing(json) Then
            Return Nothing
        End If
        root = JToken.Parse(json)
        chan.OnlineCount = root("chatter_count")
        Dim viewers As New Dictionary(Of String, Viewer)
        For Each user As String In root("chatters")("vips")
            Dim v As New Viewer
            v.vip = True
            v.login = user
            viewers.Add(v.login, v)
        Next

        For Each user As String In root("chatters")("broadcaster")
            Dim v As New Viewer
            v.login = user
            viewers.Add(v.login, v)
        Next

        For Each user As String In root("chatters")("moderators")
            Dim v As New Viewer
            v._mod = True
            v.login = user
            viewers.Add(v.login, v)
        Next

        For Each user As String In root("chatters")("staff")
            Dim v As New Viewer
            v.staff = True
            v.login = user
            viewers.Add(v.login, v)
        Next

        For Each user As String In root("chatters")("admins")
            Dim v As New Viewer
            v.admin = True
            v.login = user
            viewers.Add(v.login, v)
        Next

        For Each user As String In root("chatters")("global_mods")
            Dim v As New Viewer
            v.global_mod = True
            v.login = user
            viewers.Add(v.login, v)
        Next

        For Each user As String In root("chatters")("viewers")
            Dim v As New Viewer
            v.login = user
            viewers.Add(v.login, v)
        Next

        Return viewers

    End Function


End Class
