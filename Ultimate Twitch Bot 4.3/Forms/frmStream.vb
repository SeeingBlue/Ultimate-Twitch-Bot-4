Imports CefSharp.WinForms
Imports CefSharp

Public Class frmStream
    Private WithEvents browser As ChromiumWebBrowser

    Public Sub New(chan As Channel)
        InitializeComponent()

        Dim settings As New CefSettings()
        CefSharp.Cef.Initialize(settings)

        browser = New ChromiumWebBrowser("https://www.twitch.tv/popout/" & chan.vCaster.login & "/chat?popout=") With {
            .Dock = DockStyle.Fill
        }
        panBrowser.Controls.Add(browser)

    End Sub
End Class