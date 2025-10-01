Public Class frmMain
    Private Sub UndampedToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UndampedToolStripMenuItem.Click
        For Each frm As Form In Me.MdiChildren
            frm.WindowState = 1
        Next
        For Each f In Me.MdiChildren
            If TypeOf (f) Is frmFreeUndamped Then
                f.WindowState = FormWindowState.Maximized
                f.Show()
                Exit Sub
            End If
        Next
        Dim oForm As New frmFreeUndamped
        oForm.MdiParent = Me
        oForm.WindowState = FormWindowState.Maximized
        oForm.Show()
    End Sub

    Private Sub DampedToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DampedToolStripMenuItem.Click
        For Each frm As Form In Me.MdiChildren
            frm.WindowState = FormWindowState.Minimized
        Next
        For Each f In Me.MdiChildren
            If TypeOf (f) Is frmFreeDamped Then
                f.WindowState = FormWindowState.Maximized
                f.Show()
                Exit Sub
            End If
        Next
        Dim oForm As New frmFreeDamped
        oForm.MdiParent = Me
        oForm.WindowState = FormWindowState.Maximized
        oForm.Show()
    End Sub

    Private Sub HelpToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HelpToolStripMenuItem.Click
        MsgBox("Vibration Response Curve. v.1.0.1 Second release" & vbCrLf & "Developed By: Er. Sanjog Shakya" & vbCrLf & "Masters in Earthquake Engineering " & vbCrLf & "Khwopa Engineering College")
    End Sub

    Private Sub UndampedToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles UndampedToolStripMenuItem1.Click
        For Each frm As Form In Me.MdiChildren
            frm.WindowState = FormWindowState.Minimized
        Next
        For Each f In Me.MdiChildren
            If TypeOf (f) Is frmForcedUndamped Then
                f.WindowState = FormWindowState.Maximized
                f.Show()
                Exit Sub
            End If
        Next
        Dim oForm As New frmForcedUndamped
        oForm.MdiParent = Me
        oForm.WindowState = FormWindowState.Maximized
        oForm.Show()
    End Sub

    Private Sub DampedVibrationComparisionToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DampedVibrationComparisionToolStripMenuItem.Click
        For Each frm As Form In Me.MdiChildren
            frm.WindowState = FormWindowState.Minimized
        Next
        For Each f In Me.MdiChildren
            If TypeOf (f) Is frmdampedfreecomparision Then
                f.WindowState = FormWindowState.Normal
                f.Show()
                Exit Sub
            End If
        Next
        Dim oForm As New frmdampedfreecomparision
        oForm.MdiParent = Me
        oForm.WindowState = FormWindowState.Normal
        oForm.Show()
    End Sub

    Private Sub UndampedFreeVibrationToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UndampedFreeVibrationToolStripMenuItem.Click

    End Sub

    Private Sub UndampedFreeVibrationToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles UndampedFreeVibrationToolStripMenuItem1.Click, DampedFreeVibrationToolStripMenuItem.Click,
            UndampedForcedVibrationToolStripMenuItem.Click, DampedForcedVibrationToolStripMenuItem.Click
        Dim objBrowser As New frmBrowser
        Dim menu As ToolStripMenuItem = sender
        Select Case menu.Tag
            Case "undampedfree"
                objBrowser.filename = "undampedfreevibration"
            Case "dampedfree"
                objBrowser.filename = "dampedfreevibration"
            Case "undampedforced"
                objBrowser.filename = "undampedforcedvibration"
            Case "dampedforced"
                objBrowser.filename = "dampedforcedvibration"
        End Select
        For Each frm As Form In Me.MdiChildren
            frm.WindowState = FormWindowState.Minimized
        Next
        With objBrowser
            .MdiParent = Me
            .WindowState = FormWindowState.Maximized
            .Show()
        End With
    End Sub

    Private Sub CascadeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CascadeToolStripMenuItem.Click
        Me.LayoutMdi(MdiLayout.Cascade)
    End Sub

    Private Sub TileVerticallyToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TileVerticallyToolStripMenuItem.Click
        Me.LayoutMdi(MdiLayout.TileVertical)
    End Sub

    Private Sub TileHorizontallyToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TileHorizontallyToolStripMenuItem.Click
        Me.LayoutMdi(MdiLayout.TileHorizontal)
    End Sub

    Private Sub CloseAllToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CloseAllToolStripMenuItem.Click
        For Each ChildForm In Me.MdiChildren
            ChildForm.Close()
        Next
    End Sub

    Private Sub DampedToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles DampedToolStripMenuItem1.Click
        For Each frm As Form In Me.MdiChildren
            frm.WindowState = FormWindowState.Minimized
        Next
        For Each f In Me.MdiChildren
            If TypeOf (f) Is frmDampedForced Then
                f.WindowState = FormWindowState.Maximized
                f.Show()
                Exit Sub
            End If
        Next
        Dim oForm As New frmDampedForced
        oForm.MdiParent = Me
        oForm.WindowState = FormWindowState.Maximized
        oForm.Show()
    End Sub

    Private Sub BrowserToolStripMenuItem_Click(sender As Object, e As EventArgs)

    End Sub

End Class
