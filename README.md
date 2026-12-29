# SftDirectory/NET Samples

C# and VB.NET sample projects for **SftDirectory/NET 3.0**, Windows Forms folder and file controls for .NET 10 and the .NET Framework: a folder tree, a file list and combo boxes on the Windows shell namespace, the address bar of File Explorer, and folder, open and save dialogs. SftDirectory/NET is the successor of the SftDirectory 3.5 ActiveX control.

![The SftDirectory/NET DemoSample](images/sftdirectory-net.png)

**[Product page and free trial](https://softelvdm.com/Store/Product-Detail/Name/SftDirectory%20NET%203%200?ProductId=3144)** · **[Documentation](https://softelvdm.com/Documentation/SftDirectory%20NET%203%200)**

## What SftDirectory/NET does

- `SftDirectory` is a folder tree, a file list with columns or icons, or a combo box whose dropdown is a tree or a list, and a list linked to a tree shows the folder chosen in the tree, as File Explorer does
- Every folder of the Windows shell namespace, drives, network places, libraries, the desktop and virtual folders, with the names, icons, overlays and type names File Explorer shows, read in the background and updated when other programs change them
- Details with columns for any property of the Windows property system, small to extra large icons, tiles, and thumbnails of pictures, videos and documents
- Three-state check boxes, wildcards and regular expressions for files and folders, and Back, Forward and Up with a history
- Opening, copying and dragging out from the start. Renaming, deleting, pasting, new folders and dropping are each allowed by the application and go through Windows with its progress dialogs and the Recycle Bin
- The control's own context menu with the commands the application allows, or the Windows context menu
- `SftDirectoryAddressBar`, the address bar of File Explorer, and the dialogs `SftFolderDialog`, `SftOpenFileDialog` and `SftSaveFileDialog`, in which the application chooses the top folder, the columns, the filters and the texts
- Texts in English, French, German and Spanish that can be switched while the application runs
- Dark mode that follows the application or the Windows setting (`DarkMode` set to `Application` or `Auto`), Windows High Contrast, Per-Monitor v2 DPI, right-to-left layouts, and UI Automation for screen readers
- .NET 10 (or later) and .NET Framework 4.7 (or later), Visual Studio 2019 or later
- Applications you build with SftDirectory/NET ship royalty-free

## Samples

| Sample | C# | VB.NET | Shows |
| --- | --- | --- | --- |
| DemoSample | [CSharp/DemoSample](CSharp/DemoSample) | [VB/DemoSample](VB/DemoSample) | A folder tree and a file list linked to it with an address bar, and combo boxes in both combo styles, with options that change the view, the context menu, hidden items, dark mode, high contrast, the file types, check boxes, thumbnails and other properties, and buttons that open the three dialogs |
| EventViewer | [CSharp/EventViewer](CSharp/EventViewer) | [VB/EventViewer](VB/EventViewer) | The events of a folder tree with check boxes, a file list and a combo box, with options that allow file changes, refuse to open programs and leave out temporary files |
| Explorer | [CSharp/Explorer](CSharp/Explorer) | [VB/Explorer](VB/Explorer) | A file manager in two panes with an address bar, a toolbar and a status bar, in which the user may change files |

The documentation's [Samples](https://softelvdm.com/Documentation/SftDirectory%20NET%203%200/Topic/g_samples) topic has a page for each sample.

## Building the samples

1. Install SftDirectory/NET from the [product page](https://softelvdm.com/Store/Product-Detail/Name/SftDirectory%20NET%203%200?ProductId=3144). The free trial works. Setup installs the controls in `C:\Program Files (x86)\Softelvdm\SftDirectory NET 3.0\Bin`, where the sample projects look for them.
2. Open a sample's `.sln` file in Visual Studio and run it.

If the controls are installed in another folder, set the `SftDirectoryNETBin` environment variable to their `Bin` folder, or change the default in `Directory.Build.props`.

The samples are .NET Framework 4.8 projects. A .NET 10 project references the `Softelvdm.SftDirectoryNET` NuGet package that Setup installs, as described in [Using SftDirectory/NET with .NET 10](https://softelvdm.com/Documentation/SftDirectory%20NET%203%200/Topic/g_dotnet10).

## AI coding assistants

GitHub Copilot, Claude Code and other assistants that support remote MCP servers can search and read the SftDirectory/NET documentation through `https://softelvdm.com/mcp` after you sign in once with a softelvdm.com account. The documentation is also published as [llms.txt](https://softelvdm.com/llms.txt).

## License

The sample code in this repository is available under the [MIT License](LICENSE), so you can copy it into your own applications. SftDirectory/NET itself is commercial software, licensed under the [Softel vdm License Agreement](https://softelvdm.com/Purchase/License%20Agreement).
