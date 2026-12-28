using System;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

using Softelvdm.SftDirectoryNET;
using Softelvdm.SftDirectoryNET.Controls;

namespace DemoSample {
    public partial class Form1 : Form {

        // the file types in comboFileTypes, for FileWildcards
        private readonly string[] fileTypes = { "", "*.txt;*.md;*.log;*.csv", "*.jpg;*.jpeg;*.png;*.gif;*.bmp", "*.cs;*.vb;*.cpp;*.h" };

        // the looks in comboButtonLook. Custom, with images of the application's own, is left out.
        private readonly ButtonLookEnum[] buttonLooks = { ButtonLookEnum.ThemedExplorer, ButtonLookEnum.ThemedSystem, ButtonLookEnum.System,
            ButtonLookEnum.Simple, ButtonLookEnum.ThemedAppearanceXP, ButtonLookEnum.ThemedAppearanceVista };

        public Form1() {
            InitializeComponent();

            // the list allows several selected items. Ctrl and Shift select as in File Explorer
            sftDirectory2.Tree.SelectionStyle = SelectionStyleEnum.MultipleItems;

            FillCombo(comboView, typeof(DirectoryViewEnum), sftDirectory2.View);
            FillCombo(comboMenu, typeof(ContextMenuStyleEnum), sftDirectory2.ContextMenuStyle);
            FillCombo(comboHidden, typeof(HiddenItemsEnum), sftDirectory2.HiddenItems);
            FillCombo(comboDarkMode, typeof(DarkModeEnum), sftDirectory2.DarkMode);
            FillCombo(comboHighContrast, typeof(HighContrastModeEnum), sftDirectory2.HighContrastMode);
            comboFileTypes.Items.AddRange(new object[] { "(all files)", "Text files", "Pictures", "Source code" });
            comboFileTypes.SelectedIndex = 0;
            comboButtonLook.Items.AddRange(new object[] { "Explorer", "Windows theme", "Windows", "Simple", "XP theme", "Vista theme" });
            comboButtonLook.SelectedIndex = 0;
            comboFlyby.Items.AddRange(new object[] { "Outline", "Underline", "None" });
            comboFlyby.SelectedIndex = 0;

            // the folder tree starts in the Documents folder
            sftDirectory1.Navigate(KnownFolderEnum.Documents);
            ShowSelection();
        }

        // On the .NET Framework, a ComboBox in a container keeps its old font when the window moves to a monitor with another
        // scale. Setting another font and then the inherited one again makes it use the new one.
        private void Form1_DpiChanged(object sender, DpiChangedEventArgs e) {
            BeginInvoke(new MethodInvoker(delegate {
                foreach (ComboBox c in groupOptions.Controls.OfType<ComboBox>()) {
                    using (System.Drawing.Font other = new System.Drawing.Font(Font.FontFamily, Font.Size + 1, Font.Style, Font.Unit)) {
                        c.Font = other;
                        c.Font = null;
                    }
                }
            }));
        }

        private void FillCombo(ComboBox combo, Type enumType, object current) {
            foreach (object value in Enum.GetValues(enumType))
                combo.Items.Add(value);
            combo.SelectedItem = current;
        }

        private SftDirectory[] AllDirectories() {
            return new SftDirectory[] { sftDirectory1, sftDirectory2, sftDirectory3, sftDirectory4 };
        }

        // Options

        // The view applies to the List and ComboList styles: details, icons of four sizes or tiles.
        private void comboView_SelectedIndexChanged(object sender, EventArgs e) {
            sftDirectory2.View = sftDirectory4.View = (DirectoryViewEnum)comboView.SelectedItem;
        }

        // Own is the control's menu with the commands its Allow properties permit, Shell is Windows' menu.
        private void comboMenu_SelectedIndexChanged(object sender, EventArgs e) {
            sftDirectory1.ContextMenuStyle = sftDirectory2.ContextMenuStyle = (ContextMenuStyleEnum)comboMenu.SelectedItem;
        }

        private void comboHidden_SelectedIndexChanged(object sender, EventArgs e) {
            foreach (SftDirectory d in AllDirectories())
                d.HiddenItems = (HiddenItemsEnum)comboHidden.SelectedItem;
        }

        private void comboDarkMode_SelectedIndexChanged(object sender, EventArgs e) {
            DarkModeEnum mode = (DarkModeEnum)comboDarkMode.SelectedItem;
            foreach (SftDirectory d in AllDirectories())
                d.DarkMode = mode;
            sftDirectoryAddressBar1.DarkMode = mode;
            sftOpenFileDialog1.DarkMode = sftSaveFileDialog1.DarkMode = sftFolderDialog1.DarkMode = mode;
        }

        private void comboHighContrast_SelectedIndexChanged(object sender, EventArgs e) {
            HighContrastModeEnum mode = (HighContrastModeEnum)comboHighContrast.SelectedItem;
            foreach (SftDirectory d in AllDirectories())
                d.HighContrastMode = mode;
            sftDirectoryAddressBar1.HighContrastMode = mode;
            sftOpenFileDialog1.HighContrastMode = sftSaveFileDialog1.HighContrastMode = sftFolderDialog1.HighContrastMode = mode;
        }

