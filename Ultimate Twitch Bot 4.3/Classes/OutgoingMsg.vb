Imports System.IO
Imports System.Text

Public Class CmdResponse
    Public Property Cmd As Command

    Sub New(_cmd As Command)
        Cmd = _cmd
    End Sub

End Class
