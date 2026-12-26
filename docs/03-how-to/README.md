| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 3. How-to recipes

## Add a text

Add the key to the five files in `Content/Lang/` and use `Text.Get("key")`, or `Text.Format` with `{0}`. Tests
check that keys and placeholders match and that every character exists in the fonts (Latin-1).

## Add a kind of meteor

1. Add the value to `MeteorKind`.
2. Give it a chance in `FieldMix` (and in `Lerp`) and pick it in `MeteorField.PickKind`.
3. Define its effect in `PogoRules.SpeedOf` or in `Climb.BounceOn`.
4. Draw it in `WorldArt.DrawMeteor`, with its own **shape**, not only a color.
5. Choose its sound in `ClimbScene.OnBounced`, and add a case to `Each_kind_bounces_with_its_own_speed`.

## Add a stage

1. Add the value to `StageId` and an entry in `StageCatalog`, in the same order.
2. Add its colors to `SkyPalette` and the keys `stage.<Id>` and `stage.<Id>.description`.
3. Simulate it ([chapter 4](../04-progression/README.md#balance-by-simulation)).

## Add an option

Add a property to `GameSettings` (sanitize it), a method to `GameServices` that applies and saves it, and a row to
`OptionsScene`.

<table>
<tr>
<td align="center"><img src="../media/images/options.png" alt="Options"><br><sub>Options</sub></td>
</tr>
</table>

## Add a sound

Add a value to `SoundCue`, a recipe in `AudioService` and play it from an event handler
([chapter 5](../05-audio/README.md)).

## Capture screenshots and videos

- **F2** saves a 1280x720 PNG to `Pictures/To the Moon and Beyond/`.
- **F3** starts and stops an MP4 in `Videos/To the Moon and Beyond/`. It needs `ffmpeg` on the `PATH`; on Windows,
  `winget install Gyan.FFmpeg`, then reopen the terminal or the IDE.

Videos are silent, because MonoGame does not expose the mixed audio. For sound, use OBS Studio. Stop with F3 or close
the window: the debugger's Stop button can leave a broken file.

A screenshot taken with F2 and a video recorded with F3 (click to open):

<table>
<tr>
<td align="center"><img src="../media/images/menu.png" alt="Main menu"><br><sub>Main menu</sub></td>
<td align="center"><a href="../media/videos/video-20261224-193034.mp4"><img src="../media/images/sea-of-tranquility.png" alt="Sea of Tranquility: three stars (24 s)"></a><br><sub>▶ Sea of Tranquility: three stars (24 s)</sub></td>
</tr>
</table>

The files used in these docs are in `docs/media/`.

## Build the browser and Android versions

Both compile the same source files as the desktop game; each project only adds an entry point
and one platform class. They are not in the solution, because they need extra tools and the
desktop game does not.

### Browser

**Uses:** the project `src/ToTheMoonAndBeyond.Web`, .NET compiled to WebAssembly, and a preview of
MonoGame, the first with web support.

**Install**, only once (`dotnet-serve` is a small web server for testing):

```bash
dotnet workload restore src/ToTheMoonAndBeyond.Web/ToTheMoonAndBeyond.Web.csproj
dotnet tool install -g dotnet-serve
```

**Build and test:**

```bash
dotnet publish src/ToTheMoonAndBeyond.Web -c Release -o artifacts/web
dotnet serve -d artifacts/web/wwwroot -p 8080
```

Open `http://localhost:8080`. Opening `index.html` from the disk does not work. To publish, send
the content of `artifacts/web/wwwroot` to itch.io or GitHub Pages as it is. Saves stay in the
player's browser.

### Android

**Uses:** the project `src/ToTheMoonAndBeyond.Android`, the stable MonoGame, the Android SDK and a JDK.
Visual Studio is not required.

**Install**, only once. The second command downloads the Android SDK and the JDK to `C:\android`
and accepts the Android licenses; the last two tell the build where they are. On Linux and macOS,
change the folders and set the two variables in your shell.

```powershell
dotnet workload install android
dotnet build src/ToTheMoonAndBeyond.Android -t:InstallAndroidDependencies -f net10.0-android "-p:AndroidSdkDirectory=C:\android\sdk" "-p:JavaSdkDirectory=C:\android\jdk" -p:AcceptAndroidSDKLicenses=True
[Environment]::SetEnvironmentVariable('ANDROID_HOME', 'C:\android\sdk', 'User')
[Environment]::SetEnvironmentVariable('JAVA_HOME', 'C:\android\jdk', 'User')
```

Open a new terminal afterwards. If you use Visual Studio, its ".NET Multi-platform App UI
development" workload replaces this step.

**Build and test**, with a phone connected (USB debugging on) or an emulator open:

```bash
dotnet build src/ToTheMoonAndBeyond.Android -t:Run
```

To get an `.apk` to copy to the phone, use `./scripts/publish.ps1 -Android`
([Publish a release](#publish-a-release)).

To support another system, implement `Platform/IGamePlatform.cs` in a new project like these.

## Publish a release

`scripts/publish.ps1` builds the packages players download. It runs on PowerShell 7.4+
(Windows, Linux or macOS):

1. Change the version in **two** places: `<Version>` in `ToTheMoonAndBeyond.csproj` and
   `GameInfo.Version` (shown on the menu). The script stops if they disagree.
2. Run `./scripts/publish.ps1` from the repository root. It runs the tests, publishes a
   self-contained Release build per system (players do not need .NET) and packs each one into
   `artifacts/release/<version>/`.
3. Create the `v<version>` tag (for example `v1.1.0`) on GitHub and attach the packages to the release.

The default is every desktop system MonoGame supports: Windows, Linux and macOS, each for x64
and ARM64. Choose fewer with `-Runtimes win-x64, linux-x64`. Release builds do not include the
debug keys (F9/F10). Windows packages are `.zip`; Linux and macOS ones are `.tar.gz`, which
keeps the permission to run the game. The macOS build is not notarized by Apple, so on the
first launch the player has to allow it in the system's privacy and security settings.

The script comes from the skill and finds the project, the name and the version by itself.
`-Web` adds the browser version as a `.zip` and `-Android` adds an `.apk`, signed with the
debug key of the computer that builds it: a phone only updates the game if the new `.apk` has
the same key.
