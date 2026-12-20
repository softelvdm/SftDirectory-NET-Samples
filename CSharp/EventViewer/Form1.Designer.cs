namespace EventViewer {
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
            this.checkAllowChanges = new System.Windows.Forms.CheckBox();
            this.checkRefusePrograms = new System.Windows.Forms.CheckBox();
            this.checkHideTemporary = new System.Windows.Forms.CheckBox();
            this.buttonClear = new System.Windows.Forms.Button();
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnEvent = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnValues = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            ((System.ComponentModel.ISupportInitialize)(this.sftDirectoryAddressBar1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDirectory2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDirectory1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDirectory3)).BeginInit();
            this.SuspendLayout();
            // 
            // sftDirectoryAddressBar1
            // 
            this.sftDirectoryAddressBar1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right));
            this.sftDirectoryAddressBar1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.sftDirectoryAddressBar1.Contents = "<xml><Information Version=\"3.0.0.0\" License=\"DIR0000000\" LicenseKey=\"599519182459" +
    "2480512\" ControlType=\"SftDirectoryAddressBar\" /></xml>";
            this.sftDirectoryAddressBar1.Directory = this.sftDirectory2;
            this.sftDirectoryAddressBar1.Location = new System.Drawing.Point(12, 12);
            this.sftDirectoryAddressBar1.Name = "sftDirectoryAddressBar1";
            this.sftDirectoryAddressBar1.ShowNavigationButtons = true;
            this.sftDirectoryAddressBar1.Size = new System.Drawing.Size(976, 30);
            this.sftDirectoryAddressBar1.TabIndex = 0;
            // 
            // sftDirectory2
            // 
            this.sftDirectory2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right));
            this.sftDirectory2.Contents = ((Softelvdm.SftDirectoryNET.ContentsClass)(resources.GetObject("sftDirectory2.Contents")));
            this.sftDirectory2.LinkedTo = this.sftDirectory1;
            this.sftDirectory2.Location = new System.Drawing.Point(298, 48);
            this.sftDirectory2.Name = "sftDirectory2";
            this.sftDirectory2.Size = new System.Drawing.Size(690, 330);
            this.sftDirectory2.Style = Softelvdm.SftDirectoryNET.DirectoryStyleEnum.List;
            this.sftDirectory2.TabIndex = 2;
            this.sftDirectory2.CurrentFolderChanged += new System.EventHandler(this.sftDirectory_CurrentFolderChanged);
            this.sftDirectory2.SelectionChanged += new System.EventHandler(this.sftDirectory_SelectionChanged);
            this.sftDirectory2.NavigationCompleted += new Softelvdm.SftDirectoryNET.NavigationCompletedEventHandler(this.sftDirectory_NavigationCompleted);
            this.sftDirectory2.FolderLoaded += new Softelvdm.SftDirectoryNET.FolderLoadedEventHandler(this.sftDirectory_FolderLoaded);
            this.sftDirectory2.Filtering += new Softelvdm.SftDirectoryNET.FilteringEventHandler(this.sftDirectory_Filtering);
            this.sftDirectory2.CheckStateChanged += new Softelvdm.SftDirectoryNET.ShellItemEventHandler(this.sftDirectory_CheckStateChanged);
            this.sftDirectory2.Opening += new Softelvdm.SftDirectoryNET.OpeningEventHandler(this.sftDirectory_Opening);
            this.sftDirectory2.FileOperationStarting += new Softelvdm.SftDirectoryNET.FileOperationStartingEventHandler(this.sftDirectory_FileOperationStarting);
            this.sftDirectory2.FileOperationCompleted += new Softelvdm.SftDirectoryNET.FileOperationCompletedEventHandler(this.sftDirectory_FileOperationCompleted);
            this.sftDirectory2.ContextMenuOpening += new Softelvdm.SftDirectoryNET.DirectoryMenuEventHandler(this.sftDirectory_ContextMenuOpening);
            this.sftDirectory2.DragStarting += new Softelvdm.SftDirectoryNET.DragStartingEventHandler(this.sftDirectory_DragStarting);
            this.sftDirectory2.ItemDragOver += new Softelvdm.SftDirectoryNET.DirectoryDragEventHandler(this.sftDirectory_ItemDragOver);
            this.sftDirectory2.ItemDragDrop += new Softelvdm.SftDirectoryNET.DirectoryDragEventHandler(this.sftDirectory_ItemDragDrop);
            this.sftDirectory2.Enter += new System.EventHandler(this.sftDirectory_Enter);
            this.sftDirectory2.Leave += new System.EventHandler(this.sftDirectory_Leave);
            // 
            // sftDirectory1
            // 
            this.sftDirectory1.CheckBoxes = true;
            this.sftDirectory1.Contents = ((Softelvdm.SftDirectoryNET.ContentsClass)(resources.GetObject("sftDirectory1.Contents")));
            this.sftDirectory1.Location = new System.Drawing.Point(12, 48);
            this.sftDirectory1.Name = "sftDirectory1";
            this.sftDirectory1.Size = new System.Drawing.Size(280, 330);
            this.sftDirectory1.TabIndex = 1;
            this.sftDirectory1.CurrentFolderChanged += new System.EventHandler(this.sftDirectory_CurrentFolderChanged);
            this.sftDirectory1.SelectionChanged += new System.EventHandler(this.sftDirectory_SelectionChanged);
            this.sftDirectory1.NavigationCompleted += new Softelvdm.SftDirectoryNET.NavigationCompletedEventHandler(this.sftDirectory_NavigationCompleted);
            this.sftDirectory1.FolderLoaded += new Softelvdm.SftDirectoryNET.FolderLoadedEventHandler(this.sftDirectory_FolderLoaded);
            this.sftDirectory1.Filtering += new Softelvdm.SftDirectoryNET.FilteringEventHandler(this.sftDirectory_Filtering);
            this.sftDirectory1.CheckStateChanged += new Softelvdm.SftDirectoryNET.ShellItemEventHandler(this.sftDirectory_CheckStateChanged);
            this.sftDirectory1.Opening += new Softelvdm.SftDirectoryNET.OpeningEventHandler(this.sftDirectory_Opening);
            this.sftDirectory1.FileOperationStarting += new Softelvdm.SftDirectoryNET.FileOperationStartingEventHandler(this.sftDirectory_FileOperationStarting);
            this.sftDirectory1.FileOperationCompleted += new Softelvdm.SftDirectoryNET.FileOperationCompletedEventHandler(this.sftDirectory_FileOperationCompleted);
            this.sftDirectory1.ContextMenuOpening += new Softelvdm.SftDirectoryNET.DirectoryMenuEventHandler(this.sftDirectory_ContextMenuOpening);
            this.sftDirectory1.DragStarting += new Softelvdm.SftDirectoryNET.DragStartingEventHandler(this.sftDirectory_DragStarting);
            this.sftDirectory1.ItemDragOver += new Softelvdm.SftDirectoryNET.DirectoryDragEventHandler(this.sftDirectory_ItemDragOver);
            this.sftDirectory1.ItemDragDrop += new Softelvdm.SftDirectoryNET.DirectoryDragEventHandler(this.sftDirectory_ItemDragDrop);
            this.sftDirectory1.Enter += new System.EventHandler(this.sftDirectory_Enter);
            this.sftDirectory1.Leave += new System.EventHandler(this.sftDirectory_Leave);
            // 
            // labelFolder
            // 
            this.labelFolder.AutoSize = true;
            this.labelFolder.Location = new System.Drawing.Point(9, 395);
            this.labelFolder.Name = "labelFolder";
            this.labelFolder.Size = new System.Drawing.Size(39, 13);
            this.labelFolder.TabIndex = 3;
            this.labelFolder.Text = "F&older:";
            // 
            // sftDirectory3
            // 
            this.sftDirectory3.Contents = ((Softelvdm.SftDirectoryNET.ContentsClass)(resources.GetObject("sftDirectory3.Contents")));
            this.sftDirectory3.Location = new System.Drawing.Point(60, 391);
            this.sftDirectory3.Name = "sftDirectory3";
            this.sftDirectory3.Root = Softelvdm.SftDirectoryNET.KnownFolderEnum.ThisPC;
            this.sftDirectory3.Size = new System.Drawing.Size(300, 23);
            this.sftDirectory3.Style = Softelvdm.SftDirectoryNET.DirectoryStyleEnum.ComboTree;
            this.sftDirectory3.TabIndex = 4;
            this.sftDirectory3.CurrentFolderChanged += new System.EventHandler(this.sftDirectory_CurrentFolderChanged);
            this.sftDirectory3.SelectionChanged += new System.EventHandler(this.sftDirectory_SelectionChanged);
            this.sftDirectory3.NavigationCompleted += new Softelvdm.SftDirectoryNET.NavigationCompletedEventHandler(this.sftDirectory_NavigationCompleted);
            this.sftDirectory3.FolderLoaded += new Softelvdm.SftDirectoryNET.FolderLoadedEventHandler(this.sftDirectory_FolderLoaded);
            this.sftDirectory3.SelectionCommitted += new System.EventHandler(this.sftDirectory3_SelectionCommitted);
            this.sftDirectory3.DropDownOpening += new System.ComponentModel.CancelEventHandler(this.sftDirectory3_DropDownOpening);
            this.sftDirectory3.DropDownOpened += new System.EventHandler(this.sftDirectory3_DropDownOpened);
            this.sftDirectory3.DropDownClosed += new Softelvdm.SftDirectoryNET.DropDownClosedEventHandler(this.sftDirectory3_DropDownClosed);
            this.sftDirectory3.Enter += new System.EventHandler(this.sftDirectory_Enter);
            this.sftDirectory3.Leave += new System.EventHandler(this.sftDirectory_Leave);
            // 
            // checkAllowChanges
            // 
            this.checkAllowChanges.AutoSize = true;
            this.checkAllowChanges.Location = new System.Drawing.Point(380, 393);
            this.checkAllowChanges.Name = "checkAllowChanges";
            this.checkAllowChanges.Size = new System.Drawing.Size(113, 17);
            this.checkAllowChanges.TabIndex = 5;
            this.checkAllowChanges.Text = "&Allow file changes";
            this.checkAllowChanges.UseVisualStyleBackColor = true;
            this.checkAllowChanges.CheckedChanged += new System.EventHandler(this.checkAllowChanges_CheckedChanged);
            // 
            // checkRefusePrograms
            // 
            this.checkRefusePrograms.AutoSize = true;
            this.checkRefusePrograms.Checked = true;
            this.checkRefusePrograms.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkRefusePrograms.Location = new System.Drawing.Point(510, 393);
            this.checkRefusePrograms.Name = "checkRefusePrograms";
            this.checkRefusePrograms.Size = new System.Drawing.Size(145, 17);
            this.checkRefusePrograms.TabIndex = 6;
            this.checkRefusePrograms.Text = "&Refuse opening programs";
            this.checkRefusePrograms.UseVisualStyleBackColor = true;
            // 
            // checkHideTemporary
            // 
            this.checkHideTemporary.AutoSize = true;
            this.checkHideTemporary.Location = new System.Drawing.Point(672, 393);
            this.checkHideTemporary.Name = "checkHideTemporary";
            this.checkHideTemporary.Size = new System.Drawing.Size(135, 17);
            this.checkHideTemporary.TabIndex = 7;
            this.checkHideTemporary.Text = "&Hide temporary files";
            this.checkHideTemporary.UseVisualStyleBackColor = true;
            this.checkHideTemporary.CheckedChanged += new System.EventHandler(this.checkHideTemporary_CheckedChanged);
            // 
            // buttonClear
            // 
            this.buttonClear.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.buttonClear.Location = new System.Drawing.Point(888, 389);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(100, 25);
            this.buttonClear.TabIndex = 8;
            this.buttonClear.Text = "&Clear Events";
            this.buttonClear.UseVisualStyleBackColor = true;
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
            // 
            // listView1
            // 
            this.listView1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right));
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnEvent,
            this.columnValues});
            this.listView1.FullRowSelect = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(12, 424);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(976, 284);
            this.listView1.TabIndex = 9;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // columnEvent
            // 
            this.columnEvent.Text = "Event";
            this.columnEvent.Width = 300;
            // 
            // columnValues
            // 
            this.columnValues.Text = "Event Data";
            this.columnValues.Width = 650;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 720);
            this.Controls.Add(this.sftDirectoryAddressBar1);
            this.Controls.Add(this.sftDirectory1);
            this.Controls.Add(this.sftDirectory2);
            this.Controls.Add(this.labelFolder);
            this.Controls.Add(this.sftDirectory3);
            this.Controls.Add(this.checkAllowChanges);
            this.Controls.Add(this.checkRefusePrograms);
            this.Controls.Add(this.checkHideTemporary);
            this.Controls.Add(this.buttonClear);
            this.Controls.Add(this.listView1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "SftDirectory/NET 3.0 - Event Viewer";
            ((System.ComponentModel.ISupportInitialize)(this.sftDirectoryAddressBar1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDirectory2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDirectory1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDirectory3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Softelvdm.SftDirectoryNET.SftDirectoryAddressBar sftDirectoryAddressBar1;
        private Softelvdm.SftDirectoryNET.SftDirectory sftDirectory1;
        private Softelvdm.SftDirectoryNET.SftDirectory sftDirectory2;
        private System.Windows.Forms.Label labelFolder;
        private Softelvdm.SftDirectoryNET.SftDirectory sftDirectory3;
        private System.Windows.Forms.CheckBox checkAllowChanges;
        private System.Windows.Forms.CheckBox checkRefusePrograms;
        private System.Windows.Forms.CheckBox checkHideTemporary;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader columnEvent;
        private System.Windows.Forms.ColumnHeader columnValues;
    }
}
