Public Class frmDampedForced
    Dim dampedforced As DampedForcedVibration
    Private Sub frmDampedForced_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dampedforced = New DampedForcedVibration(0, 50, 1, 10, 10, 2, 0.03, 10, 0.01)
        pgDampedForced.SelectedObject = dampedforced
        dampedforced.DrawGraph(Me.plot2D, dgvuforced)
    End Sub

    Private Sub pgDampedForced_PropertyValueChanged(s As Object, e As PropertyValueChangedEventArgs) Handles pgDampedForced.PropertyValueChanged
        dampedforced.DrawGraph(Me.plot2D, dgvuforced)
    End Sub
End Class