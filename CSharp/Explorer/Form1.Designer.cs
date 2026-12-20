namespace Explorer {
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
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.buttonNewFolder = new System.Windows.Forms.ToolStripButton();
            this.buttonCut = new System.Windows.Forms.ToolStripButton();
            this.buttonCopy = new System.Windows.Forms.ToolStripButton();
            this.buttonPaste = new System.Windows.Forms.ToolStripButton();
            this.buttonDelete = new System.Windows.Forms.ToolStripButton();
            this.buttonRename = new System.Windows.Forms.ToolStripButton();
            this.buttonProperties = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.buttonView = new System.Windows.Forms.ToolStripDropDownButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.buttonTopFolder = new System.Windows.Forms.ToolStripButton();
            this.sftDirectoryAddressBar1 = new Softelvdm.SftDirectoryNET.SftDirectoryAddressBar();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.sftDirectory1 = new Softelvdm.SftDirectoryNET.SftDirectory();
            this.sftDirectory2 = new Softelvdm.SftDirectoryNET.SftDirectory();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.labelStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.sftFolderDialog1 = new Softelvdm.SftDirectoryNET.SftFolderDialog();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sftDirectoryAddressBar1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sftDirectory1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDirectory2)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.buttonNewFolder,
            this.buttonCut,
            this.buttonCopy,
            this.buttonPaste,
            this.buttonDelete,
            this.buttonRename,
            this.buttonProperties,
            this.toolStripSeparator1,
            this.buttonView,
            this.toolStripSeparator2,
            this.buttonTopFolder});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(900, 25);
            this.toolStrip1.TabIndex = 0;
            // 
            // buttonNewFolder
            // 
            this.buttonNewFolder.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.buttonNewFolder.Name = "buttonNewFolder";
            this.buttonNewFolder.Size = new System.Drawing.Size(70, 22);
            this.buttonNewFolder.Text = "&New folder";
            this.buttonNewFolder.Click += new System.EventHandler(this.buttonNewFolder_Click);
            // 
            // buttonCut
            // 
            this.buttonCut.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.buttonCut.Name = "buttonCut";
            this.buttonCut.Size = new System.Drawing.Size(30, 22);
            this.buttonCut.Text = "Cu&t";
            this.buttonCut.Click += new System.EventHandler(this.buttonCut_Click);
            // 
            // buttonCopy
            // 
            this.buttonCopy.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.buttonCopy.Name = "buttonCopy";
            this.buttonCopy.Size = new System.Drawing.Size(39, 22);
            this.buttonCopy.Text = "&Copy";
            this.buttonCopy.Click += new System.EventHandler(this.buttonCopy_Click);
            // 
            // buttonPaste
            // 
            this.buttonPaste.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.buttonPaste.Name = "buttonPaste";
            this.buttonPaste.Size = new System.Drawing.Size(39, 22);
            this.buttonPaste.Text = "&Paste";
            this.buttonPaste.Click += new System.EventHandler(this.buttonPaste_Click);
            // 
            // buttonDelete
            // 
            this.buttonDelete.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.buttonDelete.Name = "buttonDelete";
            this.buttonDelete.Size = new System.Drawing.Size(44, 22);
            this.buttonDelete.Text = "&Delete";
            this.buttonDelete.Click += new System.EventHandler(this.buttonDelete_Click);
            // 
            // buttonRename
            // 
            this.buttonRename.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.buttonRename.Name = "buttonRename";
            this.buttonRename.Size = new System.Drawing.Size(54, 22);
            this.buttonRename.Text = "&Rename";
            this.buttonRename.Click += new System.EventHandler(this.buttonRename_Click);
            // 
            // buttonProperties
            // 
            this.buttonProperties.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.buttonProperties.Name = "buttonProperties";
            this.buttonProperties.Size = new System.Drawing.Size(64, 22);
            this.buttonProperties.Text = "Pr&operties";
            this.buttonProperties.Click += new System.EventHandler(this.buttonProperties_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // buttonView
            // 
            this.buttonView.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.buttonView.Name = "buttonView";
            this.buttonView.Size = new System.Drawing.Size(45, 22);
            this.buttonView.Text = "&View";
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // buttonTopFolder
            // 
            this.buttonTopFolder.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.buttonTopFolder.Name = "buttonTopFolder";
            this.buttonTopFolder.Size = new System.Drawing.Size(73, 22);
            this.buttonTopFolder.Text = "Top &folder...";
            this.buttonTopFolder.Click += new System.EventHandler(this.buttonTopFolder_Click);
            // 
            // sftDirectoryAddressBar1
            // 
            this.sftDirectoryAddressBar1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.sftDirectoryAddressBar1.Contents = "<xml><Information Version=\"3.0.0.0\" License=\"DIR0000000\" LicenseKey=\"599519182459" +
    "2480512\" ControlType=\"SftDirectoryAddressBar\" /></xml>";
            this.sftDirectoryAddressBar1.Directory = this.sftDirectory2;
            this.sftDirectoryAddressBar1.Dock = System.Windows.Forms.DockStyle.Top;
            this.sftDirectoryAddressBar1.Location = new System.Drawing.Point(0, 25);
            this.sftDirectoryAddressBar1.Name = "sftDirectoryAddressBar1";
            this.sftDirectoryAddressBar1.ShowNavigationButtons = true;
            this.sftDirectoryAddressBar1.Size = new System.Drawing.Size(900, 30);
            this.sftDirectoryAddressBar1.TabIndex = 1;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 55);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.sftDirectory1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.sftDirectory2);
            this.splitContainer1.Size = new System.Drawing.Size(900, 473);
            this.splitContainer1.SplitterDistance = 260;
            this.splitContainer1.TabIndex = 2;
            // 
            // sftDirectory1
            // 
            this.sftDirectory1.AllowDelete = true;
            this.sftDirectory1.AllowDrop = true;
            this.sftDirectory1.AllowNewFolder = true;
            this.sftDirectory1.AllowPaste = true;
            this.sftDirectory1.AllowProperties = true;
            this.sftDirectory1.AllowRename = true;
            this.sftDirectory1.Contents = ((Softelvdm.SftDirectoryNET.ContentsClass)(resources.GetObject("sftDirectory1.Contents")));
            this.sftDirectory1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sftDirectory1.Location = new System.Drawing.Point(0, 0);
            this.sftDirectory1.Name = "sftDirectory1";
            this.sftDirectory1.Size = new System.Drawing.Size(260, 473);
            this.sftDirectory1.TabIndex = 0;
            this.sftDirectory1.Enter += new System.EventHandler(this.sftDirectory_Enter);
            this.sftDirectory1.SelectionChanged += new System.EventHandler(this.sftDirectory_SelectionChanged);
            this.sftDirectory1.FolderLoaded += new Softelvdm.SftDirectoryNET.FolderLoadedEventHandler(this.sftDirectory_FolderLoaded);
            this.sftDirectory1.FileOperationCompleted += new Softelvdm.SftDirectoryNET.FileOperationCompletedEventHandler(this.sftDirectory_FileOperationCompleted);
            this.sftDirectory1.NavigationCompleted += new Softelvdm.SftDirectoryNET.NavigationCompletedEventHandler(this.sftDirectory_NavigationCompleted);
            // 
            // sftDirectory2
            // 
            this.sftDirectory2.AllowDelete = true;
            this.sftDirectory2.AllowDrop = true;
            this.sftDirectory2.AllowNewFolder = true;
            this.sftDirectory2.AllowPaste = true;
            this.sftDirectory2.AllowProperties = true;
            this.sftDirectory2.AllowRename = true;
            this.sftDirectory2.Contents = ((Softelvdm.SftDirectoryNET.ContentsClass)(resources.GetObject("sftDirectory2.Contents")));
            this.sftDirectory2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sftDirectory2.LinkedTo = this.sftDirectory1;
            this.sftDirectory2.Location = new System.Drawing.Point(0, 0);
            this.sftDirectory2.Name = "sftDirectory2";
            this.sftDirectory2.Size = new System.Drawing.Size(636, 473);
            this.sftDirectory2.Style = Softelvdm.SftDirectoryNET.DirectoryStyleEnum.List;
            this.sftDirectory2.TabIndex = 0;
            this.sftDirectory2.Enter += new System.EventHandler(this.sftDirectory_Enter);
            this.sftDirectory2.SelectionChanged += new System.EventHandler(this.sftDirectory_SelectionChanged);
            this.sftDirectory2.FolderLoaded += new Softelvdm.SftDirectoryNET.FolderLoadedEventHandler(this.sftDirectory_FolderLoaded);
            this.sftDirectory2.FileOperationCompleted += new Softelvdm.SftDirectoryNET.FileOperationCompletedEventHandler(this.sftDirectory_FileOperationCompleted);
            this.sftDirectory2.NavigationCompleted += new Softelvdm.SftDirectoryNET.NavigationCompletedEventHandler(this.sftDirectory_NavigationCompleted);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.labelStatus});
            this.statusStrip1.Location = new System.Drawing.Point(0, 528);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(900, 22);
            this.statusStrip1.TabIndex = 3;
            // 
            // labelStatus
            // 
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(885, 17);
            this.labelStatus.Spring = true;
            this.labelStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // sftFolderDialog1
            // 
            this.sftFolderDialog1.Contents = "<xml><Information Version=\"3.0.0.0\" License=\"DIR0000000\" LicenseKey=\"599519182459" +
    "2480512\" ControlType=\"SftFolderDialog\" /></xml>";
            this.sftFolderDialog1.Description = "Choose the top folder of the tree.";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 550);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.sftDirectoryAddressBar1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.statusStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "SftDirectory/NET 3.0 - Explorer";
            this.Activated += new System.EventHandler(this.Form1_Activated);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sftDirectoryAddressBar1)).EndInit();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.sftDirectory1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftDirectory2)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton buttonNewFolder;
        private System.Windows.Forms.ToolStripButton buttonCut;
        private System.Windows.Forms.ToolStripButton buttonCopy;
        private System.Windows.Forms.ToolStripButton buttonPaste;
        private System.Windows.Forms.ToolStripButton buttonDelete;
        private System.Windows.Forms.ToolStripButton buttonRename;
        private System.Windows.Forms.ToolStripButton buttonProperties;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripDropDownButton buttonView;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton buttonTopFolder;
        private Softelvdm.SftDirectoryNET.SftDirectoryAddressBar sftDirectoryAddressBar1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private Softelvdm.SftDirectoryNET.SftDirectory sftDirectory1;
        private Softelvdm.SftDirectoryNET.SftDirectory sftDirectory2;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel labelStatus;
        private Softelvdm.SftDirectoryNET.SftFolderDialog sftFolderDialog1;
    }
}
