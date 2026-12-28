using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

using Softelvdm.SftDirectoryNET;
using Softelvdm.SftDirectoryNET.Controls;

namespace Explorer {
    public partial class Form1 : Form {

        // the names of the views, in the order of DirectoryViewEnum
        private static readonly string[] viewNames = { "&Details", "&Small icons", "&Medium icons", "&Large icons", "E&xtra large icons", "&Tiles" };

        // the control the toolbar's commands apply to: the one the user was in last
        private SftDirectory active;

        public Form1() {
            InitializeComponent();

            // the list allows several selected items. Ctrl and Shift select as in File Explorer
            sftDirectory2.Tree.SelectionStyle = SelectionStyleEnum.MultipleItems;

            foreach (DirectoryViewEnum view in Enum.GetValues(typeof(DirectoryViewEnum))) {
                ToolStripMenuItem item = new ToolStripMenuItem(viewNames[(int)view]) { Tag = view, Checked = view == sftDirectory2.View };
                item.Click += viewItem_Click;
                buttonView.DropDownItems.Add(item);
            }

            active = sftDirectory2;
            sftDirectory1.Navigate(KnownFolderEnum.Documents);
            UpdateCommands();
        }

        // Commands

        // A button is enabled while its action is possible for the selected items of the active control (or its folder, for
        // New folder and Paste) and the Allow property the action needs is True.
        private void UpdateCommands() {
            buttonNewFolder.Enabled = active.CanDo(DirectoryActionEnum.NewFolder);
            buttonCut.Enabled = active.CanDo(DirectoryActionEnum.Cut);
            buttonCopy.Enabled = active.CanDo(DirectoryActionEnum.Copy);
            buttonPaste.Enabled = active.CanDo(DirectoryActionEnum.Paste);
            buttonDelete.Enabled = active.CanDo(DirectoryActionEnum.Delete);
            buttonRename.Enabled = active.CanDo(DirectoryActionEnum.Rename);
            buttonProperties.Enabled = active.CanDo(DirectoryActionEnum.Properties);
            ShowStatus();
        }

        private void Run(DirectoryActionEnum action) {
            active.Do(action);
            UpdateCommands();
        }

        private void buttonNewFolder_Click(object sender, EventArgs e) {
            Run(DirectoryActionEnum.NewFolder);
        }

        private void buttonCut_Click(object sender, EventArgs e) {
            Run(DirectoryActionEnum.Cut);
        }

        private void buttonCopy_Click(object sender, EventArgs e) {
            Run(DirectoryActionEnum.Copy);
        }

        private void buttonPaste_Click(object sender, EventArgs e) {
            Run(DirectoryActionEnum.Paste);
        }

        private void buttonDelete_Click(object sender, EventArgs e) {
            Run(DirectoryActionEnum.Delete);
        }

        private void buttonRename_Click(object sender, EventArgs e) {
            Run(DirectoryActionEnum.Rename);
        }

        private void buttonProperties_Click(object sender, EventArgs e) {
            Run(DirectoryActionEnum.Properties);
        }

        private void viewItem_Click(object sender, EventArgs e) {
            sftDirectory2.View = (DirectoryViewEnum)((ToolStripItem)sender).Tag;
            foreach (ToolStripMenuItem item in buttonView.DropDownItems)
                item.Checked = (DirectoryViewEnum)item.Tag == sftDirectory2.View;
        }

        // The tree shows the folders below the folder the user chooses. The desktop is the top folder at first.
        private void buttonTopFolder_Click(object sender, EventArgs e) {
            sftFolderDialog1.SelectedPath = sftDirectory1.RootPath;
            if (sftFolderDialog1.ShowDialog(this) == DialogResult.OK)
                sftDirectory1.RootPath = sftFolderDialog1.SelectedPath;
        }

        // The clipboard may have changed in another application.
        private void Form1_Activated(object sender, EventArgs e) {
            UpdateCommands();
        }

        // Events of both controls

        private void sftDirectory_Enter(object sender, EventArgs e) {
            active = (SftDirectory)sender;
            UpdateCommands();
        }

        private void sftDirectory_SelectionChanged(object sender, EventArgs e) {
            UpdateCommands();
        }

        private void sftDirectory_FolderLoaded(object sender, FolderLoadedEventArgs e) {
            if (e.Folder == sftDirectory2.CurrentFolder)
                ShowStatus();
        }

        private void sftDirectory_FileOperationCompleted(object sender, FileOperationCompletedEventArgs e) {
            UpdateCommands();
            if (!e.Succeeded && !e.Aborted)
                labelStatus.Text = e.ErrorText;
        }

        private void sftDirectory_NavigationCompleted(object sender, NavigationCompletedEventArgs e) {
            if (!e.Succeeded)
                labelStatus.Text = e.ErrorText;
        }

        private void ShowStatus() {
            ShellItemClass folder = sftDirectory2.CurrentFolder;
            if (folder == null || !folder.IsLoaded) {
                labelStatus.Text = "";
                return;
            }
            int selected = sftDirectory2.SelectedItems.Length;
            labelStatus.Text = folder.Children.Length + " items" + (selected > 0 ? ", " + selected + " selected" : "");
        }

        // Windows Forms on .NET Framework lays out a form that opens on a monitor whose scaling differs from the primary monitor's
        // for the primary monitor and never scales it; the message it missed makes it scale for the monitor the window is on.
        // It is sent before the Load event, whose handlers can then measure texts in the scaled font.
        protected override void OnLoad(EventArgs e) {
            int dpi = (int)GetDpiForWindow(Handle);
            if (dpi != DeviceDpi) {
                float factor = dpi / (float)DeviceDpi;
                Size size = SizeFromClientSize(ClientSize);
                RECT bounds = new RECT { left = Left, top = Top, right = Left + (int)Math.Round(size.Width * factor), bottom = Top + (int)Math.Round(size.Height * factor) };
                SendMessage(Handle, WM_DPICHANGED, (IntPtr)(dpi << 16 | dpi), ref bounds);
            }
            base.OnLoad(e);
        }

        // The new window has the frame of its monitor, which leaves more or less room inside than the form was laid out for.
        protected override void CreateHandle() {
            Size client = ClientSize;
            SuspendLayout();
            base.CreateHandle();
            if (GetDpiForWindow(Handle) != DeviceDpi && WindowState == FormWindowState.Normal)
                Size += client - ClientSize;
            ResumeLayout();
        }

        private const int WM_DPICHANGED = 0x02E0;
        [StructLayout(LayoutKind.Sequential)]
        private struct RECT { public int left, top, right, bottom; }
        [DllImport("user32.dll")]
        private static extern uint GetDpiForWindow(IntPtr hwnd);
        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hwnd, int msg, IntPtr wParam, ref RECT lParam);
    }
}
