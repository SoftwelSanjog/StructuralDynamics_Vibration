Public Class frmForcedUndamped
    Dim undampedforced As New UndampedForcedVibration

    Private Sub frmForcedUndamped_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        undampedforced = New UndampedForcedVibration(0, 75, 1, 5, 50, 2, 10, 0.1)
        pgundampedforced.SelectedObject = undampedforced
        undampedforced.DrawGraph(Me.plot2D, dgvuforced)

    End Sub

    Private Sub pgundampedforced_PropertyValueChanged(s As Object, e As PropertyValueChangedEventArgs) Handles pgundampedforced.PropertyValueChanged
        undampedforced.DrawGraph(Me.plot2D, dgvuforced)
    End Sub

    Private Sub SaveAsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveAsToolStripMenuItem.Click
        Dim sfd As New SaveFileDialog
        sfd.Filter = "Jpeg(.jpg)|*.jpg|Bitmap(.bmp)|*.bmp"
        If sfd.ShowDialog() <> DialogResult.OK Then Exit Sub
        Dim filename As String = sfd.FileName
        If Generic.createImage(filename, plot2D) Then
            MsgBox("Image Saved as :" & filename, MsgBoxStyle.Information, "Save")
        Else
            MsgBox("Something Error Occured", MsgBoxStyle.Exclamation, "Error")
        End If
    End Sub
End Class