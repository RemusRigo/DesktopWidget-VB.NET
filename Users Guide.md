# DesktopWidget: User's Guide

> DesktopWidget is **in progress**: the clock and CPU widgets work, more widgets and features are planned.



## Downloads & Runtimes

Download the latest release from the [Releases page](https://github.com/RemusRigo/DesktopWidget-VB.NET/releases).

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

DesktopWidget is portable: there is no installer, and it does not need administrator rights.

1. Download and extract the folder that matches your system, e.g. `net4.8 x64`.
2. Copy the **whole folder** to a location of your choice, for example `D:\My Apps\DesktopWidget\`.
   Keep the `Widgets` folder next to `DesktopWidget.exe`: the widgets are loaded from there.
3. Double-click `DesktopWidget.exe`.

> If Windows blocks the file ("Windows protected your PC"), right-click `DesktopWidget.exe` →
> **Properties** → check **Unblock** → **OK**, then try again.



## Usage

DesktopWidget has no main window at the start: you see the widgets and an icon in the system tray, next to the Windows clock.
If you don't see the icon, click the **^** arrow there.

Only one copy runs at a time. If you start it again, a notification says that it is already running.

### Tray menu

Right-click the tray icon:

|Item|What it does|
|-|-|
|Widget name, e.g. **Digital Clock**|Opens or closes the widget; a check mark means it is open|
|**Widgets**|Opens the widget list|
|**Edit Mode**|Checked: widgets can be moved and resized and have a right-click menu. Unchecked: they are locked. Always unchecked when the app starts|
|**Options**|Opens the settings of the app|
|**Exit**|Closes all widgets and ends the app|

### Widget list

The list shows the file name, title and description of every widget in the `Widgets` folder.

The checkbox decides whether a widget runs when the app starts. It does not open or close the widget right away; use the tray menu for that.
A new widget is checked. Closing the list with **X** only hides it; the widgets keep running.

### Options

|Setting|Meaning|
|-|-|
|**Start at user login**|Starts DesktopWidget when you log in to Windows. Only for your Windows account|

**Ok** saves the setting; **Cancel** changes nothing.

If you disable DesktopWidget in Task Manager (**Startup apps**), the box is unchecked too. Check it and click **Ok** to enable it again.

If you move the DesktopWidget folder, start the app from the new place, open **Options** and click **Ok** once, so Windows finds it again.

### Moving and resizing a widget

Widgets stay on the desktop, behind your other windows.

1. Check **Edit Mode** in the tray menu.
2. Drag the widget with the left mouse button to move it. Drag an edge or a corner to resize it.
3. Uncheck **Edit Mode** again, so you don't change it by accident.

The position and size are saved when the widget closes, also with **Exit**. If you end the app from Task Manager, the changes are lost.

### Digital Clock

Shows the current time. With **Edit Mode** checked, right-click the clock for its menu:

|Item|What it does|
|-|-|
|**Settings...**|Opens the clock's settings|
|**Reset Size**|Gives the clock its original size again|
|**Close**|Closes the clock; open it again from the tray menu|

The settings:

|Setting|Meaning|
|-|-|
|**Solid**|Normal card, not see-through (default)|
|**Opacity**|The whole card fades, including the time|
|**Translucent**|Only the background fades; the time stays easy to read|
|**Opacity** slider|How visible the faded parts are, 20–100 % (default 80 %). Not used for **Solid**|

**Ok** saves the settings and uses them right away; **Cancel** changes nothing.

### CPU

Shows the load of the processor, updated every second: the number at the top is the average, and each bar is one core.
The numbers below the bars are the load in %; they are hidden if there is not enough room.

A core with two threads (Hyper-Threading, SMT) has two bars, like the logical processors in Task Manager.
Task Manager can show other values, because it also takes the clock speed into account.
On a PC with more than 64 logical processors, only one group of them is shown.

With **Edit Mode** checked, right-click the widget for **Reset Size** and **Close**.

### Adding and removing widgets

Exit the app, copy the `.widget` file into the `Widgets` folder (or delete it from there), then start the app again.

> ⚠ A widget is a program and runs with your rights. Use only widgets you trust.

A widget must be built for the same version of DesktopWidget. If one can't be loaded, a message names the file, and the other widgets still run.

### What DesktopWidget remembers

The settings are stored in the registry, in one key per widget: `HKEY_CURRENT_USER\Software\Remus RIGO\DesktopWidget-VB.NET\<widget name>`

|Value|Meaning|
|-|-|
|`Left` / `Top`|Position on the screen|
|`Width` / `Height`|Size in pixels|
|`RunAtStart`|1 = runs when the app starts, 0 = does not; missing = runs|
|`Mode`|Digital Clock only: 0 = Solid, 1 = Opacity, 2 = Translucent|
|`Opacity`|Digital Clock only: opacity in %|

**Start at user login** is stored as `DesktopWidget-VB.NET` in `HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run`.

If a saved position is no longer on any screen, for example because a monitor was removed, the widget opens at its default position.



## Uninstall

1. In **Options**, uncheck **Start at user login** and click **Ok**. Then choose **Exit** in the tray menu.
2. Delete the folder you copied in step 2 of *Install*.
3. Optional: remove the settings by running in a Command Prompt:
   ```
   reg delete "HKCU\Software\Remus RIGO\DesktopWidget-VB.NET" /f
   ```