        // The tree always shows the folders. The list shows the files of the chosen types.
        private void comboFileTypes_SelectedIndexChanged(object sender, EventArgs e) {
            sftDirectory1.FileWildcards = sftDirectory2.FileWildcards = sftDirectory4.FileWildcards = fileTypes[comboFileTypes.SelectedIndex];
        }

        // The expand/collapse buttons of the folder tree and of the ComboTree dropdown.
        private void comboButtonLook_SelectedIndexChanged(object sender, EventArgs e) {
            sftDirectory1.Tree.ButtonLook = sftDirectory3.Tree.ButtonLook = buttonLooks[comboButtonLook.SelectedIndex];
        }

        // Outline highlights the item under the mouse pointer and the selected items as File Explorer does, the control's default.
        // Underline underlines the name under the mouse pointer and shows the selection in colors.
        private void comboFlyby_SelectedIndexChanged(object sender, EventArgs e) {
            foreach (SftDirectory d in AllDirectories()) {
                d.Tree.SelectionOutlineStyle = comboFlyby.SelectedIndex == 0 ? SelectionOutlineStyleEnum.UsingOutline : SelectionOutlineStyleEnum.UsingColors;
                d.Tree.FlybyHighlight = comboFlyby.SelectedIndex != 2;
                d.Tree.FlybyHighlightUnderline = comboFlyby.SelectedIndex == 1;
            }
        }

        // The buttons of the folder trees show while the mouse pointer is over them, as in File Explorer.
        private void checkFadeButtons_CheckedChanged(object sender, EventArgs e) {
            sftDirectory1.Tree.FadeExpandCollapseButtons = sftDirectory3.Tree.FadeExpandCollapseButtons = checkFadeButtons.Checked;
        }

        private void checkTreeFiles_CheckedChanged(object sender, EventArgs e) {
            sftDirectory1.ShowFiles = checkTreeFiles.Checked;
        }

        private void checkCheckBoxes_CheckedChanged(object sender, EventArgs e) {
            sftDirectory1.CheckBoxes = sftDirectory2.CheckBoxes = checkCheckBoxes.Checked;
            ShowSelection();
        }

        private void checkThumbnails_CheckedChanged(object sender, EventArgs e) {
            sftDirectory2.Icons.Thumbnails = sftDirectory4.Icons.Thumbnails = checkThumbnails.Checked;
        }

        private void checkWordWrap_CheckedChanged(object sender, EventArgs e) {
            sftDirectory2.WordWrap = checkWordWrap.Checked;
        }

        private void checkNavigation_CheckedChanged(object sender, EventArgs e) {
            sftDirectoryAddressBar1.ShowNavigationButtons = checkNavigation.Checked;
        }

        // The Reload button reads the folders of the list again, as F5 does.
        private void checkReload_CheckedChanged(object sender, EventArgs e) {
            sftDirectoryAddressBar1.ShowReloadButton = checkReload.Checked;
        }

        // Selection

        private void sftDirectory2_SelectionChanged(object sender, EventArgs e) {
            ShowSelection();
        }

        private void sftDirectory_CheckStateChanged(object sender, ShellItemEventArgs e) {
            ShowSelection();
        }

        // Folders the user chooses in the combo boxes, with Enter, a click or the arrow keys of the closed field
        private void sftDirectory3_SelectionCommitted(object sender, EventArgs e) {
            if (sftDirectory3.CurrentItem != null)
                sftDirectory1.Navigate(sftDirectory3.CurrentItem);
        }

        private void sftDirectory4_SelectionCommitted(object sender, EventArgs e) {
            ShellItemClass item = sftDirectory4.CurrentItem;
            if (item != null)
                labelSelection.Text = "Chosen in the combo box: " + ItemText(item);
        }

        // Items outside the file system, such as the entries of Control Panel, have no path.
        private static string ItemText(ShellItemClass item) {
            return item.Path.Length > 0 ? item.Path : item.Name;
        }

        private void ShowSelection() {
            ShellItemClass[] items = sftDirectory2.SelectedItems;
            string text = items.Length == 0 ? "(none)" : items.Length == 1 ? ItemText(items[0]) : items.Length + " items";
            if (checkCheckBoxes.Checked)
                text += ", checked in the tree: " + sftDirectory1.GetCheckedItems().Length;
            labelSelection.Text = "Selected: " + text;
        }

        // Dialogs

        private void buttonOpen_Click(object sender, EventArgs e) {
            sftOpenFileDialog1.CheckBoxes = checkDialogCheckBoxes.Checked;
            if (sftOpenFileDialog1.ShowDialog(this) == DialogResult.OK)
                MessageBox.Show(this, string.Join(Environment.NewLine, sftOpenFileDialog1.FileNames), "Open File");
        }

        private void buttonSave_Click(object sender, EventArgs e) {
            if (sftSaveFileDialog1.ShowDialog(this) == DialogResult.OK)
                MessageBox.Show(this, sftSaveFileDialog1.FileName, "Save File");
        }

        private void buttonFolder_Click(object sender, EventArgs e) {
            sftFolderDialog1.CheckBoxes = checkDialogCheckBoxes.Checked;
            if (sftFolderDialog1.ShowDialog(this) == DialogResult.OK)
                MessageBox.Show(this, string.Join(Environment.NewLine, sftFolderDialog1.SelectedPaths), "Choose Folder");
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
