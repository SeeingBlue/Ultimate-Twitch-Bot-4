
Public Class frmOmlineAccounts
    Private chan As Channel
    Private viewerlist As New List(Of Viewer)

    Sub New(_chan As Channel)

        ' This call is required by the designer.
        InitializeComponent()
        chan = _chan
        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private Sub frmAccounts_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        RefreshViewerList()
    End Sub

    Private Sub lstViewers_RetrieveVirtualItem(sender As Object, e As RetrieveVirtualItemEventArgs) Handles lstViewers.RetrieveVirtualItem
        Dim values As Viewer = viewerlist.ElementAt(e.ItemIndex)
        Dim item As New ListViewItem(values.login.ToString)
        Dim vData() As String = {values.display_name, values.Currency, values.LiveTime.ToString, values.OfflineTime.ToString, values.HostingTime.ToString, values.type, values._mod, values.subscriber, values.vip, values.bits, values.follower, values.prime, values.turbo, values.Donations}
        item.SubItems.AddRange(vData)
        e.Item = item
    End Sub

    Private Sub lstViewers_ColumnClick(sender As Object, e As ColumnClickEventArgs) Handles lstViewers.ColumnClick
        Dim tempAccounts As New List(Of Viewer)
        For Each acc In viewerlist
            tempAccounts.Add(acc)
        Next
        viewerlist.Clear()
        Dim sorted

        Select Case e.Column
            Case 0
                sorted = (From acc In tempAccounts Order By acc.login.ToString Ascending Select acc)
            Case 1
                sorted = (From acc In tempAccounts Order By acc.display_name Descending Select acc)
            Case 2
                sorted = (From acc In tempAccounts Order By acc.Currency Descending Select acc)
            Case 3
                sorted = (From acc In tempAccounts Order By acc.LiveTime Descending Select acc)
            Case 4
                sorted = (From acc In tempAccounts Order By acc.OfflineTime Descending Select acc)
            Case 5
                sorted = (From acc In tempAccounts Order By acc.HostingTime Descending Select acc)
            Case 6
                sorted = (From acc In tempAccounts Order By acc.type Descending Select acc)
            Case 7
                sorted = (From acc In tempAccounts Order By acc._mod Descending Select acc)
            Case 8
                sorted = (From acc In tempAccounts Order By acc.subscriber Descending Select acc)
            Case 9
                sorted = (From acc In tempAccounts Order By acc.vip Descending Select acc)
            Case 10
                sorted = (From acc In tempAccounts Order By acc.bits Descending Select acc)
            Case 11
                sorted = (From acc In tempAccounts Order By acc.follower Descending Select acc)
            Case 12
                sorted = (From acc In tempAccounts Order By acc.prime Descending Select acc)
            Case 13
                sorted = (From acc In tempAccounts Order By acc.turbo Descending Select acc)
            Case 14
                sorted = (From acc In tempAccounts Order By acc.Donations Descending Select acc)
            Case Else
                sorted = (From acc In tempAccounts Order By acc.login.ToString Ascending Select acc)
        End Select
        For Each acc In sorted
            viewerlist.Add(acc)
        Next
        lstViewers.VirtualListSize = viewerlist.Count
        lstViewers.Refresh()
    End Sub

    Private Sub RefreshViewerList()
        viewerlist.Clear()


        For Each v In chan.OnlineViewers.ToList
            '    If chkOnlineOnly.Checked = True Then
            '        If v.Value.Online = True Then viewerlist.Add(v.Value)
            '    Else
            viewerlist.Add(v.Value)
            '    End If
        Next


        lstViewers.VirtualListSize = viewerlist.Count
        lblCount.Text = viewerlist.Count
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        lstViewers.VirtualListSize = 0
        RefreshViewerList()
    End Sub
End Class