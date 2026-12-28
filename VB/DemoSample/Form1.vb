Imports System.Linq
Imports System.Runtime.InteropServices
Imports Softelvdm.SftDirectoryNET
Imports Softelvdm.SftDirectoryNET.Controls

Public Class Form1

    ' the file types in ComboFileTypes, for FileWildcards
    Private ReadOnly fileTypes() As String = {"", "*.txt;*.md;*.log;*.csv", "*.jpg;*.jpeg;*.png;*.gif;*.bmp", "*.cs;*.vb;*.cpp;*.h"}

    ' the looks in ComboButtonLook. Custom, with images of the application's own, is left out.
    Private ReadOnly buttonLooks() As ButtonLookEnum = {ButtonLookEnum.ThemedExplorer, ButtonLookEnum.ThemedSystem, ButtonLookEnum.System,
        ButtonLookEnum.Simple, ButtonLookEnum.ThemedAppearanceXP, ButtonLookEnum.ThemedAppearanceVista}

    Public Sub New()
        InitializeComponent()

        ' the list allows several selected items. Ctrl and Shift select as in File Explorer
        SftDirectory2.Tree.SelectionStyle = SelectionStyleEnum.MultipleItems

        FillCombo(ComboView, GetType(DirectoryViewEnum), SftDirectory2.View)
        FillCombo(ComboMenu, GetType(ContextMenuStyleEnum), SftDirectory2.ContextMenuStyle)
        FillCombo(ComboHidden, GetType(HiddenItemsEnum), SftDirectory2.HiddenItems)
        FillCombo(ComboDarkMode, GetType(DarkModeEnum), SftDirectory2.DarkMode)
        FillCombo(ComboHighContrast, GetType(HighContrastModeEnum), SftDirectory2.HighContrastMode)
        ComboFileTypes.Items.AddRange(New Object() {"(all files)", "Text files", "Pictures", "Source code"})
        ComboFileTypes.SelectedIndex = 0
        ComboButtonLook.Items.AddRange(New Object() {"Explorer", "Windows theme", "Windows", "Simple", "XP theme", "Vista theme"})
        ComboButtonLook.SelectedIndex = 0
        ComboFlyby.Items.AddRange(New Object() {"Outline", "Underline", "None"})
        ComboFlyby.SelectedIndex = 0

        ' the folder tree starts in the Documents folder
        SftDirectory1.Navigate(KnownFolderEnum.Documents)
        ShowSelection()
    End Sub

    ' On the .NET Framework, a ComboBox in a container keeps its old font when the window moves to a monitor with another
    ' scale. Setting another font and then the inherited one again makes it use the new one.
    Private Sub Form1_DpiChanged(ByVal sender As Object, ByVal e As DpiChangedEventArgs) Handles Me.DpiChanged
        BeginInvoke(New MethodInvoker(
            Sub()
                For Each c As ComboBox In GroupOptions.Controls.OfType(Of ComboBox)()
                    Using other As New Font(Font.FontFamily, Font.Size + 1, Font.Style, Font.Unit)
                        c.Font = other
                        c.Font = Nothing
                    End Using
                Next
            End Sub))
    End Sub

    Private Sub FillCombo(ByVal combo As ComboBox, ByVal enumType As Type, ByVal current As Object)
        For Each value As Object In [Enum].GetValues(enumType)
            combo.Items.Add(value)
        Next
        combo.SelectedItem = current
    End Sub

    Private Function AllDirectories() As SftDirectory()
        Return New SftDirectory() {SftDirectory1, SftDirectory2, SftDirectory3, SftDirectory4}
    End Function

    ' Options

    ' The view applies to the List and ComboList styles: details, icons of four sizes or tiles.
    Private Sub ComboView_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboView.SelectedIndexChanged
        SftDirectory2.View = CType(ComboView.SelectedItem, DirectoryViewEnum)
        SftDirectory4.View = SftDirectory2.View
    End Sub

    ' Own is the control's menu with the commands its Allow properties permit, Shell is Windows' menu.
    Private Sub ComboMenu_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboMenu.SelectedIndexChanged
        SftDirectory1.ContextMenuStyle = CType(ComboMenu.SelectedItem, ContextMenuStyleEnum)
        SftDirectory2.ContextMenuStyle = SftDirectory1.ContextMenuStyle
    End Sub

    Private Sub ComboHidden_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboHidden.SelectedIndexChanged
        For Each d As SftDirectory In AllDirectories()
            d.HiddenItems = CType(ComboHidden.SelectedItem, HiddenItemsEnum)
        Next
    End Sub

    Private Sub ComboDarkMode_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboDarkMode.SelectedIndexChanged
        Dim mode As DarkModeEnum = CType(ComboDarkMode.SelectedItem, DarkModeEnum)
        For Each d As SftDirectory In AllDirectories()
            d.DarkMode = mode
        Next
        SftDirectoryAddressBar1.DarkMode = mode
        SftOpenFileDialog1.DarkMode = mode
        SftSaveFileDialog1.DarkMode = mode
        SftFolderDialog1.DarkMode = mode
    End Sub

    Private Sub ComboHighContrast_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboHighContrast.SelectedIndexChanged
        Dim mode As HighContrastModeEnum = CType(ComboHighContrast.SelectedItem, HighContrastModeEnum)
        For Each d As SftDirectory In AllDirectories()
            d.HighContrastMode = mode
        Next
        SftDirectoryAddressBar1.HighContrastMode = mode
        SftOpenFileDialog1.HighContrastMode = mode
        SftSaveFileDialog1.HighContrastMode = mode
        SftFolderDialog1.HighContrastMode = mode
    End Sub

    ' The tree always shows the folders. The list shows the files of the chosen types.
    Private Sub ComboFileTypes_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboFileTypes.SelectedIndexChanged
        Dim wildcards As String = fileTypes(ComboFileTypes.SelectedIndex)
        SftDirectory1.FileWildcards = wildcards
        SftDirectory2.FileWildcards = wildcards
        SftDirectory4.FileWildcards = wildcards
    End Sub

    ' The expand/collapse buttons of the folder tree and of the ComboTree dropdown.
    Private Sub ComboButtonLook_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboButtonLook.SelectedIndexChanged
        SftDirectory1.Tree.ButtonLook = buttonLooks(ComboButtonLook.SelectedIndex)
        SftDirectory3.Tree.ButtonLook = buttonLooks(ComboButtonLook.SelectedIndex)
    End Sub

    ' Outline highlights the item under the mouse pointer and the selected items as File Explorer does, the control's default.
    ' Underline underlines the name under the mouse pointer and shows the selection in colors.
    Private Sub ComboFlyby_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboFlyby.SelectedIndexChanged
        For Each d As SftDirectory In AllDirectories()
            d.Tree.SelectionOutlineStyle = If(ComboFlyby.SelectedIndex = 0, SelectionOutlineStyleEnum.UsingOutline, SelectionOutlineStyleEnum.UsingColors)
            d.Tree.FlybyHighlight = ComboFlyby.SelectedIndex <> 2
            d.Tree.FlybyHighlightUnderline = ComboFlyby.SelectedIndex = 1
        Next
    End Sub

    ' The buttons of the folder trees show while the mouse pointer is over them, as in File Explorer.
    Private Sub CheckFadeButtons_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles CheckFadeButtons.CheckedChanged
        SftDirectory1.Tree.FadeExpandCollapseButtons = CheckFadeButtons.Checked
        SftDirectory3.Tree.FadeExpandCollapseButtons = CheckFadeButtons.Checked
    End Sub

    Private Sub CheckTreeFiles_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles CheckTreeFiles.CheckedChanged
        SftDirectory1.ShowFiles = CheckTreeFiles.Checked
    End Sub

    Private Sub CheckCheckBoxes_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles CheckCheckBoxes.CheckedChanged
        SftDirectory1.CheckBoxes = CheckCheckBoxes.Checked
        SftDirectory2.CheckBoxes = CheckCheckBoxes.Checked
        ShowSelection()
    End Sub

    Private Sub CheckThumbnails_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles CheckThumbnails.CheckedChanged
        SftDirectory2.Icons.Thumbnails = CheckThumbnails.Checked
        SftDirectory4.Icons.Thumbnails = CheckThumbnails.Checked
    End Sub

    Private Sub CheckWordWrap_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles CheckWordWrap.CheckedChanged
        SftDirectory2.WordWrap = CheckWordWrap.Checked
    End Sub

    Private Sub CheckNavigation_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles CheckNavigation.CheckedChanged
        SftDirectoryAddressBar1.ShowNavigationButtons = CheckNavigation.Checked
    End Sub

    ' The Reload button reads the folders of the list again, as F5 does.
    Private Sub CheckReload_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles CheckReload.CheckedChanged
        SftDirectoryAddressBar1.ShowReloadButton = CheckReload.Checked
    End Sub

    ' Selection

    Private Sub SftDirectory2_SelectionChanged(ByVal sender As Object, ByVal e As EventArgs) Handles SftDirectory2.SelectionChanged
        ShowSelection()
    End Sub

    Private Sub SftDirectory_CheckStateChanged(ByVal sender As Object, ByVal e As ShellItemEventArgs) Handles SftDirectory1.CheckStateChanged, SftDirectory2.CheckStateChanged
        ShowSelection()
    End Sub

    ' Folders the user chooses in the combo boxes, with Enter, a click or the arrow keys of the closed field
    Private Sub SftDirectory3_SelectionCommitted(ByVal sender As Object, ByVal e As EventArgs) Handles SftDirectory3.SelectionCommitted
        If SftDirectory3.CurrentItem IsNot Nothing Then
            SftDirectory1.Navigate(SftDirectory3.CurrentItem)
        End If
    End Sub

    Private Sub SftDirectory4_SelectionCommitted(ByVal sender As Object, ByVal e As EventArgs) Handles SftDirectory4.SelectionCommitted
        Dim item As ShellItemClass = SftDirectory4.CurrentItem
        If item IsNot Nothing Then
            LabelSelection.Text = "Chosen in the combo box: " & ItemText(item)
        End If
    End Sub

    ' Items outside the file system, such as the entries of Control Panel, have no path.
    Private Shared Function ItemText(ByVal item As ShellItemClass) As String
        If item.Path.Length > 0 Then
            Return item.Path
        End If
        Return item.Name
    End Function

    Private Sub ShowSelection()
        Dim items() As ShellItemClass = SftDirectory2.SelectedItems
        Dim text As String
        If items.Length = 0 Then
            text = "(none)"
        ElseIf items.Length = 1 Then
            text = ItemText(items(0))
        Else
            text = items.Length & " items"
        End If
        If CheckCheckBoxes.Checked Then
            text &= ", checked in the tree: " & SftDirectory1.GetCheckedItems().Length
        End If
        LabelSelection.Text = "Selected: " & text
    End Sub

    ' Dialogs

    Private Sub ButtonOpen_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonOpen.Click
        SftOpenFileDialog1.CheckBoxes = CheckDialogCheckBoxes.Checked
        If SftOpenFileDialog1.ShowDialog(Me) = DialogResult.OK Then
            MessageBox.Show(Me, String.Join(Environment.NewLine, SftOpenFileDialog1.FileNames), "Open File")
        End If
    End Sub

    Private Sub ButtonSave_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonSave.Click
        If SftSaveFileDialog1.ShowDialog(Me) = DialogResult.OK Then
            MessageBox.Show(Me, SftSaveFileDialog1.FileName, "Save File")
        End If
    End Sub

    Private Sub ButtonFolder_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonFolder.Click
        SftFolderDialog1.CheckBoxes = CheckDialogCheckBoxes.Checked
        If SftFolderDialog1.ShowDialog(Me) = DialogResult.OK Then
            MessageBox.Show(Me, String.Join(Environment.NewLine, SftFolderDialog1.SelectedPaths), "Choose Folder")
        End If
    End Sub

    ' Windows Forms on .NET Framework lays out a form that opens on a monitor whose scaling differs from the primary monitor's
    ' for the primary monitor and never scales it; the message it missed makes it scale for the monitor the window is on.
    ' It is sent before the Load event, whose handlers can then measure texts in the scaled font.
    Protected Overrides Sub OnLoad(e As EventArgs)
        Dim dpi As Integer = CInt(GetDpiForWindow(Handle))
        If dpi <> DeviceDpi Then
            Dim factor As Single = dpi / CSng(DeviceDpi)
            Dim size As Size = SizeFromClientSize(ClientSize)
            Dim bounds As New RECT With {.left = Me.Left, .top = Me.Top, .right = Me.Left + CInt(Math.Round(size.Width * factor)), .bottom = Me.Top + CInt(Math.Round(size.Height * factor))}
            SendMessage(Handle, WM_DPICHANGED, New IntPtr(dpi << 16 Or dpi), bounds)
        End If
        MyBase.OnLoad(e)
    End Sub

    ' The new window has the frame of its monitor, which leaves more or less room inside than the form was laid out for.
    Protected Overrides Sub CreateHandle()
        Dim client As Size = ClientSize
        SuspendLayout()
        MyBase.CreateHandle()
        If GetDpiForWindow(Handle) <> DeviceDpi AndAlso WindowState = FormWindowState.Normal Then
            Me.Size += client - ClientSize
        End If
        ResumeLayout()
    End Sub

    Private Const WM_DPICHANGED As Integer = &H2E0
    <StructLayout(LayoutKind.Sequential)>
    Private Structure RECT
        Public left, top, right, bottom As Integer
    End Structure
    <DllImport("user32.dll")>
    Private Shared Function GetDpiForWindow(hwnd As IntPtr) As UInteger
    End Function
    <DllImport("user32.dll")>
    Private Shared Function SendMessage(hwnd As IntPtr, msg As Integer, wParam As IntPtr, ByRef lParam As RECT) As IntPtr
    End Function
End Class
