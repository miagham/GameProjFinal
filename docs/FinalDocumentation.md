# Bloom

**Game name** — Bloom  
**Genre** — Action / Adventure, 2D arcade  
**Platform** — Windows, keyboard and mouse

## Short description

Collect flowers, dodge bugs and race back to your burrow before time runs out.

## Long description

Guide a bunny through three gardens with three hearts and 60 seconds per garden. Collect every pink flower to unlock the burrow, then reach its entrance before the clock runs out. A golden flower is worth five regular flowers in points, but it won't open the burrow. With a few seconds left, is the detour worth it?

Bees patrol the lawn, a wasp gives chase and a beetle bounces across the final garden. Hedges, logs and rocks change the routes available to the bunny. A blue shield gives five seconds of protection. Flower and burrow locations change between runs, so a route that worked last time might lead straight into a bee this time.

| Garden | Pink flowers | Obstacles | Enemies | Time |
|---|---:|---:|---|---:|
| 1 | 5 | 2 | Two bees | 60 s |
| 2 | 8 | 4 | Two bees and a wasp | 60 s |
| 3 | 10 | 6 | Two bees, a wasp and a beetle | 60 s |

## Score and replay

Each pink flower gives 10 points. Each garden has one optional golden flower worth 50 points. A win with only pink flowers earns 230 points. Getting all three golden flowers raises that to 380. The best score is saved locally. After reaching 380, try finishing with all three hearts.

## Controls

| Input | Action |
|---|---|
| Enter | Start or continue after clearing a garden |
| WASD or arrows | Move, including diagonally |
| P | Pause or resume |
| Gear icon | Open audio settings from the menu, a game or pause |
| Mouse | Drag either volume bar, toggle mute or select Save & Close |
| Up / Down, Left / Right, M, Enter in settings | Select a channel, change volume, toggle mute and save |
| R on a win or loss | Restart at garden one with three hearts, zero points and a fresh timer |
| M on a win or loss | Return to the main menu |
| Esc outside settings | Exit |

Touching a bug without protection costs a heart. There is a short recovery period after damage. Losing all hearts or running out of time ends the run, even after the burrow opens. Entering the unlocked burrow in garden three wins the game.

## Running Bloom

Extract the entire release ZIP to a folder on Windows and launch Bloom.exe. Keep Content, the DLLs and all other files together. The framework-dependent build targets .NET 9 on Windows with DirectX 12. If prompted, install the matching .NET runtime. Local preferences and high scores are stored under `%LOCALAPPDATA%\Bloom`.

## Building from source

Open [Bloom.sln](../src/Bloom/Bloom.sln) with the .NET 9 SDK and Windows game development tools available. Restore NuGet packages, choose Release and rebuild. The project uses MonoGame Native and Windows DX12 3.8.5.1 plus the MonoGame content builder. Run from [the source folder](../src/Bloom/) with `dotnet build Bloom.csproj -c Release` as an alternative.

MGCB compiles the artwork, WAV files and fonts. The source font descriptions reference Segoe UI, which must be available on the build machine. File.spritefont builds as GameFont and TitleFont.spritefont builds as TitleFont. The game loads the compiled XNB files at runtime.

## Credits

- Mia G. (miagham) — original game concept, hand-drawn layout, design decisions, project integration and playtesting.
- OpenAI ChatGPT — implementation and debugging assistance, documentation support, generated pixel art and sprite preparation, and assistance generating the synthesized music and sound effects.
- MonoGame contributors — framework, Windows DX12 runtime and content pipeline.
- Microsoft — C#, .NET, Visual Studio and Segoe UI.

[Developer log](DeveloperLog.md) · [Postmortem and class diagram](Postmortem.md)
