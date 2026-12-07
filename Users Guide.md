# Whisperer: User's Guide

> Whisperer is **in progress**: some categories in the tree are still empty.



## Downloads & Runtimes

Download the latest release from the [Releases page](https://github.com/RemusRigo/Whisperer-VB.NET/releases).

Each release contains one folder per framework and architecture:

|Folder|Target Framework|Architecture|Required Runtime|
|-|-|-|-|
|`net4.8 x64`|.NET Framework 4.8|64-bit|[.NET Framework 4.8](https://dotnet.microsoft.com/download/dotnet-framework/net48) (included in Windows 10/11)|
|`net4.8 x86`|.NET Framework 4.8|32-bit|[.NET Framework 4.8](https://dotnet.microsoft.com/download/dotnet-framework/net48) (included in Windows 10/11)|
|`net8.0 x64`|.NET 8.0|64-bit|[.NET 8.0 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/8.0)|
|`net8.0 x86`|.NET 8.0|32-bit|[.NET 8.0 Desktop Runtime (x86)](https://dotnet.microsoft.com/download/dotnet/8.0)|
|`net10.0 x64`|.NET 10.0|64-bit|[.NET 10.0 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/10.0)|
|`net10.0 x86`|.NET 10.0|32-bit|[.NET 10.0 Desktop Runtime (x86)](https://dotnet.microsoft.com/download/dotnet/10.0)|

> **Which one do I need?** On 64-bit Windows 10/11, use **x64**. The **net4.8** build runs without
> installing anything. For the .NET 8.0/10.0 builds, pick the version whose **Desktop Runtime** you
> already have installed, or install one from the links above.
> The plain ".NET Runtime" is not enough; those builds need the **Desktop** Runtime.

To check which runtimes are installed, run `dotnet --list-runtimes` and look for a `Microsoft.WindowsDesktop.App 8.x` or `10.x` line.



## Install

Whisperer is portable: there is no installer.

1. Download and extract the release to a folder, for example `D:\My Apps\Whisperer\`.
   Keep all the files together: `Whisperer.exe` needs `libUtilities.dll`, `libSW.dll`, `libVM.dll` and `libWindows.dll`.
2. Right-click `Whisperer.exe` → **Run as administrator** (needed for the *All Users* settings).
   The status bar shows whether Whisperer runs with administrator rights.

> If Windows blocks the file ("Windows protected your PC"), right-click `Whisperer.exe` →
> **Properties** → check **Unblock** → **OK**, then try again.



## Usage

Double-click a category in the tree on the left; its settings are shown on the right.
After an action, the status bar shows how long it took.
Right-click the window → **About** for version information.

### Microsoft Windows → AI

Check the options you want, then click **Run**:

* Disable Copilot
* Disable Recall
* Disable Cortana
* Disable Bing/Web Search
* Disable Search Suggestions
* Disable Search access Location
* Disable Search access Store
* **Remove AI features from:** Notepad, Paint

### Microsoft Windows → TaskBar

|Tab|Setting|
|-|-|
|**Current User**|**SearchBox**: how Search is shown on the taskbar; **Show Widgets**|
|**All Users**|**Disable Widgets** (needs administrator rights)|

### Microsoft Windows → Theme

|Setting|Options|
|-|-|
|**Apps**|Dark, Light|
|**System**|Dark, Light (taskbar, Start menu)|

Some changes take effect only after you restart File Explorer or sign out and in again.



## Uninstall

Delete the folder you created in step 1 of *Install*. Whisperer doesn't write its own settings.
