namespace DemoSample {
    partial class Form1 {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.sftDirectoryAddressBar1 = new Softelvdm.SftDirectoryNET.SftDirectoryAddressBar();
            this.sftDirectory2 = new Softelvdm.SftDirectoryNET.SftDirectory();
            this.sftDirectory1 = new Softelvdm.SftDirectoryNET.SftDirectory();
            this.labelFolder = new System.Windows.Forms.Label();
            this.sftDirectory3 = new Softelvdm.SftDirectoryNET.SftDirectory();
            this.labelFile = new System.Windows.Forms.Label();
            this.sftDirectory4 = new Softelvdm.SftDirectoryNET.SftDirectory();
            this.labelSelection = new System.Windows.Forms.Label();
            this.groupOptions = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.comboView = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.comboMenu = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.comboHidden = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.comboDarkMode = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.comboHighContrast = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.comboFileTypes = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.comboButtonLook = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.comboFlyby = new System.Windows.Forms.ComboBox();
            this.checkTreeFiles = new System.Windows.Forms.CheckBox();
            this.checkCheckBoxes = new System.Windows.Forms.CheckBox();
            this.checkThumbnails = new System.Windows.Forms.CheckBox();
            this.checkWordWrap = new System.Windows.Forms.CheckBox();
            this.checkNavigation = new System.Windows.Forms.CheckBox();
            this.checkReload = new System.Windows.Forms.CheckBox();
            this.checkFadeButtons = new System.Windows.Forms.CheckBox();
            this.groupDialogs = new System.Windows.Forms.GroupBox();
            this.buttonOpen = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonFolder = new System.Windows.Forms.Button();
            this.checkDialogCheckBoxes = new System.Windows.Forms.CheckBox();
            this.sftOpenFileDialog1 = new Softelvdm.SftDirectoryNET.SftOpenFileDialog();
            this.sftSaveFileDialog1 = new Softelvdm.SftDirectoryNET.SftSaveFileDialog();
            this.sftFolderDialog1 = new Softelvdm.SftDirectoryNET.SftFolderDialog();
            ((System.ComponentModel.ISupportInitialize)(this.sftDirectoryAddressBar1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDirectory2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDirectory1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDirectory3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDirectory4)).BeginInit();
            this.groupOptions.SuspendLayout();
            this.groupDialogs.SuspendLayout();
            this.SuspendLayout();
            //
            // sftDirectoryAddressBar1
            //
            this.sftDirectoryAddressBar1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.sftDirectoryAddressBar1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.sftDirectoryAddressBar1.Contents = "<xml><Information Version=\"3.0.0.0\" License=\"DIR0000000\" LicenseKey=\"599519182459" +
    "2480512\" ControlType=\"SftDirectoryAddressBar\" /></xml>";
            this.sftDirectoryAddressBar1.Directory = this.sftDirectory2;
            this.sftDirectoryAddressBar1.Location = new System.Drawing.Point(12, 12);
            this.sftDirectoryAddressBar1.Name = "sftDirectoryAddressBar1";
            this.sftDirectoryAddressBar1.ShowNavigationButtons = true;
            this.sftDirectoryAddressBar1.ShowReloadButton = true;
            this.sftDirectoryAddressBar1.Size = new System.Drawing.Size(900, 30);
            this.sftDirectoryAddressBar1.TabIndex = 0;
            //
            // sftDirectory2
            //
            this.sftDirectory2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.sftDirectory2.Contents = ((Softelvdm.SftDirectoryNET.ContentsClass)(resources.GetObject("sftDirectory2.Contents")));
            this.sftDirectory2.LinkedTo = this.sftDirectory1;
            this.sftDirectory2.Location = new System.Drawing.Point(278, 48);
            this.sftDirectory2.Name = "sftDirectory2";
            this.sftDirectory2.Size = new System.Drawing.Size(634, 452);
            this.sftDirectory2.Style = Softelvdm.SftDirectoryNET.DirectoryStyleEnum.List;
            this.sftDirectory2.TabIndex = 2;
            this.sftDirectory2.CheckStateChanged += new Softelvdm.SftDirectoryNET.ShellItemEventHandler(this.sftDirectory_CheckStateChanged);
            this.sftDirectory2.SelectionChanged += new System.EventHandler(this.sftDirectory2_SelectionChanged);
            //
            // sftDirectory1
            //
            this.sftDirectory1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.sftDirectory1.Contents = ((Softelvdm.SftDirectoryNET.ContentsClass)(resources.GetObject("sftDirectory1.Contents")));
            this.sftDirectory1.Location = new System.Drawing.Point(12, 48);
            this.sftDirectory1.Name = "sftDirectory1";
            this.sftDirectory1.Size = new System.Drawing.Size(260, 452);
            this.sftDirectory1.TabIndex = 1;
            this.sftDirectory1.CheckStateChanged += new Softelvdm.SftDirectoryNET.ShellItemEventHandler(this.sftDirectory_CheckStateChanged);
            //
            // labelFolder
            //
            this.labelFolder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelFolder.AutoSize = true;
            this.labelFolder.Location = new System.Drawing.Point(9, 519);
            this.labelFolder.Name = "labelFolder";
            this.labelFolder.Size = new System.Drawing.Size(39, 13);
            this.labelFolder.TabIndex = 3;
            this.labelFolder.Text = "Fold&er:";
            //
            // sftDirectory3
            //
            this.sftDirectory3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.sftDirectory3.Contents = ((Softelvdm.SftDirectoryNET.ContentsClass)(resources.GetObject("sftDirectory3.Contents")));
            this.sftDirectory3.Location = new System.Drawing.Point(60, 515);
            this.sftDirectory3.Name = "sftDirectory3";
            this.sftDirectory3.Size = new System.Drawing.Size(300, 23);
            this.sftDirectory3.Style = Softelvdm.SftDirectoryNET.DirectoryStyleEnum.ComboTree;
            this.sftDirectory3.TabIndex = 4;
            this.sftDirectory3.SelectionCommitted += new System.EventHandler(this.sftDirectory3_SelectionCommitted);
            //
            // labelFile
            //
            this.labelFile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelFile.AutoSize = true;
            this.labelFile.Location = new System.Drawing.Point(380, 519);
            this.labelFile.Name = "labelFile";
            this.labelFile.Size = new System.Drawing.Size(26, 13);
            this.labelFile.TabIndex = 5;
            this.labelFile.Text = "F&ile:";
            //
            // sftDirectory4
            //
            this.sftDirectory4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.sftDirectory4.Contents = ((Softelvdm.SftDirectoryNET.ContentsClass)(resources.GetObject("sftDirectory4.Contents")));
            this.sftDirectory4.Location = new System.Drawing.Point(420, 515);
            this.sftDirectory4.Name = "sftDirectory4";
            this.sftDirectory4.Root = Softelvdm.SftDirectoryNET.KnownFolderEnum.Documents;
            this.sftDirectory4.Size = new System.Drawing.Size(300, 23);
            this.sftDirectory4.Style = Softelvdm.SftDirectoryNET.DirectoryStyleEnum.ComboList;
            this.sftDirectory4.TabIndex = 6;
            this.sftDirectory4.SelectionCommitted += new System.EventHandler(this.sftDirectory4_SelectionCommitted);
            //
            // labelSelection
            //
            this.labelSelection.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelSelection.AutoEllipsis = true;
            this.labelSelection.Location = new System.Drawing.Point(9, 550);
            this.labelSelection.Name = "labelSelection";
            this.labelSelection.Size = new System.Drawing.Size(903, 58);
            this.labelSelection.TabIndex = 7;
            this.labelSelection.Text = "Selected:";
            //
            // groupOptions
            //
            this.groupOptions.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupOptions.Controls.Add(this.label1);
            this.groupOptions.Controls.Add(this.comboView);
            this.groupOptions.Controls.Add(this.label2);
            this.groupOptions.Controls.Add(this.comboMenu);
            this.groupOptions.Controls.Add(this.label3);
            this.groupOptions.Controls.Add(this.comboHidden);
            this.groupOptions.Controls.Add(this.label4);
            this.groupOptions.Controls.Add(this.comboDarkMode);
            this.groupOptions.Controls.Add(this.label5);
            this.groupOptions.Controls.Add(this.comboHighContrast);
            this.groupOptions.Controls.Add(this.label7);
            this.groupOptions.Controls.Add(this.comboFileTypes);
            this.groupOptions.Controls.Add(this.label8);
            this.groupOptions.Controls.Add(this.comboButtonLook);
            this.groupOptions.Controls.Add(this.label9);
            this.groupOptions.Controls.Add(this.comboFlyby);
            this.groupOptions.Controls.Add(this.checkTreeFiles);
            this.groupOptions.Controls.Add(this.checkCheckBoxes);
            this.groupOptions.Controls.Add(this.checkThumbnails);
            this.groupOptions.Controls.Add(this.checkWordWrap);
            this.groupOptions.Controls.Add(this.checkNavigation);
            this.groupOptions.Controls.Add(this.checkReload);
            this.groupOptions.Controls.Add(this.checkFadeButtons);
            this.groupOptions.Location = new System.Drawing.Point(924, 8);
            this.groupOptions.Name = "groupOptions";
            this.groupOptions.Size = new System.Drawing.Size(244, 412);
            this.groupOptions.TabIndex = 8;
            this.groupOptions.TabStop = false;
            this.groupOptions.Text = "Options";
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(33, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "&View:";
            //
            // comboView
            //
            this.comboView.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboView.FormattingEnabled = true;
            this.comboView.Location = new System.Drawing.Point(100, 20);
            this.comboView.Name = "comboView";
            this.comboView.Size = new System.Drawing.Size(132, 21);
            this.comboView.TabIndex = 1;
            this.comboView.SelectedIndexChanged += new System.EventHandler(this.comboView_SelectedIndexChanged);
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 51);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Context &menu:";
            //
            // comboMenu
            //
            this.comboMenu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboMenu.FormattingEnabled = true;
            this.comboMenu.Location = new System.Drawing.Point(100, 47);
            this.comboMenu.Name = "comboMenu";
            this.comboMenu.Size = new System.Drawing.Size(132, 21);
            this.comboMenu.TabIndex = 3;
            this.comboMenu.SelectedIndexChanged += new System.EventHandler(this.comboMenu_SelectedIndexChanged);
            //
            // label3
            //
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 78);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(71, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "&Hidden items:";
            //
            // comboHidden
            //
            this.comboHidden.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboHidden.FormattingEnabled = true;
            this.comboHidden.Location = new System.Drawing.Point(100, 74);
            this.comboHidden.Name = "comboHidden";
            this.comboHidden.Size = new System.Drawing.Size(132, 21);
            this.comboHidden.TabIndex = 5;
            this.comboHidden.SelectedIndexChanged += new System.EventHandler(this.comboHidden_SelectedIndexChanged);
            //
            // label4
            //
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(10, 105);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(60, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "&Dark mode:";
            //
            // comboDarkMode
            //
            this.comboDarkMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDarkMode.FormattingEnabled = true;
            this.comboDarkMode.Location = new System.Drawing.Point(100, 101);
            this.comboDarkMode.Name = "comboDarkMode";
            this.comboDarkMode.Size = new System.Drawing.Size(132, 21);
            this.comboDarkMode.TabIndex = 7;
            this.comboDarkMode.SelectedIndexChanged += new System.EventHandler(this.comboDarkMode_SelectedIndexChanged);
            //
            // label5
            //
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(10, 132);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(73, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Hi&gh contrast:";
            //
            // comboHighContrast
            //
            this.comboHighContrast.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboHighContrast.FormattingEnabled = true;
            this.comboHighContrast.Location = new System.Drawing.Point(100, 128);
            this.comboHighContrast.Name = "comboHighContrast";
            this.comboHighContrast.Size = new System.Drawing.Size(132, 21);
            this.comboHighContrast.TabIndex = 9;
            this.comboHighContrast.SelectedIndexChanged += new System.EventHandler(this.comboHighContrast_SelectedIndexChanged);
            //
            // label7
            //
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(10, 159);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(56, 13);
            this.label7.TabIndex = 10;
            this.label7.Text = "File &types:";
            //
            // comboFileTypes
            //
            this.comboFileTypes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboFileTypes.FormattingEnabled = true;
            this.comboFileTypes.Location = new System.Drawing.Point(100, 155);
            this.comboFileTypes.Name = "comboFileTypes";
            this.comboFileTypes.Size = new System.Drawing.Size(132, 21);
            this.comboFileTypes.TabIndex = 11;
            this.comboFileTypes.SelectedIndexChanged += new System.EventHandler(this.comboFileTypes_SelectedIndexChanged);
            //
            // label8
            //
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(10, 186);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(64, 13);
            this.label8.TabIndex = 12;
            this.label8.Text = "&Button look:";
            //
            // comboButtonLook
            //
            this.comboButtonLook.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboButtonLook.FormattingEnabled = true;
            this.comboButtonLook.Location = new System.Drawing.Point(100, 182);
            this.comboButtonLook.Name = "comboButtonLook";
            this.comboButtonLook.Size = new System.Drawing.Size(132, 21);
            this.comboButtonLook.TabIndex = 13;
            this.comboButtonLook.SelectedIndexChanged += new System.EventHandler(this.comboButtonLook_SelectedIndexChanged);
            //
            // label9
            //
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(10, 213);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(37, 13);
            this.label9.TabIndex = 14;
            this.label9.Text = "&Flyby:";
            //
            // comboFlyby
            //
            this.comboFlyby.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboFlyby.FormattingEnabled = true;
            this.comboFlyby.Location = new System.Drawing.Point(100, 209);
            this.comboFlyby.Name = "comboFlyby";
            this.comboFlyby.Size = new System.Drawing.Size(132, 21);
            this.comboFlyby.TabIndex = 15;
            this.comboFlyby.SelectedIndexChanged += new System.EventHandler(this.comboFlyby_SelectedIndexChanged);
            //
            // checkTreeFiles
            //
            this.checkTreeFiles.AutoSize = true;
            this.checkTreeFiles.Location = new System.Drawing.Point(13, 242);
            this.checkTreeFiles.Name = "checkTreeFiles";
            this.checkTreeFiles.Size = new System.Drawing.Size(97, 17);
            this.checkTreeFiles.TabIndex = 16;
            this.checkTreeFiles.Text = "Files in the t&ree";
            this.checkTreeFiles.UseVisualStyleBackColor = true;
            this.checkTreeFiles.CheckedChanged += new System.EventHandler(this.checkTreeFiles_CheckedChanged);
            //
            // checkCheckBoxes
            //
            this.checkCheckBoxes.AutoSize = true;
            this.checkCheckBoxes.Location = new System.Drawing.Point(13, 265);
            this.checkCheckBoxes.Name = "checkCheckBoxes";
            this.checkCheckBoxes.Size = new System.Drawing.Size(86, 17);
            this.checkCheckBoxes.TabIndex = 17;
            this.checkCheckBoxes.Text = "Check bo&xes";
            this.checkCheckBoxes.UseVisualStyleBackColor = true;
            this.checkCheckBoxes.CheckedChanged += new System.EventHandler(this.checkCheckBoxes_CheckedChanged);
            //
            // checkThumbnails
            //
            this.checkThumbnails.AutoSize = true;
            this.checkThumbnails.Checked = true;
            this.checkThumbnails.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkThumbnails.Location = new System.Drawing.Point(13, 288);
            this.checkThumbnails.Name = "checkThumbnails";
            this.checkThumbnails.Size = new System.Drawing.Size(80, 17);
            this.checkThumbnails.TabIndex = 18;
            this.checkThumbnails.Text = "Th&umbnails";
            this.checkThumbnails.UseVisualStyleBackColor = true;
            this.checkThumbnails.CheckedChanged += new System.EventHandler(this.checkThumbnails_CheckedChanged);
            //
            // checkWordWrap
            //
            this.checkWordWrap.AutoSize = true;
            this.checkWordWrap.Location = new System.Drawing.Point(13, 311);
            this.checkWordWrap.Name = "checkWordWrap";
            this.checkWordWrap.Size = new System.Drawing.Size(107, 17);
            this.checkWordWrap.TabIndex = 19;
            this.checkWordWrap.Text = "&Wrap long names";
            this.checkWordWrap.UseVisualStyleBackColor = true;
            this.checkWordWrap.CheckedChanged += new System.EventHandler(this.checkWordWrap_CheckedChanged);
            //
            // checkNavigation
            //
            this.checkNavigation.AutoSize = true;
            this.checkNavigation.Checked = true;
            this.checkNavigation.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkNavigation.Location = new System.Drawing.Point(13, 334);
            this.checkNavigation.Name = "checkNavigation";
            this.checkNavigation.Size = new System.Drawing.Size(119, 17);
            this.checkNavigation.TabIndex = 20;
            this.checkNavigation.Text = "&Navigation buttons";
            this.checkNavigation.UseVisualStyleBackColor = true;
            this.checkNavigation.CheckedChanged += new System.EventHandler(this.checkNavigation_CheckedChanged);
            //
            // checkReload
            //
            this.checkReload.AutoSize = true;
            this.checkReload.Checked = true;
            this.checkReload.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkReload.Location = new System.Drawing.Point(13, 357);
            this.checkReload.Name = "checkReload";
            this.checkReload.Size = new System.Drawing.Size(91, 17);
            this.checkReload.TabIndex = 21;
            this.checkReload.Text = "Re&load button";
            this.checkReload.UseVisualStyleBackColor = true;
            this.checkReload.CheckedChanged += new System.EventHandler(this.checkReload_CheckedChanged);
            //
            // checkFadeButtons
            //
            this.checkFadeButtons.AutoSize = true;
            this.checkFadeButtons.Checked = true;
            this.checkFadeButtons.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkFadeButtons.Location = new System.Drawing.Point(13, 380);
            this.checkFadeButtons.Name = "checkFadeButtons";
            this.checkFadeButtons.Size = new System.Drawing.Size(88, 17);
            this.checkFadeButtons.TabIndex = 22;
            this.checkFadeButtons.Text = "F&ade buttons";
            this.checkFadeButtons.UseVisualStyleBackColor = true;
            this.checkFadeButtons.CheckedChanged += new System.EventHandler(this.checkFadeButtons_CheckedChanged);
            //
            // groupDialogs
            //
            this.groupDialogs.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupDialogs.Controls.Add(this.buttonOpen);
            this.groupDialogs.Controls.Add(this.buttonSave);
            this.groupDialogs.Controls.Add(this.buttonFolder);
            this.groupDialogs.Controls.Add(this.checkDialogCheckBoxes);
            this.groupDialogs.Location = new System.Drawing.Point(924, 426);
            this.groupDialogs.Name = "groupDialogs";
            this.groupDialogs.Size = new System.Drawing.Size(244, 136);
            this.groupDialogs.TabIndex = 9;
            this.groupDialogs.TabStop = false;
            this.groupDialogs.Text = "Dialogs";
            //
            // buttonOpen
            //
            this.buttonOpen.Location = new System.Drawing.Point(13, 20);
            this.buttonOpen.Name = "buttonOpen";
            this.buttonOpen.Size = new System.Drawing.Size(218, 25);
            this.buttonOpen.TabIndex = 0;
            this.buttonOpen.Text = "&Open File...";
            this.buttonOpen.UseVisualStyleBackColor = true;
            this.buttonOpen.Click += new System.EventHandler(this.buttonOpen_Click);
            //
            // buttonSave
            //
            this.buttonSave.Location = new System.Drawing.Point(13, 50);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(218, 25);
            this.buttonSave.TabIndex = 1;
            this.buttonSave.Text = "&Save File...";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            //
            // buttonFolder
            //
            this.buttonFolder.Location = new System.Drawing.Point(13, 80);
            this.buttonFolder.Name = "buttonFolder";
            this.buttonFolder.Size = new System.Drawing.Size(218, 25);
            this.buttonFolder.TabIndex = 2;
            this.buttonFolder.Text = "&Choose Folder...";
            this.buttonFolder.UseVisualStyleBackColor = true;
            this.buttonFolder.Click += new System.EventHandler(this.buttonFolder_Click);
            //
            // checkDialogCheckBoxes
            //
            this.checkDialogCheckBoxes.AutoSize = true;
            this.checkDialogCheckBoxes.Location = new System.Drawing.Point(13, 111);
            this.checkDialogCheckBoxes.Name = "checkDialogCheckBoxes";
            this.checkDialogCheckBoxes.Size = new System.Drawing.Size(212, 17);
            this.checkDialogCheckBoxes.TabIndex = 3;
            this.checkDialogCheckBoxes.Text = "Chec&k boxes in Open and Folder dialogs";
            this.checkDialogCheckBoxes.UseVisualStyleBackColor = true;
            //
            // sftOpenFileDialog1
            //
            this.sftOpenFileDialog1.Contents = "<xml><Information Version=\"3.0.0.0\" License=\"DIR0000000\" LicenseKey=\"599519182459" +
    "2480512\" ControlType=\"SftOpenFileDialog\" /></xml>";
            this.sftOpenFileDialog1.Filter = "Text files (*.txt)|*.txt|Pictures (*.jpg;*.png)|*.jpg;*.png|All files (*.*)|*.*";
            this.sftOpenFileDialog1.FilterIndex = 3;
            this.sftOpenFileDialog1.Multiselect = true;
            //
            // sftSaveFileDialog1
            //
            this.sftSaveFileDialog1.Contents = "<xml><Information Version=\"3.0.0.0\" License=\"DIR0000000\" LicenseKey=\"599519182459" +
    "2480512\" ControlType=\"SftSaveFileDialog\" /></xml>";
            this.sftSaveFileDialog1.DefaultExt = "txt";
            this.sftSaveFileDialog1.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            //
            // sftFolderDialog1
            //
            this.sftFolderDialog1.Contents = "<xml><Information Version=\"3.0.0.0\" License=\"DIR0000000\" LicenseKey=\"599519182459" +
    "2480512\" ControlType=\"SftFolderDialog\" /></xml>";
            this.sftFolderDialog1.Description = "Choose a folder.";
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 620);
            this.Controls.Add(this.sftDirectoryAddressBar1);
            this.Controls.Add(this.sftDirectory1);
            this.Controls.Add(this.sftDirectory2);
            this.Controls.Add(this.labelFolder);
            this.Controls.Add(this.sftDirectory3);
            this.Controls.Add(this.labelFile);
            this.Controls.Add(this.sftDirectory4);
            this.Controls.Add(this.labelSelection);
            this.Controls.Add(this.groupOptions);
            this.Controls.Add(this.groupDialogs);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "Form1";
            this.Text = "SftDirectory/NET 3.0 - Demo Sample";
            this.DpiChanged += new System.Windows.Forms.DpiChangedEventHandler(this.Form1_DpiChanged);
            ((System.ComponentModel.ISupportInitialize)(this.sftDirectoryAddressBar1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDirectory2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDirectory1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDirectory3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDirectory4)).EndInit();
            this.groupOptions.ResumeLayout(false);
            this.groupOptions.PerformLayout();
            this.groupDialogs.ResumeLayout(false);
            this.groupDialogs.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Softelvdm.SftDirectoryNET.SftDirectoryAddressBar sftDirectoryAddressBar1;
        private Softelvdm.SftDirectoryNET.SftDirectory sftDirectory1;
        private Softelvdm.SftDirectoryNET.SftDirectory sftDirectory2;
        private System.Windows.Forms.Label labelFolder;
        private Softelvdm.SftDirectoryNET.SftDirectory sftDirectory3;
        private System.Windows.Forms.Label labelFile;
        private Softelvdm.SftDirectoryNET.SftDirectory sftDirectory4;
        private System.Windows.Forms.Label labelSelection;
        private System.Windows.Forms.GroupBox groupOptions;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboView;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboMenu;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox comboHidden;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox comboDarkMode;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox comboHighContrast;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox comboFileTypes;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox comboButtonLook;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox comboFlyby;
        private System.Windows.Forms.CheckBox checkTreeFiles;
        private System.Windows.Forms.CheckBox checkCheckBoxes;
        private System.Windows.Forms.CheckBox checkThumbnails;
        private System.Windows.Forms.CheckBox checkWordWrap;
        private System.Windows.Forms.CheckBox checkNavigation;
        private System.Windows.Forms.CheckBox checkReload;
        private System.Windows.Forms.CheckBox checkFadeButtons;
        private System.Windows.Forms.GroupBox groupDialogs;
        private System.Windows.Forms.Button buttonOpen;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Button buttonFolder;
        private System.Windows.Forms.CheckBox checkDialogCheckBoxes;
        private Softelvdm.SftDirectoryNET.SftOpenFileDialog sftOpenFileDialog1;
        private Softelvdm.SftDirectoryNET.SftSaveFileDialog sftSaveFileDialog1;
        private Softelvdm.SftDirectoryNET.SftFolderDialog sftFolderDialog1;
    }
}
