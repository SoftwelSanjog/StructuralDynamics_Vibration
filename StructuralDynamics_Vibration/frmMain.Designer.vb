<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMain
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMain))
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.FileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExitToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.UndampedToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DampedToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DampedVibrationComparisionToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem2 = New System.Windows.Forms.ToolStripMenuItem()
        Me.UndampedToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.DampedToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.TheoryDerivationToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UndampedFreeVibrationToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UndampedFreeVibrationToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.DampedFreeVibrationToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ForcedVibrationToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UndampedForcedVibrationToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DampedForcedVibrationToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AboutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.HelpToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.WindowsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CascadeToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TileVerticallyToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TileHorizontallyToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CloseAllToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.BackColor = System.Drawing.SystemColors.Control
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FileToolStripMenuItem, Me.ToolStripMenuItem1, Me.ToolStripMenuItem2, Me.TheoryDerivationToolStripMenuItem, Me.AboutToolStripMenuItem, Me.WindowsToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Padding = New System.Windows.Forms.Padding(4, 2, 0, 2)
        Me.MenuStrip1.Size = New System.Drawing.Size(960, 24)
        Me.MenuStrip1.TabIndex = 3
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'FileToolStripMenuItem
        '
        Me.FileToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ExitToolStripMenuItem})
        Me.FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        Me.FileToolStripMenuItem.Size = New System.Drawing.Size(37, 20)
        Me.FileToolStripMenuItem.Text = "File"
        '
        'ExitToolStripMenuItem
        '
        Me.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        Me.ExitToolStripMenuItem.Size = New System.Drawing.Size(92, 22)
        Me.ExitToolStripMenuItem.Text = "&Exit"
        '
        'ToolStripMenuItem1
        '
        Me.ToolStripMenuItem1.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.UndampedToolStripMenuItem, Me.DampedToolStripMenuItem, Me.DampedVibrationComparisionToolStripMenuItem})
        Me.ToolStripMenuItem1.Name = "ToolStripMenuItem1"
        Me.ToolStripMenuItem1.Size = New System.Drawing.Size(92, 20)
        Me.ToolStripMenuItem1.Text = "Free Vibration"
        '
        'UndampedToolStripMenuItem
        '
        Me.UndampedToolStripMenuItem.Name = "UndampedToolStripMenuItem"
        Me.UndampedToolStripMenuItem.Size = New System.Drawing.Size(241, 22)
        Me.UndampedToolStripMenuItem.Text = "Undamped"
        '
        'DampedToolStripMenuItem
        '
        Me.DampedToolStripMenuItem.Name = "DampedToolStripMenuItem"
        Me.DampedToolStripMenuItem.Size = New System.Drawing.Size(241, 22)
        Me.DampedToolStripMenuItem.Text = "Damped"
        '
        'DampedVibrationComparisionToolStripMenuItem
        '
        Me.DampedVibrationComparisionToolStripMenuItem.Name = "DampedVibrationComparisionToolStripMenuItem"
        Me.DampedVibrationComparisionToolStripMenuItem.Size = New System.Drawing.Size(241, 22)
        Me.DampedVibrationComparisionToolStripMenuItem.Text = "Damped Vibration Comparision"
        '
        'ToolStripMenuItem2
        '
        Me.ToolStripMenuItem2.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.UndampedToolStripMenuItem1, Me.DampedToolStripMenuItem1})
        Me.ToolStripMenuItem2.Name = "ToolStripMenuItem2"
        Me.ToolStripMenuItem2.Size = New System.Drawing.Size(106, 20)
        Me.ToolStripMenuItem2.Text = "Forced Vibration"
        '
        'UndampedToolStripMenuItem1
        '
        Me.UndampedToolStripMenuItem1.Name = "UndampedToolStripMenuItem1"
        Me.UndampedToolStripMenuItem1.Size = New System.Drawing.Size(133, 22)
        Me.UndampedToolStripMenuItem1.Text = "Undamped"
        '
        'DampedToolStripMenuItem1
        '
        Me.DampedToolStripMenuItem1.Name = "DampedToolStripMenuItem1"
        Me.DampedToolStripMenuItem1.Size = New System.Drawing.Size(133, 22)
        Me.DampedToolStripMenuItem1.Text = "Damped"
        '
        'TheoryDerivationToolStripMenuItem
        '
        Me.TheoryDerivationToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.UndampedFreeVibrationToolStripMenuItem, Me.ForcedVibrationToolStripMenuItem})
        Me.TheoryDerivationToolStripMenuItem.Name = "TheoryDerivationToolStripMenuItem"
        Me.TheoryDerivationToolStripMenuItem.Size = New System.Drawing.Size(115, 20)
        Me.TheoryDerivationToolStripMenuItem.Text = "Theory/Derivation"
        '
        'UndampedFreeVibrationToolStripMenuItem
        '
        Me.UndampedFreeVibrationToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.UndampedFreeVibrationToolStripMenuItem1, Me.DampedFreeVibrationToolStripMenuItem})
        Me.UndampedFreeVibrationToolStripMenuItem.Name = "UndampedFreeVibrationToolStripMenuItem"
        Me.UndampedFreeVibrationToolStripMenuItem.Size = New System.Drawing.Size(161, 22)
        Me.UndampedFreeVibrationToolStripMenuItem.Text = "Free Vibration"
        '
        'UndampedFreeVibrationToolStripMenuItem1
        '
        Me.UndampedFreeVibrationToolStripMenuItem1.Name = "UndampedFreeVibrationToolStripMenuItem1"
        Me.UndampedFreeVibrationToolStripMenuItem1.Size = New System.Drawing.Size(209, 22)
        Me.UndampedFreeVibrationToolStripMenuItem1.Tag = "undampedfree"
        Me.UndampedFreeVibrationToolStripMenuItem1.Text = "Undamped Free Vibration"
        '
        'DampedFreeVibrationToolStripMenuItem
        '
        Me.DampedFreeVibrationToolStripMenuItem.Name = "DampedFreeVibrationToolStripMenuItem"
        Me.DampedFreeVibrationToolStripMenuItem.Size = New System.Drawing.Size(209, 22)
        Me.DampedFreeVibrationToolStripMenuItem.Tag = "dampedfree"
        Me.DampedFreeVibrationToolStripMenuItem.Text = "Damped Free Vibration"
        '
        'ForcedVibrationToolStripMenuItem
        '
        Me.ForcedVibrationToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.UndampedForcedVibrationToolStripMenuItem, Me.DampedForcedVibrationToolStripMenuItem})
        Me.ForcedVibrationToolStripMenuItem.Name = "ForcedVibrationToolStripMenuItem"
        Me.ForcedVibrationToolStripMenuItem.Size = New System.Drawing.Size(161, 22)
        Me.ForcedVibrationToolStripMenuItem.Text = "Forced Vibration"
        '
        'UndampedForcedVibrationToolStripMenuItem
        '
        Me.UndampedForcedVibrationToolStripMenuItem.Name = "UndampedForcedVibrationToolStripMenuItem"
        Me.UndampedForcedVibrationToolStripMenuItem.Size = New System.Drawing.Size(223, 22)
        Me.UndampedForcedVibrationToolStripMenuItem.Tag = "undampedforced"
        Me.UndampedForcedVibrationToolStripMenuItem.Text = "Undamped Forced Vibration"
        '
        'DampedForcedVibrationToolStripMenuItem
        '
        Me.DampedForcedVibrationToolStripMenuItem.Name = "DampedForcedVibrationToolStripMenuItem"
        Me.DampedForcedVibrationToolStripMenuItem.Size = New System.Drawing.Size(223, 22)
        Me.DampedForcedVibrationToolStripMenuItem.Tag = "dampedforced"
        Me.DampedForcedVibrationToolStripMenuItem.Text = "Damped Forced Vibration"
        '
        'AboutToolStripMenuItem
        '
        Me.AboutToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.HelpToolStripMenuItem})
        Me.AboutToolStripMenuItem.Name = "AboutToolStripMenuItem"
        Me.AboutToolStripMenuItem.Size = New System.Drawing.Size(52, 20)
        Me.AboutToolStripMenuItem.Text = "About"
        '
        'HelpToolStripMenuItem
        '
        Me.HelpToolStripMenuItem.Name = "HelpToolStripMenuItem"
        Me.HelpToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.HelpToolStripMenuItem.Text = "Version"
        '
        'WindowsToolStripMenuItem
        '
        Me.WindowsToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CascadeToolStripMenuItem, Me.TileVerticallyToolStripMenuItem, Me.TileHorizontallyToolStripMenuItem, Me.CloseAllToolStripMenuItem})
        Me.WindowsToolStripMenuItem.Name = "WindowsToolStripMenuItem"
        Me.WindowsToolStripMenuItem.Size = New System.Drawing.Size(68, 20)
        Me.WindowsToolStripMenuItem.Text = "&Windows"
        '
        'CascadeToolStripMenuItem
        '
        Me.CascadeToolStripMenuItem.Name = "CascadeToolStripMenuItem"
        Me.CascadeToolStripMenuItem.Size = New System.Drawing.Size(160, 22)
        Me.CascadeToolStripMenuItem.Text = "&Cascade"
        Me.CascadeToolStripMenuItem.Visible = False
        '
        'TileVerticallyToolStripMenuItem
        '
        Me.TileVerticallyToolStripMenuItem.Name = "TileVerticallyToolStripMenuItem"
        Me.TileVerticallyToolStripMenuItem.Size = New System.Drawing.Size(160, 22)
        Me.TileVerticallyToolStripMenuItem.Text = "Tile &Vertically"
        Me.TileVerticallyToolStripMenuItem.Visible = False
        '
        'TileHorizontallyToolStripMenuItem
        '
        Me.TileHorizontallyToolStripMenuItem.Name = "TileHorizontallyToolStripMenuItem"
        Me.TileHorizontallyToolStripMenuItem.Size = New System.Drawing.Size(160, 22)
        Me.TileHorizontallyToolStripMenuItem.Text = "Tile &Horizontally"
        Me.TileHorizontallyToolStripMenuItem.Visible = False
        '
        'CloseAllToolStripMenuItem
        '
        Me.CloseAllToolStripMenuItem.Name = "CloseAllToolStripMenuItem"
        Me.CloseAllToolStripMenuItem.Size = New System.Drawing.Size(160, 22)
        Me.CloseAllToolStripMenuItem.Text = "C&lose All"
        '
        'frmMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(960, 596)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.IsMdiContainer = True
        Me.Name = "frmMain"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Earthquake Engineering ~Developed By : Er. Sanjog Shakya (MEEQBATCH2074)"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AboutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents HelpToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents UndampedToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DampedToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem2 As ToolStripMenuItem
    Friend WithEvents UndampedToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents DampedToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents DampedVibrationComparisionToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TheoryDerivationToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents UndampedFreeVibrationToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents UndampedFreeVibrationToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents DampedFreeVibrationToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ForcedVibrationToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents UndampedForcedVibrationToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DampedForcedVibrationToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents WindowsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CascadeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TileVerticallyToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TileHorizontallyToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CloseAllToolStripMenuItem As ToolStripMenuItem
End Class
