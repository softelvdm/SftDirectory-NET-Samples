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
        Me.LabelFile = New System.Windows.Forms.Label()
        Me.SftDirectory4 = New Softelvdm.SftDirectoryNET.SftDirectory()
        Me.LabelSelection = New System.Windows.Forms.Label()
        Me.GroupOptions = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ComboView = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.ComboMenu = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.ComboHidden = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.ComboDarkMode = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.ComboHighContrast = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.ComboFileTypes = New System.Windows.Forms.ComboBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.ComboButtonLook = New System.Windows.Forms.ComboBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.ComboFlyby = New System.Windows.Forms.ComboBox()
        Me.CheckTreeFiles = New System.Windows.Forms.CheckBox()
        Me.CheckCheckBoxes = New System.Windows.Forms.CheckBox()
        Me.CheckThumbnails = New System.Windows.Forms.CheckBox()
        Me.CheckWordWrap = New System.Windows.Forms.CheckBox()
        Me.CheckNavigation = New System.Windows.Forms.CheckBox()
        Me.CheckReload = New System.Windows.Forms.CheckBox()
        Me.CheckFadeButtons = New System.Windows.Forms.CheckBox()
        Me.GroupDialogs = New System.Windows.Forms.GroupBox()
        Me.ButtonOpen = New System.Windows.Forms.Button()
        Me.ButtonSave = New System.Windows.Forms.Button()
        Me.ButtonFolder = New System.Windows.Forms.Button()
        Me.CheckDialogCheckBoxes = New System.Windows.Forms.CheckBox()
        Me.SftOpenFileDialog1 = New Softelvdm.SftDirectoryNET.SftOpenFileDialog()
        Me.SftSaveFileDialog1 = New Softelvdm.SftDirectoryNET.SftSaveFileDialog()
        Me.SftFolderDialog1 = New Softelvdm.SftDirectoryNET.SftFolderDialog()
        CType(Me.SftDirectoryAddressBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftDirectory2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftDirectory1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftDirectory3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftDirectory4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupOptions.SuspendLayout()
        Me.GroupDialogs.SuspendLayout()
        Me.SuspendLayout()
        '
        'SftDirectoryAddressBar1
        '
        Me.SftDirectoryAddressBar1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.SftDirectoryAddressBar1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.SftDirectoryAddressBar1.Contents = "<xml><Information Version=""3.0.0.0"" License=""DIR0000000"" LicenseKey=""599519182459" &
    "2480512"" ControlType=""SftDirectoryAddressBar"" /></xml>"
        Me.SftDirectoryAddressBar1.Directory = Me.SftDirectory2
        Me.SftDirectoryAddressBar1.Location = New System.Drawing.Point(12, 12)
        Me.SftDirectoryAddressBar1.Name = "SftDirectoryAddressBar1"
        Me.SftDirectoryAddressBar1.ShowNavigationButtons = True
        Me.SftDirectoryAddressBar1.ShowReloadButton = True
        Me.SftDirectoryAddressBar1.Size = New System.Drawing.Size(900, 30)
        Me.SftDirectoryAddressBar1.TabIndex = 0
        '
        'SftDirectory2
        '
        Me.SftDirectory2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.SftDirectory2.Contents = CType(resources.GetObject("SftDirectory2.Contents"), Softelvdm.SftDirectoryNET.ContentsClass)
        Me.SftDirectory2.LinkedTo = Me.SftDirectory1
        Me.SftDirectory2.Location = New System.Drawing.Point(278, 48)
        Me.SftDirectory2.Name = "SftDirectory2"
        Me.SftDirectory2.Size = New System.Drawing.Size(634, 452)
        Me.SftDirectory2.Style = Softelvdm.SftDirectoryNET.DirectoryStyleEnum.List
        Me.SftDirectory2.TabIndex = 2
        '
        'SftDirectory1
        '
        Me.SftDirectory1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.SftDirectory1.Contents = CType(resources.GetObject("SftDirectory1.Contents"), Softelvdm.SftDirectoryNET.ContentsClass)
        Me.SftDirectory1.Location = New System.Drawing.Point(12, 48)
        Me.SftDirectory1.Name = "SftDirectory1"
        Me.SftDirectory1.Size = New System.Drawing.Size(260, 452)
        Me.SftDirectory1.TabIndex = 1
        '
        'LabelFolder
        '
        Me.LabelFolder.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.LabelFolder.AutoSize = True
        Me.LabelFolder.Location = New System.Drawing.Point(9, 519)
        Me.LabelFolder.Name = "LabelFolder"
        Me.LabelFolder.Size = New System.Drawing.Size(39, 13)
        Me.LabelFolder.TabIndex = 3
        Me.LabelFolder.Text = "Fold&er:"
        '
        'SftDirectory3
        '
        Me.SftDirectory3.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.SftDirectory3.Contents = CType(resources.GetObject("SftDirectory3.Contents"), Softelvdm.SftDirectoryNET.ContentsClass)
        Me.SftDirectory3.Location = New System.Drawing.Point(60, 515)
        Me.SftDirectory3.Name = "SftDirectory3"
        Me.SftDirectory3.Size = New System.Drawing.Size(300, 23)
        Me.SftDirectory3.Style = Softelvdm.SftDirectoryNET.DirectoryStyleEnum.ComboTree
        Me.SftDirectory3.TabIndex = 4
        '
        'LabelFile
        '
        Me.LabelFile.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.LabelFile.AutoSize = True
        Me.LabelFile.Location = New System.Drawing.Point(380, 519)
        Me.LabelFile.Name = "LabelFile"
        Me.LabelFile.Size = New System.Drawing.Size(26, 13)
        Me.LabelFile.TabIndex = 5
        Me.LabelFile.Text = "F&ile:"
        '
        'SftDirectory4
        '
        Me.SftDirectory4.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.SftDirectory4.Contents = CType(resources.GetObject("SftDirectory4.Contents"), Softelvdm.SftDirectoryNET.ContentsClass)
        Me.SftDirectory4.Location = New System.Drawing.Point(420, 515)
        Me.SftDirectory4.Name = "SftDirectory4"
        Me.SftDirectory4.Root = Softelvdm.SftDirectoryNET.KnownFolderEnum.Documents
        Me.SftDirectory4.Size = New System.Drawing.Size(300, 23)
        Me.SftDirectory4.Style = Softelvdm.SftDirectoryNET.DirectoryStyleEnum.ComboList
        Me.SftDirectory4.TabIndex = 6
        '
        'LabelSelection
        '
        Me.LabelSelection.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LabelSelection.AutoEllipsis = True
        Me.LabelSelection.Location = New System.Drawing.Point(9, 550)
        Me.LabelSelection.Name = "LabelSelection"
        Me.LabelSelection.Size = New System.Drawing.Size(903, 58)
        Me.LabelSelection.TabIndex = 7
        Me.LabelSelection.Text = "Selected:"
        '
        'GroupOptions
        '
        Me.GroupOptions.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupOptions.Controls.Add(Me.Label1)
        Me.GroupOptions.Controls.Add(Me.ComboView)
        Me.GroupOptions.Controls.Add(Me.Label2)
        Me.GroupOptions.Controls.Add(Me.ComboMenu)
        Me.GroupOptions.Controls.Add(Me.Label3)
        Me.GroupOptions.Controls.Add(Me.ComboHidden)
        Me.GroupOptions.Controls.Add(Me.Label4)
        Me.GroupOptions.Controls.Add(Me.ComboDarkMode)
        Me.GroupOptions.Controls.Add(Me.Label5)
        Me.GroupOptions.Controls.Add(Me.ComboHighContrast)
        Me.GroupOptions.Controls.Add(Me.Label7)
        Me.GroupOptions.Controls.Add(Me.ComboFileTypes)
        Me.GroupOptions.Controls.Add(Me.Label8)
        Me.GroupOptions.Controls.Add(Me.ComboButtonLook)
        Me.GroupOptions.Controls.Add(Me.Label9)
        Me.GroupOptions.Controls.Add(Me.ComboFlyby)
        Me.GroupOptions.Controls.Add(Me.CheckTreeFiles)
        Me.GroupOptions.Controls.Add(Me.CheckCheckBoxes)
        Me.GroupOptions.Controls.Add(Me.CheckThumbnails)
        Me.GroupOptions.Controls.Add(Me.CheckWordWrap)
        Me.GroupOptions.Controls.Add(Me.CheckNavigation)
        Me.GroupOptions.Controls.Add(Me.CheckReload)
        Me.GroupOptions.Controls.Add(Me.CheckFadeButtons)
        Me.GroupOptions.Location = New System.Drawing.Point(924, 8)
        Me.GroupOptions.Name = "GroupOptions"
        Me.GroupOptions.Size = New System.Drawing.Size(244, 412)
        Me.GroupOptions.TabIndex = 8
        Me.GroupOptions.TabStop = False
        Me.GroupOptions.Text = "Options"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(10, 24)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(33, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "&View:"
        '
        'ComboView
        '
        Me.ComboView.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboView.FormattingEnabled = True
        Me.ComboView.Location = New System.Drawing.Point(100, 20)
        Me.ComboView.Name = "ComboView"
        Me.ComboView.Size = New System.Drawing.Size(132, 21)
        Me.ComboView.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(10, 51)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(75, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Context &menu:"
        '
        'ComboMenu
        '
        Me.ComboMenu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboMenu.FormattingEnabled = True
        Me.ComboMenu.Location = New System.Drawing.Point(100, 47)
        Me.ComboMenu.Name = "ComboMenu"
        Me.ComboMenu.Size = New System.Drawing.Size(132, 21)
        Me.ComboMenu.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(10, 78)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(71, 13)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "&Hidden items:"
        '
        'ComboHidden
        '
        Me.ComboHidden.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboHidden.FormattingEnabled = True
        Me.ComboHidden.Location = New System.Drawing.Point(100, 74)
        Me.ComboHidden.Name = "ComboHidden"
        Me.ComboHidden.Size = New System.Drawing.Size(132, 21)
        Me.ComboHidden.TabIndex = 5
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(10, 105)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(60, 13)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "&Dark mode:"
        '
        'ComboDarkMode
        '
        Me.ComboDarkMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboDarkMode.FormattingEnabled = True
        Me.ComboDarkMode.Location = New System.Drawing.Point(100, 101)
        Me.ComboDarkMode.Name = "ComboDarkMode"
        Me.ComboDarkMode.Size = New System.Drawing.Size(132, 21)
        Me.ComboDarkMode.TabIndex = 7
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(10, 132)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(73, 13)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Hi&gh contrast:"
        '
        'ComboHighContrast
        '
        Me.ComboHighContrast.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboHighContrast.FormattingEnabled = True
        Me.ComboHighContrast.Location = New System.Drawing.Point(100, 128)
        Me.ComboHighContrast.Name = "ComboHighContrast"
        Me.ComboHighContrast.Size = New System.Drawing.Size(132, 21)
        Me.ComboHighContrast.TabIndex = 9
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(10, 159)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(56, 13)
        Me.Label7.TabIndex = 10
        Me.Label7.Text = "File &types:"
        '
        'ComboFileTypes
        '
        Me.ComboFileTypes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboFileTypes.FormattingEnabled = True
        Me.ComboFileTypes.Location = New System.Drawing.Point(100, 155)
        Me.ComboFileTypes.Name = "ComboFileTypes"
        Me.ComboFileTypes.Size = New System.Drawing.Size(132, 21)
        Me.ComboFileTypes.TabIndex = 11
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(10, 186)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(64, 13)
        Me.Label8.TabIndex = 12
        Me.Label8.Text = "&Button look:"
        '
        'ComboButtonLook
        '
        Me.ComboButtonLook.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboButtonLook.FormattingEnabled = True
        Me.ComboButtonLook.Location = New System.Drawing.Point(100, 182)
        Me.ComboButtonLook.Name = "ComboButtonLook"
        Me.ComboButtonLook.Size = New System.Drawing.Size(132, 21)
        Me.ComboButtonLook.TabIndex = 13
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(10, 213)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(37, 13)
        Me.Label9.TabIndex = 14
        Me.Label9.Text = "&Flyby:"
        '
        'ComboFlyby
        '
        Me.ComboFlyby.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboFlyby.FormattingEnabled = True
        Me.ComboFlyby.Location = New System.Drawing.Point(100, 209)
        Me.ComboFlyby.Name = "ComboFlyby"
        Me.ComboFlyby.Size = New System.Drawing.Size(132, 21)
        Me.ComboFlyby.TabIndex = 15
        '
        'CheckTreeFiles
        '
        Me.CheckTreeFiles.AutoSize = True
        Me.CheckTreeFiles.Location = New System.Drawing.Point(13, 242)
        Me.CheckTreeFiles.Name = "CheckTreeFiles"
        Me.CheckTreeFiles.Size = New System.Drawing.Size(97, 17)
        Me.CheckTreeFiles.TabIndex = 16
        Me.CheckTreeFiles.Text = "Files in the t&ree"
        Me.CheckTreeFiles.UseVisualStyleBackColor = True
        '
        'CheckCheckBoxes
        '
        Me.CheckCheckBoxes.AutoSize = True
        Me.CheckCheckBoxes.Location = New System.Drawing.Point(13, 265)
        Me.CheckCheckBoxes.Name = "CheckCheckBoxes"
        Me.CheckCheckBoxes.Size = New System.Drawing.Size(86, 17)
        Me.CheckCheckBoxes.TabIndex = 17
        Me.CheckCheckBoxes.Text = "Check bo&xes"
        Me.CheckCheckBoxes.UseVisualStyleBackColor = True
        '
        'CheckThumbnails
        '
        Me.CheckThumbnails.AutoSize = True
        Me.CheckThumbnails.Checked = True
        Me.CheckThumbnails.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckThumbnails.Location = New System.Drawing.Point(13, 288)
        Me.CheckThumbnails.Name = "CheckThumbnails"
        Me.CheckThumbnails.Size = New System.Drawing.Size(80, 17)
        Me.CheckThumbnails.TabIndex = 18
        Me.CheckThumbnails.Text = "Th&umbnails"
        Me.CheckThumbnails.UseVisualStyleBackColor = True
        '
        'CheckWordWrap
        '
        Me.CheckWordWrap.AutoSize = True
        Me.CheckWordWrap.Location = New System.Drawing.Point(13, 311)
        Me.CheckWordWrap.Name = "CheckWordWrap"
        Me.CheckWordWrap.Size = New System.Drawing.Size(107, 17)
        Me.CheckWordWrap.TabIndex = 19
        Me.CheckWordWrap.Text = "&Wrap long names"
        Me.CheckWordWrap.UseVisualStyleBackColor = True
        '
        'CheckNavigation
        '
        Me.CheckNavigation.AutoSize = True
        Me.CheckNavigation.Checked = True
        Me.CheckNavigation.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckNavigation.Location = New System.Drawing.Point(13, 334)
        Me.CheckNavigation.Name = "CheckNavigation"
        Me.CheckNavigation.Size = New System.Drawing.Size(119, 17)
        Me.CheckNavigation.TabIndex = 20
        Me.CheckNavigation.Text = "&Navigation buttons"
        Me.CheckNavigation.UseVisualStyleBackColor = True
        '
        'CheckReload
        '
        Me.CheckReload.AutoSize = True
        Me.CheckReload.Checked = True
        Me.CheckReload.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckReload.Location = New System.Drawing.Point(13, 357)
        Me.CheckReload.Name = "CheckReload"
        Me.CheckReload.Size = New System.Drawing.Size(91, 17)
        Me.CheckReload.TabIndex = 21
        Me.CheckReload.Text = "Re&load button"
        Me.CheckReload.UseVisualStyleBackColor = True
        '
        'CheckFadeButtons
        '
        Me.CheckFadeButtons.AutoSize = True
        Me.CheckFadeButtons.Checked = True
        Me.CheckFadeButtons.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckFadeButtons.Location = New System.Drawing.Point(13, 380)
        Me.CheckFadeButtons.Name = "CheckFadeButtons"
        Me.CheckFadeButtons.Size = New System.Drawing.Size(88, 17)
        Me.CheckFadeButtons.TabIndex = 22
        Me.CheckFadeButtons.Text = "F&ade buttons"
        Me.CheckFadeButtons.UseVisualStyleBackColor = True
        '
        'GroupDialogs
        '
        Me.GroupDialogs.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupDialogs.Controls.Add(Me.ButtonOpen)
        Me.GroupDialogs.Controls.Add(Me.ButtonSave)
        Me.GroupDialogs.Controls.Add(Me.ButtonFolder)
        Me.GroupDialogs.Controls.Add(Me.CheckDialogCheckBoxes)
        Me.GroupDialogs.Location = New System.Drawing.Point(924, 426)
        Me.GroupDialogs.Name = "GroupDialogs"
        Me.GroupDialogs.Size = New System.Drawing.Size(244, 136)
        Me.GroupDialogs.TabIndex = 9
        Me.GroupDialogs.TabStop = False
        Me.GroupDialogs.Text = "Dialogs"
        '
        'ButtonOpen
        '
        Me.ButtonOpen.Location = New System.Drawing.Point(13, 20)
        Me.ButtonOpen.Name = "ButtonOpen"
        Me.ButtonOpen.Size = New System.Drawing.Size(218, 25)
        Me.ButtonOpen.TabIndex = 0
        Me.ButtonOpen.Text = "&Open File..."
        Me.ButtonOpen.UseVisualStyleBackColor = True
        '
        'ButtonSave
        '
        Me.ButtonSave.Location = New System.Drawing.Point(13, 50)
        Me.ButtonSave.Name = "ButtonSave"
        Me.ButtonSave.Size = New System.Drawing.Size(218, 25)
        Me.ButtonSave.TabIndex = 1
        Me.ButtonSave.Text = "&Save File..."
        Me.ButtonSave.UseVisualStyleBackColor = True
        '
        'ButtonFolder
        '
        Me.ButtonFolder.Location = New System.Drawing.Point(13, 80)
        Me.ButtonFolder.Name = "ButtonFolder"
        Me.ButtonFolder.Size = New System.Drawing.Size(218, 25)
        Me.ButtonFolder.TabIndex = 2
        Me.ButtonFolder.Text = "&Choose Folder..."
        Me.ButtonFolder.UseVisualStyleBackColor = True
        '
        'CheckDialogCheckBoxes
        '
        Me.CheckDialogCheckBoxes.AutoSize = True
        Me.CheckDialogCheckBoxes.Location = New System.Drawing.Point(13, 111)
        Me.CheckDialogCheckBoxes.Name = "CheckDialogCheckBoxes"
        Me.CheckDialogCheckBoxes.Size = New System.Drawing.Size(212, 17)
        Me.CheckDialogCheckBoxes.TabIndex = 3
        Me.CheckDialogCheckBoxes.Text = "Chec&k boxes in Open and Folder dialogs"
        Me.CheckDialogCheckBoxes.UseVisualStyleBackColor = True
        '
        'SftOpenFileDialog1
        '
        Me.SftOpenFileDialog1.Contents = "<xml><Information Version=""3.0.0.0"" License=""DIR0000000"" LicenseKey=""599519182459" &
    "2480512"" ControlType=""SftOpenFileDialog"" /></xml>"
        Me.SftOpenFileDialog1.Filter = "Text files (*.txt)|*.txt|Pictures (*.jpg;*.png)|*.jpg;*.png|All files (*.*)|*.*"
        Me.SftOpenFileDialog1.FilterIndex = 3
        Me.SftOpenFileDialog1.Multiselect = True
        '
        'SftSaveFileDialog1
        '
        Me.SftSaveFileDialog1.Contents = "<xml><Information Version=""3.0.0.0"" License=""DIR0000000"" LicenseKey=""599519182459" &
    "2480512"" ControlType=""SftSaveFileDialog"" /></xml>"
        Me.SftSaveFileDialog1.DefaultExt = "txt"
        Me.SftSaveFileDialog1.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*"
        '
        'SftFolderDialog1
        '
        Me.SftFolderDialog1.Contents = "<xml><Information Version=""3.0.0.0"" License=""DIR0000000"" LicenseKey=""599519182459" &
    "2480512"" ControlType=""SftFolderDialog"" /></xml>"
        Me.SftFolderDialog1.Description = "Choose a folder."
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1180, 620)
        Me.Controls.Add(Me.SftDirectoryAddressBar1)
        Me.Controls.Add(Me.SftDirectory1)
        Me.Controls.Add(Me.SftDirectory2)
        Me.Controls.Add(Me.LabelFolder)
        Me.Controls.Add(Me.SftDirectory3)
        Me.Controls.Add(Me.LabelFile)
        Me.Controls.Add(Me.SftDirectory4)
        Me.Controls.Add(Me.LabelSelection)
        Me.Controls.Add(Me.GroupOptions)
        Me.Controls.Add(Me.GroupDialogs)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimumSize = New System.Drawing.Size(900, 560)
        Me.Name = "Form1"
        Me.Text = "SftDirectory/NET 3.0 - Demo Sample"
        CType(Me.SftDirectoryAddressBar1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftDirectory2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftDirectory1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftDirectory3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftDirectory4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupOptions.ResumeLayout(False)
        Me.GroupOptions.PerformLayout()
        Me.GroupDialogs.ResumeLayout(False)
        Me.GroupDialogs.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents SftDirectoryAddressBar1 As Softelvdm.SftDirectoryNET.SftDirectoryAddressBar
    Friend WithEvents SftDirectory1 As Softelvdm.SftDirectoryNET.SftDirectory
    Friend WithEvents SftDirectory2 As Softelvdm.SftDirectoryNET.SftDirectory
    Friend WithEvents LabelFolder As System.Windows.Forms.Label
    Friend WithEvents SftDirectory3 As Softelvdm.SftDirectoryNET.SftDirectory
    Friend WithEvents LabelFile As System.Windows.Forms.Label
    Friend WithEvents SftDirectory4 As Softelvdm.SftDirectoryNET.SftDirectory
    Friend WithEvents LabelSelection As System.Windows.Forms.Label
    Friend WithEvents GroupOptions As System.Windows.Forms.GroupBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents ComboView As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents ComboMenu As System.Windows.Forms.ComboBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents ComboHidden As System.Windows.Forms.ComboBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents ComboDarkMode As System.Windows.Forms.ComboBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents ComboHighContrast As System.Windows.Forms.ComboBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents ComboFileTypes As System.Windows.Forms.ComboBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents ComboButtonLook As System.Windows.Forms.ComboBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents ComboFlyby As System.Windows.Forms.ComboBox
    Friend WithEvents CheckTreeFiles As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCheckBoxes As System.Windows.Forms.CheckBox
    Friend WithEvents CheckThumbnails As System.Windows.Forms.CheckBox
    Friend WithEvents CheckWordWrap As System.Windows.Forms.CheckBox
    Friend WithEvents CheckNavigation As System.Windows.Forms.CheckBox
    Friend WithEvents CheckReload As System.Windows.Forms.CheckBox
    Friend WithEvents CheckFadeButtons As System.Windows.Forms.CheckBox
    Friend WithEvents GroupDialogs As System.Windows.Forms.GroupBox
    Friend WithEvents ButtonOpen As System.Windows.Forms.Button
    Friend WithEvents ButtonSave As System.Windows.Forms.Button
    Friend WithEvents ButtonFolder As System.Windows.Forms.Button
    Friend WithEvents CheckDialogCheckBoxes As System.Windows.Forms.CheckBox
    Friend WithEvents SftOpenFileDialog1 As Softelvdm.SftDirectoryNET.SftOpenFileDialog
    Friend WithEvents SftSaveFileDialog1 As Softelvdm.SftDirectoryNET.SftSaveFileDialog
    Friend WithEvents SftFolderDialog1 As Softelvdm.SftDirectoryNET.SftFolderDialog

End Class
