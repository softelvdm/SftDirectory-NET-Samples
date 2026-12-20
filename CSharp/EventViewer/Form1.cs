using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

using Softelvdm.SftDirectoryNET;

namespace EventViewer {
    public partial class Form1 : Form {

        // the files the Opening event refuses while checkRefusePrograms is checked
        private static readonly string[] programs = { ".exe", ".bat", ".cmd", ".msi", ".ps1", ".vbs", ".js" };

        public Form1() {
            InitializeComponent();
            sftDirectory1.Navigate(KnownFolderEnum.Documents);
        }

        private string strLastEvent = "";
        private bool fLastEventDup = false;

        // This is a small helper routine to show all properties and fields of an object
        private void DumpValues(string title, object o, string extra = "") {

            string s = extra;

            if (strLastEvent == title) {
                if (!fLastEventDup) {
                    s = "Additional " + title + " events ... now suppressed";
                    fLastEventDup = true;
                } else
                    return;
            } else {
                strLastEvent = title;
                fLastEventDup = false;

                PropertyInfo[] api = o.GetType().GetProperties();
                foreach (PropertyInfo pi in api)
                    s += pi.Name + "=" + Describe(pi.GetValue(o, new object[] { })) + " ";
                FieldInfo[] afi = o.GetType().GetFields();
                foreach (FieldInfo fi in afi)
                    s += fi.Name + "=" + Describe(fi.GetValue(o)) + " ";
            }

            ListViewItem item = listView1.Items.Add(new ListViewItem(new string[] { title, s }));
            listView1.SelectedItems.Clear();
            item.Selected = true;
            item.EnsureVisible();
        }

        // Items show their name, lists of items and paths the names they hold.
        private string Describe(object value) {
            if (value == null)
                return "null";
            if (value is ShellItemClass)
                return ((ShellItemClass)value).Name;
            if (value is string)
                return (string)value;
            if (value is IEnumerable)
                return "{" + string.Join(", ", ((IEnumerable)value).Cast<object>().Select(Describe)) + "}";
            return value.ToString();
        }

        private static string Title(object sender, string eventName) {
            return ((Control)sender).Name + "." + eventName;
        }

        private void buttonClear_Click(object sender, EventArgs e) {
            listView1.Items.Clear();
            strLastEvent = "";
            fLastEventDup = false;
        }

        // The user may rename, delete, paste, create folders and drop files only if the application allows it.
        private void checkAllowChanges_CheckedChanged(object sender, EventArgs e) {
            foreach (SftDirectory d in new SftDirectory[] { sftDirectory1, sftDirectory2 })
                d.AllowRename = d.AllowDelete = d.AllowPaste = d.AllowNewFolder = d.AllowDrop = checkAllowChanges.Checked;
        }

        // The Filtering event is raised as items are read, so the folders are read again.
        private void checkHideTemporary_CheckedChanged(object sender, EventArgs e) {
            sftDirectory1.Reload();
            sftDirectory2.Reload();
        }

        // Events of all three controls

        private void sftDirectory_CurrentFolderChanged(object sender, EventArgs e) {
            ShellItemClass folder = ((SftDirectory)sender).CurrentFolder;
            DumpValues(Title(sender, "CurrentFolderChanged"), e, "CurrentFolder=" + Describe(folder) + " ");
        }

        private void sftDirectory_SelectionChanged(object sender, EventArgs e) {
            DumpValues(Title(sender, "SelectionChanged"), e, "SelectedItems=" + Describe(((SftDirectory)sender).SelectedItems) + " ");
        }

        private void sftDirectory_NavigationCompleted(object sender, NavigationCompletedEventArgs e) {
            DumpValues(Title(sender, "NavigationCompleted"), e);
        }

        private void sftDirectory_FolderLoaded(object sender, FolderLoadedEventArgs e) {
            DumpValues(Title(sender, "FolderLoaded"), e);
        }

        private void sftDirectory_Filtering(object sender, FilteringEventArgs e) {
            // DumpValues(Title(sender, "Filtering"), e);  // deliberately suppressed, it occurs for every item read
            string name = e.Item.FileName;
            if (checkHideTemporary.Checked && !e.Item.IsFolder && (name.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase) || name.StartsWith("~$")))
                e.Exclude = true;
        }

        private void sftDirectory_CheckStateChanged(object sender, ShellItemEventArgs e) {
            DumpValues(Title(sender, "CheckStateChanged"), e, "CheckState=" + e.Item.CheckState + " ");
        }

        private void sftDirectory_Opening(object sender, OpeningEventArgs e) {
            if (checkRefusePrograms.Checked && programs.Contains(Path.GetExtension(e.Item.FileName).ToLowerInvariant())) {
                e.Cancel = true;
                DumpValues(Title(sender, "Opening (canceled, a program)"), e);
            } else
                DumpValues(Title(sender, "Opening"), e);
        }

        private void sftDirectory_FileOperationStarting(object sender, FileOperationStartingEventArgs e) {
            DumpValues(Title(sender, "FileOperationStarting"), e);

            // e.Cancel = true; would leave the files as they are
        }

        private void sftDirectory_FileOperationCompleted(object sender, FileOperationCompletedEventArgs e) {
            DumpValues(Title(sender, "FileOperationCompleted"), e);
        }

        private void sftDirectory_ContextMenuOpening(object sender, DirectoryMenuEventArgs e) {
            DumpValues(Title(sender, "ContextMenuOpening"), e);

            // with ContextMenuStyle Own, e.Menu can get commands of the application here
        }

        private void sftDirectory_DragStarting(object sender, DragStartingEventArgs e) {
            DumpValues(Title(sender, "DragStarting"), e);
        }

        private void sftDirectory_ItemDragOver(object sender, DirectoryDragEventArgs e) {
            DumpValues(Title(sender, "ItemDragOver"), e);
        }

        private void sftDirectory_ItemDragDrop(object sender, DirectoryDragEventArgs e) {
            DumpValues(Title(sender, "ItemDragDrop"), e);
        }

        private void sftDirectory_Enter(object sender, EventArgs e) {
            DumpValues(Title(sender, "Enter"), e);
        }

        private void sftDirectory_Leave(object sender, EventArgs e) {
            DumpValues(Title(sender, "Leave"), e);
        }

        // Events of the combo box

        private void sftDirectory3_SelectionCommitted(object sender, EventArgs e) {
            DumpValues("sftDirectory3.SelectionCommitted", e, "CurrentItem=" + Describe(sftDirectory3.CurrentItem) + " ");
        }

        private void sftDirectory3_DropDownOpening(object sender, System.ComponentModel.CancelEventArgs e) {
            DumpValues("sftDirectory3.DropDownOpening", e);
        }

        private void sftDirectory3_DropDownOpened(object sender, EventArgs e) {
            DumpValues("sftDirectory3.DropDownOpened", e);
        }

        private void sftDirectory3_DropDownClosed(object sender, DropDownClosedEventArgs e) {
            DumpValues("sftDirectory3.DropDownClosed", e);
        }
    }
}
