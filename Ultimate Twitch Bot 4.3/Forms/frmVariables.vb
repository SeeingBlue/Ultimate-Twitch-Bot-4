Public Class frmVariables
    Private Property chan As Channel
    Private Property vars As List(Of String)
    Sub New(_chan As Channel, _vars As List(Of String))
        chan = _chan
        ' This call is required by the designer.
        InitializeComponent()
        For Each v In _vars
            lbVariables.Items.Add(v)
        Next
        ' Add any initialization after the InitializeComponent() call.

    End Sub
    Sub New(_chan As Channel)
        chan = _chan
        ' This call is required by the designer.
        InitializeComponent()
        For Each v In _vars
            lbVariables.Items.Add(v)
        Next
        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private Sub lbVariables_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lbVariables.SelectedIndexChanged
        txtDescription.Text = chan.Variables.Item(lbVariables.SelectedItem)
    End Sub
End Class