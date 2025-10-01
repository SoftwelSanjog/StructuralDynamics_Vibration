Public Class frmBrowser
    Private mfilename As String
    Public Property filename As String
        Get
            Return mFilename
        End Get
        Set(value As String)
            mfilename = value
        End Set
    End Property
    Private Sub frmBrowser_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        WebBrowser1.Navigate("file:///" & Application.StartupPath & "\support\" & mfilename & ".htm")
    End Sub
End Class