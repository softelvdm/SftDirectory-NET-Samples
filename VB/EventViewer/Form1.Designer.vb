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
        Me.SftDirectoryAddressBar1 = New Softelvdm.SftDirectoryNET.SftDirectoryAddressBar()
        Me.SftDirectory2 = New Softelvdm.SftDirectoryNET.SftDirectory()
        Me.SftDirectory1 = New Softelvdm.SftDirectoryNET.SftDirectory()
        Me.LabelFolder = New System.Windows.Forms.Label()
        Me.SftDirectory3 = New Softelvdm.SftDirectoryNET.SftDirectory()
        Me.CheckAllowChanges = New System.Windows.Forms.CheckBox()
        Me.CheckRefusePrograms = New System.Windows.Forms.CheckBox()
        Me.CheckHideTemporary = New System.Windows.Forms.CheckBox()
        Me.ButtonClear = New System.Windows.Forms.Button()
        Me.ListView1 = New System.Windows.Forms.ListView()
        Me.ColumnEvent = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnValues = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        CType(Me.SftDirectoryAddressBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftDirectory2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftDirectory1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftDirectory3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'SftDirectoryAddressBar1
        '
        Me.SftDirectoryAddressBar1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        Me.SftDirectoryAddressBar1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.SftDirectoryAddressBar1.Contents = "<xml><Information Version=""3.0.0.0"" License=""DIR0000000"" LicenseKey=""599519182459" &
    "2480512"" ControlType=""SftDirectoryAddressBar"" /></xml>"
        Me.SftDirectoryAddressBar1.Directory = Me.SftDirectory2
        Me.SftDirectoryAddressBar1.Location = New System.Drawing.Point(12, 12)
        Me.SftDirectoryAddressBar1.Name = "SftDirectoryAddressBar1"
        Me.SftDirectoryAddressBar1.ShowNavigationButtons = True
        Me.SftDirectoryAddressBar1.Size = New System.Drawing.Size(976, 30)
        Me.SftDirectoryAddressBar1.TabIndex = 0
        '
        'SftDirectory2
        '
        Me.SftDirectory2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        Me.SftDirectory2.Contents = CType(resources.GetObject("SftDirectory2.Contents"), Softelvdm.SftDirectoryNET.ContentsClass)
        Me.SftDirectory2.LinkedTo = Me.SftDirectory1
        Me.SftDirectory2.Location = New System.Drawing.Point(298, 48)
        Me.SftDirectory2.Name = "SftDirectory2"
        Me.SftDirectory2.Size = New System.Drawing.Size(690, 330)
        Me.SftDirectory2.Style = Softelvdm.SftDirectoryNET.DirectoryStyleEnum.List
        Me.SftDirectory2.TabIndex = 2
        '
        'SftDirectory1
        '
        Me.SftDirectory1.CheckBoxes = True
        Me.SftDirectory1.Contents = CType(resources.GetObject("SftDirectory1.Contents"), Softelvdm.SftDirectoryNET.ContentsClass)
        Me.SftDirectory1.Location = New System.Drawing.Point(12, 48)
        Me.SftDirectory1.Name = "SftDirectory1"
        Me.SftDirectory1.Size = New System.Drawing.Size(280, 330)
        Me.SftDirectory1.TabIndex = 1
        '
        'LabelFolder
        '
        Me.LabelFolder.AutoSize = True
        Me.LabelFolder.Location = New System.Drawing.Point(9, 395)
        Me.LabelFolder.Name = "LabelFolder"
        Me.LabelFolder.Size = New System.Drawing.Size(39, 13)
        Me.LabelFolder.TabIndex = 3
        Me.LabelFolder.Text = "F&older:"
        '
        'SftDirectory3
        '
        Me.SftDirectory3.Contents = CType(resources.GetObject("SftDirectory3.Contents"), Softelvdm.SftDirectoryNET.ContentsClass)
        Me.SftDirectory3.Location = New System.Drawing.Point(60, 391)
        Me.SftDirectory3.Name = "SftDirectory3"
        Me.SftDirectory3.Root = Softelvdm.SftDirectoryNET.KnownFolderEnum.ThisPC
        Me.SftDirectory3.Size = New System.Drawing.Size(300, 23)
        Me.SftDirectory3.Style = Softelvdm.SftDirectoryNET.DirectoryStyleEnum.ComboTree
        Me.SftDirectory3.TabIndex = 4
        '
        'CheckAllowChanges
        '
        Me.CheckAllowChanges.AutoSize = True
        Me.CheckAllowChanges.Location = New System.Drawing.Point(380, 393)
        Me.CheckAllowChanges.Name = "CheckAllowChanges"
        Me.CheckAllowChanges.Size = New System.Drawing.Size(113, 17)
        Me.CheckAllowChanges.TabIndex = 5
        Me.CheckAllowChanges.Text = "&Allow file changes"
        Me.CheckAllowChanges.UseVisualStyleBackColor = True
        '
        'CheckRefusePrograms
        '
        Me.CheckRefusePrograms.AutoSize = True
        Me.CheckRefusePrograms.Checked = True
        Me.CheckRefusePrograms.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckRefusePrograms.Location = New System.Drawing.Point(510, 393)
        Me.CheckRefusePrograms.Name = "CheckRefusePrograms"
        Me.CheckRefusePrograms.Size = New System.Drawing.Size(145, 17)
        Me.CheckRefusePrograms.TabIndex = 6
        Me.CheckRefusePrograms.Text = "&Refuse opening programs"
        Me.CheckRefusePrograms.UseVisualStyleBackColor = True
        '
        'CheckHideTemporary
        '
        Me.CheckHideTemporary.AutoSize = True
        Me.CheckHideTemporary.Location = New System.Drawing.Point(672, 393)
        Me.CheckHideTemporary.Name = "CheckHideTemporary"
        Me.CheckHideTemporary.Size = New System.Drawing.Size(135, 17)
        Me.CheckHideTemporary.TabIndex = 7
        Me.CheckHideTemporary.Text = "&Hide temporary files"
        Me.CheckHideTemporary.UseVisualStyleBackColor = True
        '
        'ButtonClear
        '
        Me.ButtonClear.Anchor = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        Me.ButtonClear.Location = New System.Drawing.Point(888, 389)
        Me.ButtonClear.Name = "ButtonClear"
        Me.ButtonClear.Size = New System.Drawing.Size(100, 25)
        Me.ButtonClear.TabIndex = 8
        Me.ButtonClear.Text = "&Clear Events"
        Me.ButtonClear.UseVisualStyleBackColor = True
        '
        'ListView1
        '
        Me.ListView1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        Me.ListView1.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnEvent, Me.ColumnValues})
        Me.ListView1.FullRowSelect = True
        Me.ListView1.HideSelection = False
        Me.ListView1.Location = New System.Drawing.Point(12, 424)
        Me.ListView1.Name = "ListView1"
        Me.ListView1.Size = New System.Drawing.Size(976, 284)
        Me.ListView1.TabIndex = 9
        Me.ListView1.UseCompatibleStateImageBehavior = False
        Me.ListView1.View = System.Windows.Forms.View.Details
        '
        'ColumnEvent
        '
        Me.ColumnEvent.Text = "Event"
        Me.ColumnEvent.Width = 300
        '
        'ColumnValues
        '
        Me.ColumnValues.Text = "Event Data"
        Me.ColumnValues.Width = 650
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1000, 720)
        Me.Controls.Add(Me.SftDirectoryAddressBar1)
        Me.Controls.Add(Me.SftDirectory1)
        Me.Controls.Add(Me.SftDirectory2)
        Me.Controls.Add(Me.LabelFolder)
        Me.Controls.Add(Me.SftDirectory3)
        Me.Controls.Add(Me.CheckAllowChanges)
        Me.Controls.Add(Me.CheckRefusePrograms)
        Me.Controls.Add(Me.CheckHideTemporary)
        Me.Controls.Add(Me.ButtonClear)
        Me.Controls.Add(Me.ListView1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.Text = "SftDirectory/NET 3.0 - Event Viewer"
        CType(Me.SftDirectoryAddressBar1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftDirectory2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftDirectory1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftDirectory3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents SftDirectoryAddressBar1 As Softelvdm.SftDirectoryNET.SftDirectoryAddressBar
    Friend WithEvents SftDirectory1 As Softelvdm.SftDirectoryNET.SftDirectory
    Friend WithEvents SftDirectory2 As Softelvdm.SftDirectoryNET.SftDirectory
    Friend WithEvents LabelFolder As System.Windows.Forms.Label
    Friend WithEvents SftDirectory3 As Softelvdm.SftDirectoryNET.SftDirectory
    Friend WithEvents CheckAllowChanges As System.Windows.Forms.CheckBox
    Friend WithEvents CheckRefusePrograms As System.Windows.Forms.CheckBox
    Friend WithEvents CheckHideTemporary As System.Windows.Forms.CheckBox
    Friend WithEvents ButtonClear As System.Windows.Forms.Button
    Friend WithEvents ListView1 As System.Windows.Forms.ListView
    Friend WithEvents ColumnEvent As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnValues As System.Windows.Forms.ColumnHeader

End Class
