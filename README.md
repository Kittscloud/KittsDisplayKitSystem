# KittsDisplayKitSystem
*LabAPI DisplayKit Tool*

[![License](https://img.shields.io/badge/License-AGPL%20v3.0-blue?style=for-the-badge)](https://github.com/Kittscloud/KittsDisplayKitSystem/blob/main/LICENSE) [![Downloads](https://img.shields.io/github/downloads/Kittscloud/KittsDisplayKitSystem/total?style=for-the-badge)](https://github.com/Kittscloud/ServerSpecificsSyncer/releases/latest) [![GitHub release](https://img.shields.io/github/v/release/Kittscloud/KittsDisplayKitSystem?style=for-the-badge)](https://github.com/Kittscloud/KittsDisplayKitSystem/releases/latest) [![](https://img.shields.io/badge/.NET-4.8.1-512BD4?logo=dotnet&logoColor=fff&style=for-the-badge)](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net481) [![GitHub stars](https://img.shields.io/github/stars/Kittscloud/KittsDisplayKitSystem?style=for-the-badge)](https://github.com/Kittscloud/KittsDisplayKitSystem/stargazers) [![GitHub issues](https://img.shields.io/github/issues/Kittscloud/KittsDisplayKitSystem?style=for-the-badge)](https://github.com/Kittscloud/KittsDisplayKitSystem/issues)

`KittsDisplayKitSystem` is a tool that makes using DisplayKit easier for `SCP Secret Laboratory` using `LabAPI`.

## Consider Supporting?
If you enjoy this project and would like to support future development, I would greatly appreciate it if you considered donating via my [`Ko-Fi`](https://ko-fi.com/kittscloud).

## Installation
All required files can be found in the [`latest release`](https://github.com/Kittscloud/KittsDisplayKitSystem/releases/latest).

**Required files**
- `KittsDisplayKitSystem.dll` (latest version)

**Installation**
- Place `KittsDisplayKitSystem.dll` in your `plugins` folder.

Run the server and you're set!

### Configurations:
| Parameter                   | Type     | Description                                                            | Default Value                            |
|-----------------------------|----------|------------------------------------------------------------------------|------------------------------------------|
| `Debug`                     | `bool`   | Sends debug logs to console.                                           | `false`                                  |

### Default YML Config File
```yml
# Sends debug logs to console
debug: false
```

### Want to use in your own project?
To install in your project, simply reference the `KittsDisplayKitSystem.dll` file, found in the [`latest release`](https://github.com/Kittscloud/KittsDisplayKitSystem/releases/latest).

Alternatively, you can use the `NuGet Package` which can be found here:
- [`KittsDisplayKitSystem`](https://www.nuget.org/packages/KittsDisplayKitSystem)

`KittsDisplayKitSystem` is a simple manager on top of the built-in DisplayKit used to handle and keep track of cnavases. This plugin also include a couple of help functions.

A simple example of using this plugin would be displaying text to a player when they jump, as shown below.

```cssharp
public override void OnPlayerJumped(PlayerJumpedEventArgs ev)
{
    // Display text to the player for 3 seconds
    ev.Player.ShowText("You jumped!", 24, DisplayPosition.Center(), time: 3f);

    // You can also create and show a custom canvas
    DisplayCanvas canvas = DisplayCanvas.Create();
    canvas.AddText("Custom canvas!");
    
    // Show the canvas
    ev.Player.GetDisplayKit().ShowCanvas(canvas);

    // Remove canvas after 10 seconds
    canvas.RemoveAfter(10f);

    // You can also assign Ids to canvases to retreive, remove or update them
    ev.Player.GetDisplayKit().ShowCanvas(canvas, "JumpMessage");

    // Retrieve or remove the canvas later
    ev.Player.GetDisplayKit().GetCanvas("JumpMessage");
    ev.Player.GetDisplayKit().RemoveCanvas("JumpMessage");
}```

## Found a bug or have feedback?
If you have found a bug please make an issue on GitHub or the quickest way is to message me on discord at `kittscloud`.

Also message me on discord if you have feedback for me, I'd appreciate it very much. Thank you!
