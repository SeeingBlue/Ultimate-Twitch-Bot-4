Imports System.Data.SQLite
Imports System.IO
Imports Newtonsoft.Json.Linq

Public Class SQL
    Private utbsettings As String
    Private chan As Channel

    Sub New(_chan As Channel)
        chan = _chan
        utbsettings = chan.UTBSettings
    End Sub

    Public Sub CreateAccountsDB()
        SQLiteConnection.CreateFile(utbsettings & "accounts.db")
        Dim sqLconnect As New SQLiteConnection
        Dim query As New SQLiteCommand()
        Dim sqLtransaction As SQLiteTransaction
        sqLconnect.ConnectionString = "Data Source=" & utbsettings & "accounts.db;Version=3;New=False;Compress=True;"
        sqLconnect.Open()
        query = sqLconnect.CreateCommand
        sqLtransaction = sqLconnect.BeginTransaction
        query.Transaction = sqLtransaction
        query.CommandText = "CREATE TABLE Accounts(Login TEXT PRIMARY KEY, DisplayName TEXT, UserID TEXT, Currency TEXT, LiveTime TEXT, OfflineTime TEXT, HostingTime TEXT, Type TEXT, Turbo TEXT, Mod TEXT, GlobalMod TEXT, Admin TEXT, Staff TEXT, Subscriber TEXT, Follower TEXT, VIP TEXT, Prime TEXT, Bits TEXT, Donations TEXT)"
        query.ExecuteNonQuery()
        sqLtransaction.Commit()
        sqLconnect.Close()
    End Sub

    'Used to populate existingLogins
    Public Function LoadExistingLogins() As Dictionary(Of String, Integer)
        Dim viewers As New Dictionary(Of String, Integer)
        Dim sqlConn As New SQLiteConnection
        Dim sqLdr As SQLiteDataReader
        Dim sqLstr As String = "Select Login, UserID FROM Accounts"
        Dim connection As String
        connection = "Data Source=" & utbsettings & "accounts.db;Version=3;New=False;Compress=True;"
        Dim sqLcmd As New SQLiteCommand
        sqlConn.ConnectionString = connection
        sqlConn.Open()
        sqLcmd.Connection = sqlConn
        sqLcmd.CommandText = sqLstr
        sqLdr = sqLcmd.ExecuteReader()
        While sqLdr.Read()
            viewers.Add(sqLdr(0), sqLdr(1))
        End While
        sqLdr.Close()
        sqlConn.Close()
        Return viewers
    End Function

    Public Function LoadExistingIDs() As Dictionary(Of Integer, String)
        Dim viewers As New Dictionary(Of Integer, String)
        Dim sqlConn As New SQLiteConnection
        Dim sqLdr As SQLiteDataReader
        Dim sqLstr As String = "Select Login, UserID FROM Accounts"
        Dim connection As String
        connection = "Data Source=" & utbsettings & "accounts.db;Version=3;New=False;Compress=True;"
        Dim sqLcmd As New SQLiteCommand
        sqlConn.ConnectionString = connection
        sqlConn.Open()
        sqLcmd.Connection = sqlConn
        sqLcmd.CommandText = sqLstr
        sqLdr = sqLcmd.ExecuteReader()
        While sqLdr.Read()
            viewers.Add(sqLdr(1), sqLdr(0))
        End While
        sqLdr.Close()
        sqlConn.Close()
        Return viewers
    End Function

    Public Sub SaveAccounts(dict As Dictionary(Of String, Viewer))
        Dim sqLconnect As New SQLiteConnection
        Dim sqLcommand As New SQLiteCommand()
        Dim sqLtransaction As SQLiteTransaction
        sqLconnect.ConnectionString = "Data Source=" & utbsettings & "accounts.db;Version=3;New=False;Compress=True;"
        sqLconnect.Open()
        sqLcommand = sqLconnect.CreateCommand
        sqLtransaction = sqLconnect.BeginTransaction
        sqLcommand.Transaction = sqLtransaction
        For Each v In dict.ToList
            If chan.UnknownVs.ContainsKey(v.Value.login) Then Continue For
            If v.Value.user_id = 0 Then MsgBox("0 found")
            sqLcommand.CommandText = String.Format("INSERT into Accounts (Login, DisplayName, UserID, Currency, LiveTime, OfflineTime, HostingTime, Type, Turbo, Mod, GlobalMod, Admin, Staff, Subscriber, Follower, VIP, Prime, Bits, Donations) values('{0}', '{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', '{9}', '{10}', '{11}', '{12}', '{13}', '{14}', '{15}', '{16}', '{17}', '{18}') ON CONFLICT(Login) DO UPDATE SET DisplayName=excluded.DisplayName, Currency=excluded.Currency, LiveTime=excluded.LiveTime, OfflineTime=excluded.OfflineTime, HostingTime=excluded.HostingTime, Type=excluded.Type, Turbo=excluded.Turbo, Mod=excluded.Mod, GlobalMod=excluded.GlobalMod, Admin=excluded.Admin, Staff=excluded.Staff, Subscriber=excluded.Subscriber, Follower=excluded.Follower, VIP=excluded.VIP, Prime=excluded.Prime, Bits=excluded.Bits, Donations=excluded.Donations", v.Value.login, v.Value.display_name, v.Value.user_id, v.Value.Currency, v.Value.LiveTime, v.Value.OfflineTime, v.Value.HostingTime, v.Value.type, v.Value.turbo, v.Value._mod, v.Value.global_mod, v.Value.admin, v.Value.staff, v.Value.subscriber, v.Value.follower, v.Value.vip, v.Value.prime, v.Value.bits, v.Value.Donations)
            sqLcommand.ExecuteNonQuery()
        Next
        sqLtransaction.Commit()
        sqLconnect.Close()
    End Sub

    Public Sub SaveAccount(v As Viewer)
        If chan.UnknownVs.ContainsKey(v.login) Then Exit Sub
        If v.user_id = 0 Then MsgBox("0 found")
        Dim sqLconnect As New SQLiteConnection
        Dim sqLcommand As New SQLiteCommand()
        Dim sqLtransaction As SQLiteTransaction
        sqLconnect.ConnectionString = "Data Source=" & utbsettings & "accounts.db;Version=3;New=False;Compress=True;"
        sqLconnect.Open()
        sqLcommand = sqLconnect.CreateCommand
        sqLtransaction = sqLconnect.BeginTransaction
        sqLcommand.Transaction = sqLtransaction
        sqLcommand.CommandText = String.Format("INSERT into Accounts (Login, DisplayName, UserID, Currency, LiveTime, OfflineTime, HostingTime, Type, Turbo, Mod, GlobalMod, Admin, Staff, Subscriber, Follower, VIP, Prime, Bits, Donations) values('{0}', '{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', '{9}', '{10}', '{11}', '{12}', '{13}', '{14}', '{15}', '{16}', '{17}', '{18}') ON CONFLICT(Login) DO UPDATE SET DisplayName=excluded.DisplayName, Currency=excluded.Currency, LiveTime=excluded.LiveTime, OfflineTime=excluded.OfflineTime, HostingTime=excluded.HostingTime, Type=excluded.Type, Turbo=excluded.Turbo, Mod=excluded.Mod, GlobalMod=excluded.GlobalMod, Admin=excluded.Admin, Staff=excluded.Staff, Subscriber=excluded.Subscriber, Follower=excluded.Follower, VIP=excluded.VIP, Prime=excluded.Prime, Bits=excluded.Bits, Donations=excluded.Donations", v.login, v.display_name, v.user_id, v.Currency, v.LiveTime, v.OfflineTime, v.HostingTime, v.type, v.turbo, v._mod, v.global_mod, v.admin, v.staff, v.subscriber, v.follower, v.vip, v.prime, v.bits, v.Donations)
        sqLcommand.ExecuteNonQuery()
        sqLtransaction.Commit()
        sqLconnect.Close()
    End Sub

    Public Sub SaveSettings()
        Dim sqLconnect As New SQLiteConnection
        Dim sqLcommand As New SQLiteCommand()
        Dim sqLtransaction As SQLiteTransaction
        sqLconnect.ConnectionString = "Data Source=" & utbsettings & "settings.db;Version=3;New=False;Compress=True;"
        sqLconnect.Open()
        sqLcommand = sqLconnect.CreateCommand
        sqLtransaction = sqLconnect.BeginTransaction
        sqLcommand.Transaction = sqLtransaction
        sqLcommand.CommandText = "DELETE FROM Commands;"
        sqLcommand.ExecuteNonQuery()
        For Each cmd In chan.Commands
            Dim perms As String = ""
            Dim vars As String = ""
            Dim delimiter = ""
            For Each p In cmd.Value.IndivPerms
                perms += delimiter
                perms += p
                delimiter = ","
            Next
            delimiter = ""
            For Each v In cmd.Value.Variables
                vars += delimiter
                vars += v
                delimiter = ","
            Next
            sqLcommand.CommandText = "INSERT into Commands (Keyword, Name, Enabled, Description, NegativeResponse, PositiveResponse, ErrorResponse, Cooldown, GlobalCooldown, Cost, IndivPerms, Variables, _Group) values(@keyword, @name, @enabled, @description, @nresponse, @presponse, @eresponse, @cooldown, @gcooldown, @cost, @perms, @vars, @_group)"
            Dim param = New SQLiteParameter
            param.ParameterName = "@keyword"
            param.Value = cmd.Value.Keyword
            sqLcommand.Parameters.Add(param)

            param = New SQLiteParameter
            param.ParameterName = "@name"
            param.Value = cmd.Value._Name
            sqLcommand.Parameters.Add(param)

            param = New SQLiteParameter
            param.ParameterName = "@enabled"
            param.Value = cmd.Value.Enabled
            sqLcommand.Parameters.Add(param)

            param = New SQLiteParameter
            param.ParameterName = "@description"
            param.Value = cmd.Value.Description
            sqLcommand.Parameters.Add(param)

            param = New SQLiteParameter
            param.ParameterName = "@nresponse"
            param.Value = cmd.Value.NegativeResponse
            sqLcommand.Parameters.Add(param)

            param = New SQLiteParameter
            param.ParameterName = "@presponse"
            param.Value = cmd.Value.PositiveResponse
            sqLcommand.Parameters.Add(param)

            param = New SQLiteParameter
            param.ParameterName = "@eresponse"
            param.Value = cmd.Value.ErrorResponse
            sqLcommand.Parameters.Add(param)

            param = New SQLiteParameter
            param.ParameterName = "@cooldown"
            param.Value = cmd.Value.Cooldown
            sqLcommand.Parameters.Add(param)

            param = New SQLiteParameter
            param.ParameterName = "@gcooldown"
            param.Value = cmd.Value.GlobalCooldown
            sqLcommand.Parameters.Add(param)

            param = New SQLiteParameter
            param.ParameterName = "@cost"
            param.Value = cmd.Value.Cost
            sqLcommand.Parameters.Add(param)

            param = New SQLiteParameter
            param.ParameterName = "@perms"
            param.Value = perms
            sqLcommand.Parameters.Add(param)

            param = New SQLiteParameter
            param.ParameterName = "@vars"
            param.Value = vars
            sqLcommand.Parameters.Add(param)

            param = New SQLiteParameter
            param.ParameterName = "@_group"
            param.Value = cmd.Value.Group
            sqLcommand.Parameters.Add(param)

            sqLcommand.ExecuteNonQuery()
        Next

        sqLcommand.CommandText = "DELETE FROM Currency;"
        sqLcommand.ExecuteNonQuery()
        With chan.iCurrency
            sqLcommand.CommandText = String.Format("INSERT into Currency (Name, Online, Hosting, Offline, Donation, SubGift, Host, Raid, Follow, Sub, Bit, Chat) values(@name, {0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10})", .OnlineRate, .HostingRate, .OfflineRate, .DonationRate, .SubGiftRate, .HostRate, .RaidRate, .FollowRate, .SubRate, .BitRate, .ChatRate)
            Dim param = New SQLiteParameter
            param.ParameterName = "@name"
            param.Value = .CurrencyName
            sqLcommand.Parameters.Add(param)
        End With
        sqLcommand.ExecuteNonQuery()
        sqLtransaction.Commit()
        sqLconnect.Close()
    End Sub

    Public Sub CreateSettingsDB()
        SQLiteConnection.CreateFile(utbsettings & "settings.db")
        Dim sqLconnect As New SQLiteConnection
        Dim query As New SQLiteCommand()
        Dim sqLtransaction As SQLiteTransaction
        sqLconnect.ConnectionString = "Data Source=" & utbsettings & "settings.db;Version=3;New=False;Compress=True;"
        sqLconnect.Open()
        query = sqLconnect.CreateCommand
        sqLtransaction = sqLconnect.BeginTransaction
        query.Transaction = sqLtransaction
        query.CommandText = "CREATE TABLE Commands(Keyword TEXT PRIMARY KEY, Name TEXT, Enabled TEXT, Description TEXT, PositiveResponse TEXT, NegativeResponse TEXT, ErrorResponse TEXT, Cooldown TEXT, GlobalCooldown TEXT, Cost TEXT, IndivPerms TEXT, Variables TEXT, _Group TEXT)"
        query.ExecuteNonQuery()
        query.CommandText = "CREATE TABLE Currency(Name TEXT PRIMARY KEY, Online TEXT, Hosting TEXT, Offline TEXT, Donation TEXT, SubGift TEXT, Host TEXT, Raid TEXT, Follow TEXT, Sub TEXT, Bit TEXT, Chat TEXT )"
        query.ExecuteNonQuery()
        sqLtransaction.Commit()
        sqLconnect.Close()
    End Sub

    Public Sub LoadSettingsDB()
        LoadSQLCommands()
        LoadJsonVariables()
        LoadCurrency()
    End Sub

    Private Sub LoadJsonVariables()
        Dim json As String = My.Resources.variables
        Dim read = JObject.Parse(json).Children
        Dim jsonList As List(Of JToken) = read.Children().ToList
        Dim varList As List(Of JToken) = jsonList.Item(1).Children.Children.ToList
        For Each vars In varList
            chan.Variables.TryAdd(vars("Variable"), vars("Description"))
        Next
    End Sub

    Private Sub LoadSQLCommands()
        If CountCommands() = 0 Then 'No commands exist in SQL, load from Json
            Dim json As String = My.Resources.commands
            Dim read = JObject.Parse(json).Children
            Dim jsonList As List(Of JToken) = read.Children().ToList
            Dim cmdList As List(Of JToken) = jsonList.Item(1).Children.Children.ToList
            For Each cmds As JObject In cmdList
                'Dim vars As List(Of String) =
                Dim vars = ArrayToList(cmds("Variables"))
                Dim perms = ArrayToList(cmds("Perms"))
                Dim cmdName As String = cmds.Path.Split(".")(1)
                Dim c As New Command(cmdName, cmds("Keyword"), True, cmds("Description"), cmds("PositiveResponse"), cmds("NegativeResponse"), cmds("ErrorResponse"), New TimeSpan(0, 0, 0, cmds("Cooldown"), 0), New TimeSpan(0, 0, 0, cmds("GlobalCooldown"), 0), cmds("Cost"), perms, vars, cmds("Group"), chan)
                chan.Commands.TryAdd(c.Keyword, c)
            Next
        Else
            Dim sqlConn As New SQLiteConnection
            Dim sqLdr As SQLiteDataReader
            Dim sqLstr As String = "Select * FROM Commands"
            Dim connection As String
            connection = "Data Source=" & utbsettings & "settings.db;Version=3;New=False;Compress=True;"
            Dim sqLcmd As New SQLiteCommand
            sqlConn.ConnectionString = connection
            sqlConn.Open()
            sqLcmd.Connection = sqlConn
            sqLcmd.CommandText = sqLstr
            sqLdr = sqLcmd.ExecuteReader()
            While sqLdr.Read()
                'Dim stringified As List(Of List(Of String)) = buildNewCmd(sqLdr(9).split(","), sqLdr(10).split(","))
                Dim perms = ArrayToList(sqLdr(10).split(","))
                Dim vars = ArrayToList(sqLdr(11).split(","))
                Dim cmd As New Command(sqLdr(1), sqLdr(0), sqLdr(2), sqLdr(3), sqLdr(4), sqLdr(5), sqLdr(6), TimeSpan.Parse(sqLdr(7)), TimeSpan.Parse(sqLdr(8)), sqLdr(9), perms, vars, sqLdr(12), chan)
                chan.Commands.TryAdd(sqLdr(0), cmd)
            End While
            sqLdr.Close()
            sqlConn.Close()
        End If

    End Sub

    Private Sub LoadCurrency()
        Dim sqlConn As New SQLiteConnection
        Dim sqLdr As SQLiteDataReader
        Dim sqLstr As String = "Select * FROM Currency"
        Dim connection As String
        connection = "Data Source=" & utbsettings & "settings.db;Version=3;New=False;Compress=True;"
        Dim sqLcmd As New SQLiteCommand
        sqlConn.ConnectionString = connection
        sqlConn.Open()
        sqLcmd.Connection = sqlConn
        sqLcmd.CommandText = sqLstr
        sqLdr = sqLcmd.ExecuteReader()
        While sqLdr.Read()
            Dim cur As New Currency(sqLdr(0), sqLdr(1), sqLdr(2), sqLdr(3), sqLdr(4), sqLdr(5), sqLdr(6), sqLdr(7), sqLdr(8), sqLdr(9), sqLdr(10), sqLdr(11))
            chan.iCurrency = cur
        End While
        sqLdr.Close()
        sqlConn.Close()
    End Sub

    Private Function ArrayToList(jArray As Object) As List(Of String)
        Dim _list As New List(Of String)
        For Each name As String In jArray
            _list.Add(name)
        Next

        Return _list
    End Function

    Private Function CountCommands()
        Dim sqLconnect As New SQLiteConnection
        Dim query As New SQLiteCommand()
        Dim sqLtransaction As SQLiteTransaction
        sqLconnect.ConnectionString = "Data Source=" & utbsettings & "settings.db;Version=3;New=False;Compress=True;"
        sqLconnect.Open()
        query = sqLconnect.CreateCommand
        sqLtransaction = sqLconnect.BeginTransaction
        query.Transaction = sqLtransaction
        query.CommandText = "SELECT count ( * ) FROM Commands;"
        Dim result = query.ExecuteScalar
        sqLtransaction.Commit()
        sqLconnect.Close()
        Return result
    End Function

    Public Sub ResetColumn(column As String)
        Dim sqLconnect As New SQLiteConnection
        Dim sqLcommand As New SQLiteCommand()
        Dim sqLtransaction As SQLiteTransaction
        sqLconnect.ConnectionString = "Data Source=" & utbsettings & "accounts.db;Version=3;New=False;Compress=True;"
        sqLconnect.Open()
        sqLcommand = sqLconnect.CreateCommand
        sqLtransaction = sqLconnect.BeginTransaction
        sqLcommand.Transaction = sqLtransaction
        sqLcommand.CommandText = "UPDATE Accounts SET " & column & " = 'False';"
        sqLcommand.ExecuteNonQuery()
        sqLtransaction.Commit()
        sqLconnect.Close()
    End Sub

    Public Function GetKnownViewersIfColumnTrue(column As String) As List(Of Viewer)
        Dim sqlConn As New SQLiteConnection
        Dim sqLdr As SQLiteDataReader
        Dim sqLstr As String = "Select * FROM Accounts WHERE " & column & " = 'True'"
        Dim connection As String
        connection = "Data Source=" & utbsettings & "accounts.db;Version=3;New=False;Compress=True;"
        Dim sqLcmd As New SQLiteCommand
        Dim data As New List(Of Viewer)
        sqlConn.ConnectionString = connection
        sqlConn.Open()
        sqLcmd.Connection = sqlConn
        sqLcmd.CommandText = sqLstr
        sqLdr = sqLcmd.ExecuteReader()
        While sqLdr.Read()
            Dim v As New Viewer
            v.login = sqLdr(0).ToString
            v.display_name = sqLdr(1).ToString
            v.user_id = sqLdr(2)
            v.Currency = sqLdr(3)
            v.LiveTime = TimeSpan.Parse(sqLdr(4).ToString)
            v.OfflineTime = TimeSpan.Parse(sqLdr(5).ToString)
            v.HostingTime = TimeSpan.Parse(sqLdr(6).ToString)
            v.type = sqLdr(7).ToString
            v.turbo = sqLdr(8).ToString
            v._mod = sqLdr(9).ToString
            v.global_mod = sqLdr(10).ToString
            v.admin = sqLdr(11).ToString
            v.staff = sqLdr(12).ToString
            v.subscriber = sqLdr(13).ToString
            v.follower = sqLdr(14).ToString
            v.vip = sqLdr(15).ToString
            v.prime = sqLdr(16).ToString
            v.bits = sqLdr(17).ToString
            v.Donations = sqLdr(18)
            data.Add(v)
        End While
        sqLdr.Close()
        sqlConn.Close()
        Return data
    End Function

    Public Function GetKnownLoginsIfColumnTrue(column As String) As Dictionary(Of String, Boolean)
        Dim sqlConn As New SQLiteConnection
        Dim sqLdr As SQLiteDataReader
        Dim sqLstr As String = "Select * FROM Accounts WHERE " & column & " = 'True'"
        Dim connection As String
        connection = "Data Source=" & utbsettings & "accounts.db;Version=3;New=False;Compress=True;"
        Dim sqLcmd As New SQLiteCommand
        Dim data As New Dictionary(Of String, Boolean)
        sqlConn.ConnectionString = connection
        sqlConn.Open()
        sqLcmd.Connection = sqlConn
        sqLcmd.CommandText = sqLstr
        sqLdr = sqLcmd.ExecuteReader()
        While sqLdr.Read()
            data.Add(sqLdr(0).ToString, sqLdr.Item(column))
        End While
        sqLdr.Close()
        sqlConn.Close()
        Return data
    End Function

    Public Function GetKnownIDsIfColumnTrue(column As String) As Dictionary(Of String, Boolean)
        Dim sqlConn As New SQLiteConnection
        Dim sqLdr As SQLiteDataReader
        Dim sqLstr As String = "Select * FROM Accounts WHERE " & column & " = 'True'"
        Dim connection As String
        connection = "Data Source=" & utbsettings & "accounts.db;Version=3;New=False;Compress=True;"
        Dim sqLcmd As New SQLiteCommand
        Dim data As New Dictionary(Of String, Boolean)
        sqlConn.ConnectionString = connection
        sqlConn.Open()
        sqLcmd.Connection = sqlConn
        sqLcmd.CommandText = sqLstr
        sqLdr = sqLcmd.ExecuteReader()
        While sqLdr.Read()
            data.Add(sqLdr(2), sqLdr.Item(column))
        End While
        sqLdr.Close()
        sqlConn.Close()
        Return data
    End Function

    Public Function GetKnownCountIfColumnTrue(column As String)
        Dim sqLconnect As New SQLiteConnection
        Dim query As New SQLiteCommand()
        Dim sqLtransaction As SQLiteTransaction
        sqLconnect.ConnectionString = "Data Source=" & utbsettings & "accounts.db;Version=3;New=False;Compress=True;"
        sqLconnect.Open()
        query = sqLconnect.CreateCommand
        sqLtransaction = sqLconnect.BeginTransaction
        query.Transaction = sqLtransaction
        query.CommandText = "SELECT count ( * ) FROM Accounts WHERE " & column & " = 'True';"
        Dim result = query.ExecuteScalar
        sqLtransaction.Commit()
        sqLconnect.Close()
        Return result
    End Function

    'Currently only used by JOIN irc command
    Public Function LoadViewer(login As String) As Viewer
        Dim sqlConn As New SQLiteConnection
        Dim sqLdr As SQLiteDataReader
        Dim sqLstr As String = "Select * FROM Accounts WHERE Login = '" & login & "'"
        Dim connection As String
        connection = "Data Source=" & utbsettings & "accounts.db;Version=3;New=False;Compress=True;"
        Dim sqLcmd As New SQLiteCommand
        sqlConn.ConnectionString = connection
        sqlConn.Open()
        sqLcmd.Connection = sqlConn
        sqLcmd.CommandText = sqLstr
        sqLdr = sqLcmd.ExecuteReader()
        Dim v As New Viewer
        While sqLdr.Read()
            v.login = sqLdr(0).ToString
            v.display_name = sqLdr(1).ToString
            v.user_id = sqLdr(2)
            v.Currency = sqLdr(3)
            v.LiveTime = TimeSpan.Parse(sqLdr(4).ToString)
            v.OfflineTime = TimeSpan.Parse(sqLdr(5).ToString)
            v.HostingTime = TimeSpan.Parse(sqLdr(6).ToString)
            v.type = sqLdr(7).ToString
            v.turbo = sqLdr(8).ToString
            v._mod = sqLdr(9).ToString
            v.global_mod = sqLdr(10).ToString
            v.admin = sqLdr(11).ToString
            v.staff = sqLdr(12).ToString
            v.subscriber = sqLdr(13).ToString
            v.follower = sqLdr(14).ToString
            v.vip = sqLdr(15).ToString
            v.prime = sqLdr(16).ToString
            v.bits = sqLdr(17).ToString
            v.Donations = sqLdr(18)
        End While
        sqLdr.Close()
        sqlConn.Close()
        Return v
    End Function

    'Currently only used by 353 irc command & ProcessChatterData(Hit a load limit of 1000)
    Public Function LoadViewers(logins As List(Of String)) As List(Of Viewer)
        Dim vList As New List(Of Viewer)
        Dim sqlConn As New SQLiteConnection
        Dim sqLdr As SQLiteDataReader
        Dim sb As New Text.StringBuilder
        Dim count As Integer
        Do While logins.Count > 0
            Dim delimiter As String = ""
            sb.Clear()
            count = 0
            For Each login In logins.ToList.Take(999)
                sb.Append(delimiter)
                sb.Append(login)
                delimiter = "' OR Login = '"
                logins.Remove(login)
                count += 1
            Next
            Dim sqLstr As String = "Select * FROM Accounts WHERE Login = '" & sb.ToString & "'"
            Dim connection As String
            connection = "Data Source=" & utbsettings & "accounts.db;Version=3;New=False;Compress=True;"
            Dim sqLcmd As New SQLiteCommand
            sqlConn.ConnectionString = connection
            sqlConn.Open()
            sqLcmd.Connection = sqlConn
            sqLcmd.CommandText = sqLstr
            sqLdr = sqLcmd.ExecuteReader()
            While sqLdr.Read()
                Dim v As New Viewer
                v.login = sqLdr(0).ToString
                v.display_name = sqLdr(1).ToString
                v.user_id = sqLdr(2)
                v.Currency = sqLdr(3)
                v.LiveTime = TimeSpan.Parse(sqLdr(4).ToString)
                v.OfflineTime = TimeSpan.Parse(sqLdr(5).ToString)
                v.HostingTime = TimeSpan.Parse(sqLdr(6).ToString)
                v.type = sqLdr(7).ToString
                v.turbo = sqLdr(8).ToString
                v._mod = sqLdr(9).ToString
                v.global_mod = sqLdr(10).ToString
                v.admin = sqLdr(11).ToString
                v.staff = sqLdr(12).ToString
                v.subscriber = sqLdr(13).ToString
                v.follower = sqLdr(14).ToString
                v.vip = sqLdr(15).ToString
                v.prime = sqLdr(16).ToString
                v.bits = sqLdr(17).ToString
                v.Donations = sqLdr(18)
                vList.Add(v)
            End While
            sqLdr.Close()
            sqlConn.Close()
        Loop
        Return vList
    End Function

    Public Sub DeleteViewer(login As String)
        Dim sqlConn As New SQLiteConnection
        Dim sqLdr As SQLiteDataReader
        Dim sqLstr As String = "Delete FROM Accounts WHERE Login = '" & login & "'"
        Dim connection As String
        connection = "Data Source=" & utbsettings & "accounts.db;Version=3;New=False;Compress=True;"
        Dim sqLcmd As New SQLiteCommand
        sqlConn.ConnectionString = connection
        sqlConn.Open()
        sqLcmd.Connection = sqlConn
        sqLcmd.CommandText = sqLstr
        sqLdr = sqLcmd.ExecuteReader()
    End Sub

    Public Function ReturnBoolean(cmd As String)
        Dim sqLconnect As New SQLiteConnection
        Dim query As New SQLiteCommand()
        Dim sqLtransaction As SQLiteTransaction
        sqLconnect.ConnectionString = "Data Source=" & utbsettings & "accounts.db;Version=3;New=False;Compress=True;"
        sqLconnect.Open()
        query = sqLconnect.CreateCommand
        sqLtransaction = sqLconnect.BeginTransaction
        query.Transaction = sqLtransaction
        query.CommandText = cmd
        Dim result = query.ExecuteScalar
        sqLtransaction.Commit()
        sqLconnect.Close()
        Return result
    End Function

End Class

