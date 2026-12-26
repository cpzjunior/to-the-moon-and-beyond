# AI Index

To the Moon and Beyond: One Leap For My Cheese is a single-player vertical platformer in C# with MonoGame (DesktopGL, .NET 10), built with the skill create-didactic-monogame. Code and docs are meant to teach. Concept: https://github.com/cpzjunior/project-ideas/tree/main/game-concepts/beginner/to-the-moon-and-beyond-one-leap-for-my-cheese

The explorer bounces automatically on meteors; the player steers and times a Super Bounce. Adventure has five stages where a cheese floats up and must be reached before its escape altitude; the endless climb scores the highest altitude.

## Project Facts

* Run: `dotnet run --project src/ToTheMoonAndBeyond`. Tests: `dotnet test`. First use: `dotnet tool restore`.
* `Directory.Build.props`: net10.0, nullable, no implicit usings, warnings as errors; missing XML docs on public members break the build (CS1591).
* `src/ToTheMoonAndBeyond/Core` is pure C# (System.Numerics), never references MonoGame. Other folders depend on it.
* World: 1 unit = 1 virtual pixel; altitude grows upward; column 720 units wide, wrapping; 50 units = 1 m; only `Rendering/ClimbCamera.cs` flips the axis.
* Physics (`PogoRules`): gravity 900, bounce 750 (312.5 units high), Super x1.3, booster x1.45, both capped at x1.7, fall limit 900, steering 380 units/s, ice keeps 25% of the acceleration and no braking.
* Timing (`BounceTimer`): press up to 0.12 s before or 0.06 s after landing; mistimed press locks the button 0.35 s and pressing meanwhile restarts the lock.
* Field (`MeteorField`): seeded, generated ahead; every main-path step is reachable with a plain bounce (tested).
* Endings (`Climb`): CheeseCaught (altitude reached), Fell (400 units below the peak), CheeseLost (time out).
* Saves in the folder chosen by `SaveFolder.Find` (application data, else home, else temporary with an on-screen warning): settings.json, progress.json.
* Game texts: `Content/Lang/{en,pt-BR,es,it,de}.json`, same keys and placeholders, Latin-1 only (tested). Docs: en, pt-BR, ai.
* Debug builds: F9 wins, F10 loses. All builds: F2 screenshot, F3 silent video through ffmpeg. Touch: left half steers (floating stick), a tap on the right half bounces; pause button on the right panel.
* Platforms: desktop (`src/ToTheMoonAndBeyond`), browser (`src/ToTheMoonAndBeyond.Web`) and Android (`src/ToTheMoonAndBeyond.Android`) share the source files; differences are behind `Platform/IGamePlatform.cs`. The last two are not in the solution and need .NET workloads. With touch, menus draw a directional pad, a confirm and a back button (`Rendering/TouchLayout.cs`, `UI/Menu.cs`) and a tap only selects a row; a second tap activates it. `IGamePlatform.Quit` closes the game (Android asks first and ends its process, because MonoGame's `Exit` only sends it to the background).
* Release: `scripts/publish.ps1` (PowerShell 7.4+), one self-contained package per runtime (Windows `.zip`, Linux and macOS `.tar.gz`, each x64 and ARM64), tag `v<version>`; csproj `<Version>` must equal `GameInfo.Version`.

## Content Index

* Architecture (layers, events, strategy, scenes, saves): docs/01-architecture/README.ai.md
* Pogo physics (integration, swept landing, timing, reachability): docs/02-pogo-physics/README.ai.md
* How-to recipes: docs/03-how-to/README.ai.md
* Progression (stages, stars, simulation results): docs/04-progression/README.ai.md
* Audio (synthesis, waltz): docs/05-audio/README.ai.md
* Contribution rules: CONTRIBUTING.ai.md

## Media

* Images (1280x720 PNG, English UI) in docs/media/images/: menu.png, options.png, adventure.png (stages), countdown.png, timing-ring.png, sea-of-tranquility.png, crumble-belt.png, ice-trail.png, drifting-orbit.png, deep-space.png, result.png.
* Videos (silent 1280x720 MP4) in docs/media/videos/: video-20261224-193034.mp4 (Sea of Tranquility, three-star win), video-20261224-193103.mp4 (Crumble Belt, fall at 43 m), video-20261224-193206.mp4 (Ice Trail, fall at 120 m).
