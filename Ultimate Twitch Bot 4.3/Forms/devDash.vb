Public Class devDash
    Dim chan As Channel

    Sub New(c As Channel)
        chan = c

        ' This call is required by the designer.
        InitializeComponent()
        'lstLogs.DataSource = chan._api.apiLogs
        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private Sub tmrMain_Tick(sender As Object, e As EventArgs) Handles tmrMain.Tick
        'elapsed += Now.Subtract(lastTick)
        'If elapsed > New TimeSpan(0, 0, 10) Then
        '    txtAPICalls.Text = API.GetInfo(1) * 6
        '    API.SetInfo(1, 0)
        '    elapsed = New TimeSpan(0)
        'End If
        txtLimit.Text = chan._api.lastLimit
        txtRemaining.Text = chan._api.lastRemaining
        txtGlobalIDList.Text = chan.UnknownVs.Count
        If lstLogs.SelectedIndex = lstLogs.Items.Count - 1 Then
            Dim filteredList As New List(Of String)
            If chkError.Checked = True Then
                For Each l In chan._api.apiLogs.ToList
                    If l.Contains("Error") Then
                        filteredList.Add(l)
                    End If
                Next
            End If
            If chkInfo.Checked = True Then
                For Each l In chan._api.apiLogs.ToList
                    If l.Contains("Info") Then
                        filteredList.Add(l)
                    End If
                Next
            End If
            lstLogs.DataSource = Nothing
            lstLogs.DataSource = filteredList
            'btnRefresh.PerformClick()
            lstLogs.TopIndex = lstLogs.Items.Count - 1
            lstLogs.SelectedIndex = lstLogs.Items.Count - 1
        End If
        'lastTick = Now
    End Sub
End Class