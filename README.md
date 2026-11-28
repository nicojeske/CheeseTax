# 🧀 Cheese Tax

> **Disclaimer:** This mod is vibecoded. It was written with an AI coding assistant.

**A Slay the Spire 2 mod.** If you find a room full of cheese, you will pay the cheese tax.

When an event offers the **Chosen Cheese** relic, Cheese Tax plays *the cheese tax song*. In the current game version that is the **Room Full of Cheese** event (Acts 1 and 2), whose *Search* option grants the relic.

## Features

- 🎵 The song starts as soon as the Chosen Cheese option appears.
- 🚪 It keeps playing while you're in the event and stops when you leave the room (or when the song ends).
- 🔊 It uses the game's **SFX volume** slider.
- 👥 It works in multiplayer. Only the player whose event offers the cheese hears it.
- ✅ It doesn't change gameplay (`affects_gameplay: false`), so it won't block multiplayer lobbies.
- 📦 No dependencies. BaseLib isn't required.

## Installation

### Steam Workshop (recommended)

Subscribe on the [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3847535613), then enable **Cheese Tax** under *Settings → Mod Settings*.

### Manual

1. Download `CheeseTax.zip` from the [latest release](../../releases/latest).
2. Extract it into the game's `mods` folder. Create the folder if it doesn't exist. You should end up with `mods/CheeseTax/CheeseTax.dll`, `CheeseTax.json` and `CheeseTax.ogg`.

   | OS | Mods folder |
   | --- | --- |
   | Windows / Linux | `<Steam library>/steamapps/common/Slay the Spire 2/mods/` |
   | macOS | `.../Slay the Spire 2/SlayTheSpire2.app/Contents/MacOS/mods/` |

3. Start the game and enable **Cheese Tax** under *Settings → Mod Settings*.

## Trying it out

Start a run, open the dev console (`~`) and enter:

```
event ROOM_FULL_OF_CHEESE
```

## How it works

- A Harmony postfix on `EventModel.SetEventState` checks the options shown to the local player. If one of them carries Chosen Cheese (as the option's relic or in its hover tip), the song starts.
- A Harmony prefix on `EventRoom.Exit` stops the song when you leave the room.
- The song is a plain Ogg Vorbis file loaded at runtime with `AudioStreamOggVorbis.LoadFromFile`. It plays through a Godot `AudioStreamPlayer` on the `SFX` bus, so no `.pck` is needed.

The code is in [`CheeseTaxCode/`](CheeseTaxCode).

## Building from source

Requirements: the .NET SDK (9 or 10) and an installed copy of Slay the Spire 2. Godot / MegaDot isn't needed.

```sh
dotnet build
```

The build finds the game through Steam. If your game is somewhere else, create a `Directory.Build.props` next to the csproj. It's gitignored because the path is local to your machine:

```xml
<Project>
  <PropertyGroup>
    <Sts2Path>/path/to/steamapps/common/Slay the Spire 2</Sts2Path>
  </PropertyGroup>
</Project>
```

Each build copies `CheeseTax.dll`, `CheeseTax.json` and `CheeseTax.ogg` straight into the game's `mods/CheeseTax/` folder.

The original song is at `CheeseTax/audio/CheeseTax.opus`. To regenerate the `.ogg`:

```sh
ffmpeg -i CheeseTax.opus -c:a libvorbis -q:a 5 CheeseTax.ogg
```

## License

[MIT](LICENSE) © 2026 Nico Jeske

Built with [Alchyr's StS2 mod template](https://github.com/Alchyr/ModTemplate-StS2). Tested against game version v0.111.1.
