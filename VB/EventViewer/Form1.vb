Imports System.Collections
Imports System.IO
Imports System.Linq
Imports System.Reflection
Imports System.Runtime.InteropServices
Imports Softelvdm.SftDirectoryNET

Public Class Form1

    ' the files the Opening event refuses while CheckRefusePrograms is checked
    Private Shared ReadOnly programs() As String = {".exe", ".bat", ".cmd", ".msi", ".ps1", ".vbs", ".js"}

    Private strLastEvent As String = ""
    Private fLastEventDup As Boolean = False

    Public Sub New()
        InitializeComponent()
        SftDirectory1.Navigate(KnownFolderEnum.Documents)
    End Sub

    ' This is a small helper routine to show all properties and fields of an object
    Private Sub DumpValues(ByVal title As String, ByVal o As Object, Optional ByVal extra As String = "")

        Dim s As String = extra

        If strLastEvent = title Then
            If Not fLastEventDup Then
                s = "Additional " + title + " events ... now suppressed"
                fLastEventDup = True
            Else
                Return
            End If
        Else
            strLastEvent = title
            fLastEventDup = False

            Dim api() As PropertyInfo = o.GetType().GetProperties()
            For Each pi As PropertyInfo In api
                s += pi.Name + "=" + Describe(pi.GetValue(o, New Object() {})) + " "
            Next
            Dim afi() As FieldInfo = o.GetType().GetFields()
            For Each fi As FieldInfo In afi
                s += fi.Name + "=" + Describe(fi.GetValue(o)) + " "
            Next
        End If

        Dim item As ListViewItem = ListView1.Items.Add(New ListViewItem(New String() {title, s}))
        ListView1.SelectedItems.Clear()
        item.Selected = True
        item.EnsureVisible()
    End Sub

    ' Items show their name, lists of items and paths the names they hold.
    Private Function Describe(ByVal value As Object) As String
        If value Is Nothing Then
            Return "null"
        ElseIf TypeOf value Is ShellItemClass Then
            Return CType(value, ShellItemClass).Name
        ElseIf TypeOf value Is String Then
            Return CStr(value)
        ElseIf TypeOf value Is IEnumerable Then
            Return "{" & String.Join(", ", CType(value, IEnumerable).Cast(Of Object)().Select(Function(v) Describe(v))) & "}"
        End If
        Return value.ToString()
    End Function

    Private Shared Function Title(ByVal sender As Object, ByVal eventName As String) As String
        Return CType(sender, Control).Name & "." & eventName
    End Function

    Private Sub ButtonClear_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonClear.Click
        ListView1.Items.Clear()
        strLastEvent = ""
        fLastEventDup = False
    End Sub

    ' The user may rename, delete, paste, create folders and drop files only if the application allows it.
    Private Sub CheckAllowChanges_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles CheckAllowChanges.CheckedChanged
        For Each d As SftDirectory In New SftDirectory() {SftDirectory1, SftDirectory2}
            d.AllowRename = CheckAllowChanges.Checked
            d.AllowDelete = CheckAllowChanges.Checked
            d.AllowPaste = CheckAllowChanges.Checked
            d.AllowNewFolder = CheckAllowChanges.Checked
            d.AllowDrop = CheckAllowChanges.Checked
        Next
    End Sub

    ' The Filtering event is raised as items are read, so the folders are read again.
    Private Sub CheckHideTemporary_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles CheckHideTemporary.CheckedChanged
        SftDirectory1.Reload()
        SftDirectory2.Reload()
    End Sub

    ' Events of all three controls

    Private Sub SftDirectory_CurrentFolderChanged(ByVal sender As Object, ByVal e As EventArgs) Handles SftDirectory1.CurrentFolderChanged, SftDirectory2.CurrentFolderChanged, SftDirectory3.CurrentFolderChanged
        Dim folder As ShellItemClass = CType(sender, SftDirectory).CurrentFolder
        DumpValues(Title(sender, "CurrentFolderChanged"), e, "CurrentFolder=" & Describe(folder) & " ")
    End Sub

    Private Sub SftDirectory_SelectionChanged(ByVal sender As Object, ByVal e As EventArgs) Handles SftDirectory1.SelectionChanged, SftDirectory2.SelectionChanged, SftDirectory3.SelectionChanged
        DumpValues(Title(sender, "SelectionChanged"), e, "SelectedItems=" & Describe(CType(sender, SftDirectory).SelectedItems) & " ")
    End Sub

    Private Sub SftDirectory_NavigationCompleted(ByVal sender As Object, ByVal e As NavigationCompletedEventArgs) Handles SftDirectory1.NavigationCompleted, SftDirectory2.NavigationCompleted, SftDirectory3.NavigationCompleted
        DumpValues(Title(sender, "NavigationCompleted"), e)
    End Sub

    Private Sub SftDirectory_FolderLoaded(ByVal sender As Object, ByVal e As FolderLoadedEventArgs) Handles SftDirectory1.FolderLoaded, SftDirectory2.FolderLoaded, SftDirectory3.FolderLoaded
        DumpValues(Title(sender, "FolderLoaded"), e)
    End Sub

    Private Sub SftDirectory_Filtering(ByVal sender As Object, ByVal e As FilteringEventArgs) Handles SftDirectory1.Filtering, SftDirectory2.Filtering
        ' DumpValues(Title(sender, "Filtering"), e)  ' deliberately suppressed, it occurs for every item read
        Dim name As String = e.Item.FileName
        If CheckHideTemporary.Checked AndAlso Not e.Item.IsFolder AndAlso (name.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase) OrElse name.StartsWith("~$")) Then
            e.Exclude = True
        End If
    End Sub

    Private Sub SftDirectory_CheckStateChanged(ByVal sender As Object, ByVal e As ShellItemEventArgs) Handles SftDirectory1.CheckStateChanged, SftDirectory2.CheckStateChanged
        DumpValues(Title(sender, "CheckStateChanged"), e, "CheckState=" & e.Item.CheckState.ToString() & " ")
    End Sub

    Private Sub SftDirectory_Opening(ByVal sender As Object, ByVal e As OpeningEventArgs) Handles SftDirectory1.Opening, SftDirectory2.Opening
        If CheckRefusePrograms.Checked AndAlso programs.Contains(Path.GetExtension(e.Item.FileName).ToLowerInvariant()) Then
            e.Cancel = True
            DumpValues(Title(sender, "Opening (canceled, a program)"), e)
        Else
            DumpValues(Title(sender, "Opening"), e)
        End If
    End Sub

    Private Sub SftDirectory_FileOperationStarting(ByVal sender As Object, ByVal e As FileOperationStartingEventArgs) Handles SftDirectory1.FileOperationStarting, SftDirectory2.FileOperationStarting
        DumpValues(Title(sender, "FileOperationStarting"), e)

        ' e.Cancel = True would leave the files as they are
    End Sub

    Private Sub SftDirectory_FileOperationCompleted(ByVal sender As Object, ByVal e As FileOperationCompletedEventArgs) Handles SftDirectory1.FileOperationCompleted, SftDirectory2.FileOperationCompleted
        DumpValues(Title(sender, "FileOperationCompleted"), e)
    End Sub

    Private Sub SftDirectory_ContextMenuOpening(ByVal sender As Object, ByVal e As DirectoryMenuEventArgs) Handles SftDirectory1.ContextMenuOpening, SftDirectory2.ContextMenuOpening
        DumpValues(Title(sender, "ContextMenuOpening"), e)

        ' with ContextMenuStyle Own, e.Menu can get commands of the application here
    End Sub

    Private Sub SftDirectory_DragStarting(ByVal sender As Object, ByVal e As DragStartingEventArgs) Handles SftDirectory1.DragStarting, SftDirectory2.DragStarting
        DumpValues(Title(sender, "DragStarting"), e)
    End Sub

    Private Sub SftDirectory_ItemDragOver(ByVal sender As Object, ByVal e As DirectoryDragEventArgs) Handles SftDirectory1.ItemDragOver, SftDirectory2.ItemDragOver
        DumpValues(Title(sender, "ItemDragOver"), e)
    End Sub

    Private Sub SftDirectory_ItemDragDrop(ByVal sender As Object, ByVal e As DirectoryDragEventArgs) Handles SftDirectory1.ItemDragDrop, SftDirectory2.ItemDragDrop
        DumpValues(Title(sender, "ItemDragDrop"), e)
    End Sub

    Private Sub SftDirectory_Enter(ByVal sender As Object, ByVal e As EventArgs) Handles SftDirectory1.Enter, SftDirectory2.Enter, SftDirectory3.Enter
        DumpValues(Title(sender, "Enter"), e)
    End Sub

    Private Sub SftDirectory_Leave(ByVal sender As Object, ByVal e As EventArgs) Handles SftDirectory1.Leave, SftDirectory2.Leave, SftDirectory3.Leave
        DumpValues(Title(sender, "Leave"), e)
    End Sub

    ' Events of the combo box

    Private Sub SftDirectory3_SelectionCommitted(ByVal sender As Object, ByVal e As EventArgs) Handles SftDirectory3.SelectionCommitted
        DumpValues("SftDirectory3.SelectionCommitted", e, "CurrentItem=" & Describe(SftDirectory3.CurrentItem) & " ")
    End Sub

    Private Sub SftDirectory3_DropDownOpening(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles SftDirectory3.DropDownOpening
        DumpValues("SftDirectory3.DropDownOpening", e)
    End Sub

    Private Sub SftDirectory3_DropDownOpened(ByVal sender As Object, ByVal e As EventArgs) Handles SftDirectory3.DropDownOpened
        DumpValues("SftDirectory3.DropDownOpened", e)
    End Sub

    Private Sub SftDirectory3_DropDownClosed(ByVal sender As Object, ByVal e As DropDownClosedEventArgs) Handles SftDirectory3.DropDownClosed
        DumpValues("SftDirectory3.DropDownClosed", e)
    End Sub

    ' Windows Forms scales a ListView with its form, but not the widths of its columns.
    Private Sub Form1_DpiChanged(ByVal sender As Object, ByVal e As DpiChangedEventArgs) Handles Me.DpiChanged
        For Each column As ColumnHeader In ListView1.Columns
            column.Width = CInt(Math.Round(column.Width * e.DeviceDpiNew / CSng(e.DeviceDpiOld)))
        Next
    End Sub

    ' Windows Forms gives a ListView its new font without drawing it again.
    Private Sub ListView1_DpiChangedAfterParent(ByVal sender As Object, ByVal e As EventArgs) Handles ListView1.DpiChangedAfterParent
        ListView1.Invalidate(True)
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
