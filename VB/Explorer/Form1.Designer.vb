<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.ButtonNewFolder = New System.Windows.Forms.ToolStripButton()
        Me.ButtonCut = New System.Windows.Forms.ToolStripButton()
        Me.ButtonCopy = New System.Windows.Forms.ToolStripButton()
        Me.ButtonPaste = New System.Windows.Forms.ToolStripButton()
        Me.ButtonDelete = New System.Windows.Forms.ToolStripButton()
        Me.ButtonRename = New System.Windows.Forms.ToolStripButton()
        Me.ButtonProperties = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.ButtonView = New System.Windows.Forms.ToolStripDropDownButton()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.ButtonTopFolder = New System.Windows.Forms.ToolStripButton()
        Me.SftDirectoryAddressBar1 = New Softelvdm.SftDirectoryNET.SftDirectoryAddressBar()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.SftDirectory1 = New Softelvdm.SftDirectoryNET.SftDirectory()
        Me.SftDirectory2 = New Softelvdm.SftDirectoryNET.SftDirectory()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.LabelStatus = New System.Windows.Forms.ToolStripStatusLabel()
        Me.SftFolderDialog1 = New Softelvdm.SftDirectoryNET.SftFolderDialog()
        Me.ToolStrip1.SuspendLayout()
        CType(Me.SftDirectoryAddressBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.SftDirectory1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftDirectory2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.StatusStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'ToolStrip1
        '
        Me.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ButtonNewFolder, Me.ButtonCut, Me.ButtonCopy, Me.ButtonPaste, Me.ButtonDelete, Me.ButtonRename, Me.ButtonProperties, Me.ToolStripSeparator1, Me.ButtonView, Me.ToolStripSeparator2, Me.ButtonTopFolder})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(900, 25)
        Me.ToolStrip1.TabIndex = 0
        '
        'ButtonNewFolder
        '
        Me.ButtonNewFolder.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ButtonNewFolder.Name = "ButtonNewFolder"
        Me.ButtonNewFolder.Size = New System.Drawing.Size(70, 22)
        Me.ButtonNewFolder.Text = "&New folder"
        '
        'ButtonCut
        '
        Me.ButtonCut.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ButtonCut.Name = "ButtonCut"
        Me.ButtonCut.Size = New System.Drawing.Size(30, 22)
        Me.ButtonCut.Text = "Cu&t"
        '
        'ButtonCopy
        '
        Me.ButtonCopy.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ButtonCopy.Name = "ButtonCopy"
        Me.ButtonCopy.Size = New System.Drawing.Size(39, 22)
        Me.ButtonCopy.Text = "&Copy"
        '
        'ButtonPaste
        '
        Me.ButtonPaste.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ButtonPaste.Name = "ButtonPaste"
        Me.ButtonPaste.Size = New System.Drawing.Size(39, 22)
        Me.ButtonPaste.Text = "&Paste"
        '
        'ButtonDelete
        '
        Me.ButtonDelete.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ButtonDelete.Name = "ButtonDelete"
        Me.ButtonDelete.Size = New System.Drawing.Size(44, 22)
        Me.ButtonDelete.Text = "&Delete"
        '
        'ButtonRename
        '
        Me.ButtonRename.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ButtonRename.Name = "ButtonRename"
        Me.ButtonRename.Size = New System.Drawing.Size(54, 22)
        Me.ButtonRename.Text = "&Rename"
        '
        'ButtonProperties
        '
        Me.ButtonProperties.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ButtonProperties.Name = "ButtonProperties"
        Me.ButtonProperties.Size = New System.Drawing.Size(64, 22)
        Me.ButtonProperties.Text = "Pr&operties"
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 25)
        '
        'ButtonView
        '
        Me.ButtonView.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ButtonView.Name = "ButtonView"
        Me.ButtonView.Size = New System.Drawing.Size(45, 22)
        Me.ButtonView.Text = "&View"
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 25)
        '
        'ButtonTopFolder
        '
        Me.ButtonTopFolder.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ButtonTopFolder.Name = "ButtonTopFolder"
        Me.ButtonTopFolder.Size = New System.Drawing.Size(73, 22)
        Me.ButtonTopFolder.Text = "Top &folder..."
        '
        'SftDirectoryAddressBar1
        '
        Me.SftDirectoryAddressBar1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.SftDirectoryAddressBar1.Contents = "<xml><Information Version=""3.0.0.0"" License=""DIR0000000"" LicenseKey=""599519182459" &
    "2480512"" ControlType=""SftDirectoryAddressBar"" /></xml>"
        Me.SftDirectoryAddressBar1.Directory = Me.SftDirectory2
        Me.SftDirectoryAddressBar1.Dock = System.Windows.Forms.DockStyle.Top
        Me.SftDirectoryAddressBar1.Location = New System.Drawing.Point(0, 25)
        Me.SftDirectoryAddressBar1.Name = "SftDirectoryAddressBar1"
        Me.SftDirectoryAddressBar1.ShowNavigationButtons = True
        Me.SftDirectoryAddressBar1.Size = New System.Drawing.Size(900, 30)
        Me.SftDirectoryAddressBar1.TabIndex = 1
        '
        'SplitContainer1
        '
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 55)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.SftDirectory1)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SftDirectory2)
        Me.SplitContainer1.Size = New System.Drawing.Size(900, 473)
        Me.SplitContainer1.SplitterDistance = 260
        Me.SplitContainer1.TabIndex = 2
        '
        'SftDirectory1
        '
        Me.SftDirectory1.AllowDelete = True
        Me.SftDirectory1.AllowDrop = True
        Me.SftDirectory1.AllowNewFolder = True
        Me.SftDirectory1.AllowPaste = True
        Me.SftDirectory1.AllowProperties = True
        Me.SftDirectory1.AllowRename = True
        Me.SftDirectory1.Contents = CType(resources.GetObject("SftDirectory1.Contents"), Softelvdm.SftDirectoryNET.ContentsClass)
        Me.SftDirectory1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SftDirectory1.Location = New System.Drawing.Point(0, 0)
        Me.SftDirectory1.Name = "SftDirectory1"
        Me.SftDirectory1.Size = New System.Drawing.Size(260, 473)
        Me.SftDirectory1.TabIndex = 0
        '
        'SftDirectory2
        '
        Me.SftDirectory2.AllowDelete = True
        Me.SftDirectory2.AllowDrop = True
        Me.SftDirectory2.AllowNewFolder = True
        Me.SftDirectory2.AllowPaste = True
        Me.SftDirectory2.AllowProperties = True
        Me.SftDirectory2.AllowRename = True
        Me.SftDirectory2.Contents = CType(resources.GetObject("SftDirectory2.Contents"), Softelvdm.SftDirectoryNET.ContentsClass)
        Me.SftDirectory2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SftDirectory2.LinkedTo = Me.SftDirectory1
        Me.SftDirectory2.Location = New System.Drawing.Point(0, 0)
        Me.SftDirectory2.Name = "SftDirectory2"
        Me.SftDirectory2.Size = New System.Drawing.Size(636, 473)
        Me.SftDirectory2.Style = Softelvdm.SftDirectoryNET.DirectoryStyleEnum.List
        Me.SftDirectory2.TabIndex = 0
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.LabelStatus})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 528)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(900, 22)
        Me.StatusStrip1.TabIndex = 3
        '
        'LabelStatus
        '
        Me.LabelStatus.Name = "LabelStatus"
        Me.LabelStatus.Size = New System.Drawing.Size(885, 17)
        Me.LabelStatus.Spring = True
        Me.LabelStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'SftFolderDialog1
        '
        Me.SftFolderDialog1.Contents = "<xml><Information Version=""3.0.0.0"" License=""DIR0000000"" LicenseKey=""599519182459" &
    "2480512"" ControlType=""SftFolderDialog"" /></xml>"
        Me.SftFolderDialog1.Description = "Choose the top folder of the tree."
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(900, 550)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Controls.Add(Me.SftDirectoryAddressBar1)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.Text = "SftDirectory/NET 3.0 - Explorer"
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        CType(Me.SftDirectoryAddressBar1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.SftDirectory1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftDirectory2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents ButtonNewFolder As System.Windows.Forms.ToolStripButton
    Friend WithEvents ButtonCut As System.Windows.Forms.ToolStripButton
    Friend WithEvents ButtonCopy As System.Windows.Forms.ToolStripButton
    Friend WithEvents ButtonPaste As System.Windows.Forms.ToolStripButton
    Friend WithEvents ButtonDelete As System.Windows.Forms.ToolStripButton
    Friend WithEvents ButtonRename As System.Windows.Forms.ToolStripButton
    Friend WithEvents ButtonProperties As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents ButtonView As System.Windows.Forms.ToolStripDropDownButton
    Friend WithEvents ToolStripSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents ButtonTopFolder As System.Windows.Forms.ToolStripButton
    Friend WithEvents SftDirectoryAddressBar1 As Softelvdm.SftDirectoryNET.SftDirectoryAddressBar
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents SftDirectory1 As Softelvdm.SftDirectoryNET.SftDirectory
    Friend WithEvents SftDirectory2 As Softelvdm.SftDirectoryNET.SftDirectory
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents LabelStatus As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents SftFolderDialog1 As Softelvdm.SftDirectoryNET.SftFolderDialog

End Class
