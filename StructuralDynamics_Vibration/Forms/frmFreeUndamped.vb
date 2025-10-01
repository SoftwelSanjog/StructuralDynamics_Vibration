Public Class frmFreeUndamped
    Dim undamped As New UndampedFreeVibration

    Private Sub frmFreeUndamped_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        undamped = New UndampedFreeVibration(20, 0, 10, 100)
        pgUndampedFree.SelectedObject = undamped
        undamped.DrawGraph(Me.plot2D, dgvundamped)
    End Sub

    Private Sub pgUndampedFree_PropertyValueChanged(s As Object, e As PropertyValueChangedEventArgs) Handles pgUndampedFree.PropertyValueChanged
        undamped.DrawGraph(Me.plot2D, dgvundamped)
    End Sub

    'Private Sub tbT_ValueChanged(sender As Object, e As EventArgs) Handles tbT.ValueChanged
    '    lblT.Text = tbT.Value
    '    DrawGraph()
    'End Sub

    'Private Sub tbuo_ValueChanged(sender As Object, e As EventArgs) Handles tbuo.ValueChanged
    '    lbluo.Text = tbuo.Value
    '    DrawGraph()
    'End Sub

    'Private Sub tbvo_ValueChanged(sender As Object, e As EventArgs) Handles tbvo.ValueChanged
    '    lblvo.Text = tbvo.Value
    '    DrawGraph()
    'End Sub

    'Private Sub DrawGraph()
    '    undamped.uo = tbuo.Value
    '    undamped.vo = tbvo.Value
    '    undamped.TP = tbT.Value
    '    undamped.t = Val(txtt.Text)
    '    If tbT.Value = 0 OrElse txtt.Text = 0 Then Exit Sub
    '    undamped.DrawGraph(Me.plot2D, dgvundamped)
    'End Sub

    'Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
    '    DrawGraph()
    'End Sub

    'Private Sub txtt_Leave(sender As Object, e As EventArgs) Handles txtt.Leave
    '    If txtt.Text = String.Empty Then
    '        txtt.Text = 100 'Default value  
    '    End If
    'End Sub

    'Private Sub chkShowGrid_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowGrid.CheckedChanged
    '    undamped.showGrid = chkShowGrid.CheckState
    '    DrawGraph()
    'End Sub

End Class