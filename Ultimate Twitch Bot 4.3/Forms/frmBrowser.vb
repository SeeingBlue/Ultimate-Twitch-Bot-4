Public Class frmBrowser
    Private url As String
    Private bot As Boolean
    Private frm As frmTwitch

    Public Sub New(_url As String, _frm As frmTwitch, Optional _bot As Boolean = True) ', _sender As BotAccount)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        wb.Navigate(_url, "", Nothing, "Referer: https://www.twitch.tv/")
        url = _url
        bot = _bot
        frm = _frm
    End Sub

    Private Sub wb_DocumentCompleted(sender As Object, e As WebBrowserDocumentCompletedEventArgs) Handles wb.DocumentCompleted
        If url.Contains("id.twitch.tv/oauth2/authorize") Then
            If wb.Url.ToString.Contains("access_token") Then
                Dim token = Split(Split(wb.Url.ToString, "=", 2)(1), "&", 2)(0)
                If bot = True Then
                    frm.txtBotOauth.Text = token
                    Close()
                Else
                    frm.txtBroadcasterOauth.Text = token
                    Close()
                End If
            End If
        End If
    End Sub
End Class