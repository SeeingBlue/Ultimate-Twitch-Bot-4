
Public Class frmCommands
    Private Property chan As Channel
    Private Property activeCmd As Command
    Private Property _frmVariables As frmVariables
    Private Property activeTxtField As TextBox
    Sub New(_chan As Channel)
        chan = _chan
        ' This call is required by the designer.
        InitializeComponent()
        ' Add any initialization after the InitializeComponent() call.
        RefreshCmds()
        activeTxtField = txtDescription
    End Sub

    Private Sub RefreshCmds()
        lvCommands.Items.Clear()

        For Each cmd In chan.Commands
            Dim lvi As New ListViewItem
            lvi.Text = cmd.Key
            lvi.Group = lvCommands.Groups.Item(cmd.Value.Group)
            lvCommands.Items.Add(lvi)
        Next
    End Sub

    Public Sub ReceiveVar(v As String)
        activeTxtField.Text = activeTxtField.Text & "[" & v & "]"
    End Sub

    Private Sub lvCommands_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvCommands.SelectedIndexChanged
        If Not IsNothing(lvCommands.FocusedItem) Then
            Dim cmd As Command
            Dim focuseditemtext = lvCommands.FocusedItem.Text
            If chan.Commands.ContainsKey(focuseditemtext) Then
                cmd = chan.Commands.Item(focuseditemtext)
                chkEnabled.Checked = cmd.Enabled
                txtKeyword.Text = cmd.Keyword
                txtDescription.Text = cmd.Description
                txtpResponse.Text = cmd.PositiveResponse
                txtnResponse.Text = cmd.NegativeResponse
                txteResponse.Text = cmd.ErrorResponse
                numCooldown.Value = cmd.Cooldown.TotalSeconds
                numGlobalCd.Value = cmd.GlobalCooldown.TotalSeconds
                numCost.Value = cmd.Cost
                lbPerms.Items.Clear()

                For Each i In cmd.IndivPerms
                    lbPerms.Items.Add(i)
                Next
                activeCmd = cmd

                'If cmd.Group = 0 Or cmd.Group = 1 Then
                '    txtDescription.Enabled = False
                '    btnVariables.Enabled = True
                'Else
                '    txtDescription.Enabled = True
                '    btnVariables.Enabled = False
                'End If
            End If
        End If

    End Sub

    Private Sub btnVariables_Click(sender As Object, e As EventArgs) Handles btnVariables.Click
        If Not IsNothing(activeCmd) Then
            OpenVariables(activeCmd.Variables)
        Else
            Dim defaultVars As New List(Of String)
            For Each v In chan.Variables
                defaultVars.Add(v.Key)
            Next
            OpenVariables(defaultVars)
        End If
    End Sub

    Private Sub OpenVariables(v As List(Of String))
        If IsNothing(_frmVariables) OrElse _frmVariables.IsDisposed Then
            _frmVariables = New frmVariables(chan, v)
        End If
        _frmVariables.Show()
        _frmVariables.Focus()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        lvCommands.SelectedIndices.Clear()
        activeCmd = Nothing
        chkEnabled.Checked = True
        txtKeyword.Clear()
        txtDescription.Clear()
        txtDescription.Enabled = True
        txtpResponse.Clear()
        txtnResponse.Clear()
        txteResponse.Clear()
        numCooldown.Value = 0
        numGlobalCd.Value = 0
        numCost.Value = 0
        lbPerms.Items.Clear()
        btnVariables.Enabled = True
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If IsNothing(activeCmd) Then
            'New command, nothing selected.
            If txtKeyword.Text = "" Then Exit Sub
            For Each cmd In chan.Commands
                If cmd.Value.Keyword.ToLower = txtKeyword.Text.ToLower Then
                    MsgBox("Command keyword already exist." & vbNewLine & "Please choose a different keyword.", MsgBoxStyle.OkOnly, "Error")
                    Exit Sub
                End If
            Next
            Dim permsList As New List(Of String)
            For Each i In lbPerms.Items
                permsList.Add(i)
            Next
            chan.Commands.TryAdd(txtKeyword.Text, New Command(txtKeyword.Text, txtKeyword.Text, chkEnabled.Checked, txtDescription.Text, txtpResponse.Text, txtnResponse.Text, txteResponse.Text, New TimeSpan(0, 0, 0, numCooldown.Value), New TimeSpan(0, 0, 0, numGlobalCd.Value), numCost.Value, permsList, New List(Of String), 2, chan))
        Else
            'Updating existing command.
            Dim permsList As New List(Of String)
            For Each i In lbPerms.Items
                permsList.Add(i)
            Next
            Dim c As New Command(activeCmd._Name, txtKeyword.Text, chkEnabled.Checked, txtDescription.Text, txtpResponse.Text, txtnResponse.Text, txteResponse.Text, New TimeSpan(0, 0, 0, numCooldown.Value), New TimeSpan(0, 0, 0, numGlobalCd.Value), numCost.Value, permsList, activeCmd.Variables, activeCmd.Group, chan)
            chan.Commands.TryRemove(activeCmd.Keyword, activeCmd)
            chan.Commands.TryAdd(txtKeyword.Text, c)
        End If
        btnClear.PerformClick()
        RefreshCmds()
    End Sub

    Private Sub mnuLvDel_Click(sender As Object, e As EventArgs) Handles mnuLvDel.Click
        If Not IsNothing(lvCommands.FocusedItem) Then
            Dim c As Command = Nothing
            chan.Commands.TryRemove(lvCommands.FocusedItem.Text, c)
            c = Nothing
        End If
        RefreshCmds()
    End Sub

    Private Sub btnPermAdd_Click(sender As Object, e As EventArgs) Handles btnPermAdd.Click
        If Not txtPerms.Text = "" Then
            If chan.existingLogins.ContainsKey(txtPerms.Text.ToLower) Then
                If Not lbPerms.Items.Contains(txtPerms.Text.ToLower) Then
                    activeCmd.IndivPerms.Add(txtPerms.Text.ToLower)
                    lbPerms.Items.Add(txtPerms.Text.ToLower)
                    If chan.OnlineViewers.ContainsKey(txtPerms.Text.ToLower) Then
                        If Not chan.OnlineViewers.Item(txtPerms.Text.ToLower).CommandPerms.Contains(activeCmd.Keyword) Then chan.OnlineViewers.Item(txtPerms.Text.ToLower).CommandPerms.Add(activeCmd.Keyword)
                    End If
                End If
            Else
                MsgBox("Account not found.", MsgBoxStyle.OkCancel, "Error")
            End If
            txtPerms.Clear()
        End If
    End Sub

    Private Sub txtDescription_TextChanged(sender As Object, e As EventArgs) Handles txtDescription.GotFocus
        activeTxtField = txtDescription
    End Sub

    Private Sub txtpResponse_TextChanged(sender As Object, e As EventArgs) Handles txtpResponse.GotFocus
        activeTxtField = txtpResponse
    End Sub

    Private Sub txtnResponse_TextChanged(sender As Object, e As EventArgs) Handles txtnResponse.GotFocus
        activeTxtField = txtnResponse
    End Sub

    Private Sub txteResponse_TextChanged(sender As Object, e As EventArgs) Handles txteResponse.GotFocus
        activeTxtField = txteResponse
    End Sub

    Private Sub frmCommands_Load(sender As Object, e As EventArgs) Handles MyBase.Closing
        If IsNothing(_frmVariables) OrElse _frmVariables.IsDisposed Then
        Else
            _frmVariables.Close()
        End If
    End Sub
End Class

