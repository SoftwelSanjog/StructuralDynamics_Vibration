Public Class Generic
    Public Shared Function createImage(ByVal filename As String, ByVal plotsurface As NPlot.Windows.PlotSurface2D) As Boolean
        Try
            Dim bitmap As New Bitmap(plotsurface.Width, plotsurface.Height)
            plotsurface.DrawToBitmap(bitmap, New System.Drawing.Rectangle(Convert.ToInt32(plotsurface.Location.X),
                                                                       Convert.ToInt32(plotsurface.Location.Y),
                                                                       Convert.ToInt32(plotsurface.Width), Convert.ToInt32(plotsurface.Height)))
            bitmap.Save(filename)
            Return True
        Catch ex As Exception
            Return False
        End Try
        Return False
    End Function
End Class
