Public Class frmFreeDamped
    Dim damped As New DampedFreeVibration
    Private Sub frmFreeDamped_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        damped = New DampedFreeVibration(20, 0, 10, 0.2, 100)
        pgDampedFree.SelectedObject = damped
        damped.DrawGraph(Me.plot2D, dgvdamped)
    End Sub

    Private Sub pgDampedFree_PropertyValueChanged(s As Object, e As PropertyValueChangedEventArgs) Handles pgDampedFree.PropertyValueChanged
        damped.DrawGraph(Me.plot2D, dgvdamped)
    End Sub
End Class