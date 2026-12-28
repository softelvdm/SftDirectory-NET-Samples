Imports System.Runtime.InteropServices
Imports Softelvdm.SftDirectoryNET
Imports Softelvdm.SftDirectoryNET.Controls

Public Class Form1

    ' the names of the views, in the order of DirectoryViewEnum
    Private Shared ReadOnly viewNames() As String = {"&Details", "&Small icons", "&Medium icons", "&Large icons", "E&xtra large icons", "&Tiles"}

    ' the control the toolbar's commands apply to: the one the user was in last
    Private active As SftDirectory

    Public Sub New()
        InitializeComponent()

        ' the list allows several selected items. Ctrl and Shift select as in File Explorer
        SftDirectory2.Tree.SelectionStyle = SelectionStyleEnum.MultipleItems

        For Each view As DirectoryViewEnum In [Enum].GetValues(GetType(DirectoryViewEnum))
            Dim item As New ToolStripMenuItem(viewNames(CInt(view))) With {.Tag = view, .Checked = (view = SftDirectory2.View)}
            AddHandler item.Click, AddressOf ViewItem_Click
            ButtonView.DropDownItems.Add(item)
        Next

        active = SftDirectory2
        SftDirectory1.Navigate(KnownFolderEnum.Documents)
        UpdateCommands()
    End Sub

    ' Commands

    ' A button is enabled while its action is possible for the selected items of the active control (or its folder, for
    ' New folder and Paste) and the Allow property the action needs is True.
    Private Sub UpdateCommands()
        ButtonNewFolder.Enabled = active.CanDo(DirectoryActionEnum.NewFolder)
        ButtonCut.Enabled = active.CanDo(DirectoryActionEnum.Cut)
        ButtonCopy.Enabled = active.CanDo(DirectoryActionEnum.Copy)
        ButtonPaste.Enabled = active.CanDo(DirectoryActionEnum.Paste)
        ButtonDelete.Enabled = active.CanDo(DirectoryActionEnum.Delete)
        ButtonRename.Enabled = active.CanDo(DirectoryActionEnum.Rename)
        ButtonProperties.Enabled = active.CanDo(DirectoryActionEnum.Properties)
        ShowStatus()
    End Sub

    Private Sub Run(ByVal action As DirectoryActionEnum)
        active.Do(action)
        UpdateCommands()
    End Sub

    Private Sub ButtonNewFolder_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonNewFolder.Click
        Run(DirectoryActionEnum.NewFolder)
    End Sub

    Private Sub ButtonCut_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonCut.Click
        Run(DirectoryActionEnum.Cut)
    End Sub

    Private Sub ButtonCopy_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonCopy.Click
        Run(DirectoryActionEnum.Copy)
    End Sub

    Private Sub ButtonPaste_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonPaste.Click
        Run(DirectoryActionEnum.Paste)
    End Sub

    Private Sub ButtonDelete_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonDelete.Click
        Run(DirectoryActionEnum.Delete)
    End Sub

    Private Sub ButtonRename_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonRename.Click
        Run(DirectoryActionEnum.Rename)
    End Sub

    Private Sub ButtonProperties_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonProperties.Click
        Run(DirectoryActionEnum.Properties)
    End Sub

    Private Sub ViewItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        SftDirectory2.View = CType(CType(sender, ToolStripItem).Tag, DirectoryViewEnum)
        For Each item As ToolStripMenuItem In ButtonView.DropDownItems
            item.Checked = CType(item.Tag, DirectoryViewEnum) = SftDirectory2.View
        Next
    End Sub

    ' The tree shows the folders below the folder the user chooses. The desktop is the top folder at first.
    Private Sub ButtonTopFolder_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonTopFolder.Click
        SftFolderDialog1.SelectedPath = SftDirectory1.RootPath
        If SftFolderDialog1.ShowDialog(Me) = DialogResult.OK Then
            SftDirectory1.RootPath = SftFolderDialog1.SelectedPath
        End If
    End Sub

    ' The clipboard may have changed in another application.
    Private Sub Form1_Activated(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Activated
        UpdateCommands()
    End Sub

    ' Events of both controls

    Private Sub SftDirectory_Enter(ByVal sender As Object, ByVal e As EventArgs) Handles SftDirectory1.Enter, SftDirectory2.Enter
        active = CType(sender, SftDirectory)
        UpdateCommands()
    End Sub

    Private Sub SftDirectory_SelectionChanged(ByVal sender As Object, ByVal e As EventArgs) Handles SftDirectory1.SelectionChanged, SftDirectory2.SelectionChanged
        UpdateCommands()
    End Sub

    Private Sub SftDirectory_FolderLoaded(ByVal sender As Object, ByVal e As FolderLoadedEventArgs) Handles SftDirectory1.FolderLoaded, SftDirectory2.FolderLoaded
        If e.Folder Is SftDirectory2.CurrentFolder Then
            ShowStatus()
        End If
    End Sub

    Private Sub SftDirectory_FileOperationCompleted(ByVal sender As Object, ByVal e As FileOperationCompletedEventArgs) Handles SftDirectory1.FileOperationCompleted, SftDirectory2.FileOperationCompleted
        UpdateCommands()
        If Not e.Succeeded AndAlso Not e.Aborted Then
            LabelStatus.Text = e.ErrorText
        End If
    End Sub

    Private Sub SftDirectory_NavigationCompleted(ByVal sender As Object, ByVal e As NavigationCompletedEventArgs) Handles SftDirectory1.NavigationCompleted, SftDirectory2.NavigationCompleted
        If Not e.Succeeded Then
            LabelStatus.Text = e.ErrorText
        End If
    End Sub

    Private Sub ShowStatus()
        Dim folder As ShellItemClass = SftDirectory2.CurrentFolder
        If folder Is Nothing OrElse Not folder.IsLoaded Then
            LabelStatus.Text = ""
            Return
        End If
        Dim selected As Integer = SftDirectory2.SelectedItems.Length
        LabelStatus.Text = folder.Children.Length & " items" & If(selected > 0, ", " & selected & " selected", "")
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
