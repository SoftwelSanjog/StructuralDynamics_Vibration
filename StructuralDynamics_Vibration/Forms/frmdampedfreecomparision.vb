Public Class frmdampedfreecomparision
    Dim damped2percent As New DampedFreeVibration
    Dim damped5percent As New DampedFreeVibration
    Dim damped10percent As New DampedFreeVibration
    Dim damped20percent As New DampedFreeVibration
    Dim objPlot As NPlot.Windows.PlotSurface2D
    Dim id As Integer
    Private Sub initialize()
        damped2percent = New DampedFreeVibration(10, 10, 10, 0.02, 100)
        damped2percent.DrawGraph(plot2D_2)
        damped5percent = New DampedFreeVibration(10, 10, 10, 0.05, 100)
        damped5percent.DrawGraph(plot2D_5)
        damped10percent = New DampedFreeVibration(10, 10, 10, 0.1, 100)
        damped10percent.DrawGraph(plot2D_10)
        damped20percent = New DampedFreeVibration(10, 10, 10, 0.2, 100)
        damped20percent.DrawGraph(plot2D_20)
    End Sub
    Private Sub frmdampedfreecomparision_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        initialize()
    End Sub
    Private Sub PropertyGrid1_PropertyValueChanged(s As Object, e As PropertyValueChangedEventArgs) Handles PropertyGrid1.PropertyValueChanged
        If Equals(PropertyGrid1.SelectedObject, damped2percent) Then
            damped2percent.DrawGraph(plot2D_2)
        ElseIf Equals(PropertyGrid1.SelectedObject, damped5percent) Then
            damped5percent.DrawGraph(plot2D_5)
        ElseIf Equals(PropertyGrid1.SelectedObject, damped10percent) Then
            damped10percent.DrawGraph(plot2D_10)
        ElseIf Equals(PropertyGrid1.SelectedObject, damped20percent) Then
            damped20percent.DrawGraph(plot2D_20)
        End If
    End Sub
    Private Sub plot2D_1_Click(sender As Object, e As EventArgs) Handles plot2D_2.Click, plot2D_5.Click, plot2D_10.Click, plot2D_20.Click
        objPlot = sender
        Try
            Select Case objPlot.Tag
                Case "damped2percent"
                    id = 1
                    PropertyGrid1.SelectedObject = damped2percent
                Case "damped5percent"
                    id = 2
                    PropertyGrid1.SelectedObject = damped5percent
                Case "damped10percent"
                    id = 3
                    PropertyGrid1.SelectedObject = damped10percent
                Case "damped20percent"
                    id = 4
                    PropertyGrid1.SelectedObject = damped20percent
                Case Else
                    id = 0
            End Select
            PropertyGrid1.CommandsVisibleIfAvailable = True
        Catch ex As Exception

        End Try
    End Sub

    Private Sub SaveAsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveAsToolStripMenuItem.Click
        If id = 0 Then
            MsgBox("Please select the chart first.")
            Exit Sub
        End If
        Dim sfd As New SaveFileDialog
        sfd.Filter = "Jpeg(.jpg)|*.jpg|Bitmap(.bmp)|*.bmp"
        If sfd.ShowDialog() <> DialogResult.OK Then Exit Sub
        Dim filename As String = sfd.FileName
        If Generic.createImage(filename, objPlot) Then
            MsgBox("Image Saved as :" & filename)
        Else
            MsgBox("Something Error Occured")
        End If
    End Sub

End Class