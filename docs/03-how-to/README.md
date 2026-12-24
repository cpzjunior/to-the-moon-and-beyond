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

## Publish a release

1. Set the same version in `<Version>` (csproj) and `GameInfo.Version`.
2. Run `./scripts/publish.ps1` in PowerShell 7.

It runs the tests and creates a self-contained zip per system in `artifacts/release/<version>/`.
