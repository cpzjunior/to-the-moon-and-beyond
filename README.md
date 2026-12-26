| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# To the Moon and Beyond: One Leap For My Cheese

A casual vertical platformer built with MonoGame (C#/.NET). A clumsy explorer on a pogo stick
bounces from meteor to meteor, in low gravity, after a cheese that floats higher and higher.

This is a **didactic game**, built with the skill
[create-didactic-monogame](https://github.com/cpzjunior/skills/tree/main/game-development/create-didactic-monogame):
the code is fully documented, and the [chapters](#learn-from-the-code) explain why it is built this way.

## Features

- **Low-gravity pogo physics:** you bounce by yourself; you steer and choose where to land.
- **Super Bounce:** press the button right before landing (or an instant after) to go much higher.
- **Four kinds of meteor:** rock, booster, fragile (breaks upon contact) and icy (you keep your
  momentum and steer poorly). Some of them drift sideways.
- **Adventure:** five stages, each with one new idea, and up to three stars for speed.
  Reach the cheese before it is lost forever in space.
- **Endless climb:** no cheese, growing difficulty, and your highest altitude as the score.
- **Options:** 5 languages (English, Português, Español, Italiano, Deutsch), three volumes, keyboard,
  mouse or gamepad, fullscreen, 4 menu color themes, timing ring and motion effects.
- **No art or sound files:** everything is drawn with shapes and synthesized in code.

## Screenshots

<table>
<tr>
<td align="center"><img src="docs/media/images/menu.png" alt="Main menu"><br><sub>Main menu</sub></td>
<td align="center"><img src="docs/media/images/adventure.png" alt="Stages, stars and best times"><br><sub>Stages, stars and best times</sub></td>
<td align="center"><img src="docs/media/images/timing-ring.png" alt="The ring lights up: press now"><br><sub>The ring lights up: press now</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/media/images/drifting-orbit.png" alt="Drifting Orbit: meteors with jets move"><br><sub>Drifting Orbit: meteors with jets move</sub></td>
<td align="center"><img src="docs/media/images/deep-space.png" alt="Deep Space: everything at once"><br><sub>Deep Space: everything at once</sub></td>
<td align="center"><img src="docs/media/images/result.png" alt="Result of a climb"><br><sub>Result of a climb</sub></td>
</tr>
</table>

## Videos

Click an image to open its video. The videos are silent.

<table>
<tr>
<td align="center"><a href="docs/media/videos/video-20261224-193034.mp4"><img src="docs/media/images/sea-of-tranquility.png" alt="Sea of Tranquility: three stars (24 s)"></a><br><sub>▶ Sea of Tranquility: three stars (24 s)</sub></td>
<td align="center"><a href="docs/media/videos/video-20261224-193103.mp4"><img src="docs/media/images/crumble-belt.png" alt="Crumble Belt: boosters, cracks and a fall (14 s)"></a><br><sub>▶ Crumble Belt: boosters, cracks and a fall (14 s)</sub></td>
<td align="center"><a href="docs/media/videos/video-20261224-193206.mp4"><img src="docs/media/images/ice-trail.png" alt="Ice Trail: sliding up to 120 m (31 s)"></a><br><sub>▶ Ice Trail: sliding up to 120 m (31 s)</sub></td>
</tr>
</table>

## Requirements

The desktop game only needs the [.NET 10 SDK](https://dotnet.microsoft.com/download). The other
versions are optional:

| Version | Project | MonoGame | Install besides .NET |
|---|---|---|---|
| Desktop (Windows, Linux, macOS) | `src/ToTheMoonAndBeyond` | DesktopGL 3.8.6.1 | Nothing |
| Browser | `src/ToTheMoonAndBeyond.Web` | WebGL2 3.8.7-preview.1 (a preview) | `wasm-tools` workload |
| Android 9 or newer | `src/ToTheMoonAndBeyond.Android` | Android 3.8.6.1 | `android` workload, Android SDK and a JDK |

The commands are in [Build the browser and Android versions](docs/03-how-to/README.md#build-the-browser-and-android-versions).

## Run

```bash
dotnet tool restore
dotnet run --project src/ToTheMoonAndBeyond
dotnet test
```

## How to play

| | Keyboard | Mouse | Gamepad | Touch |
|---|---|---|---|---|
| Steer | A/D or arrows | Move the pointer | Left stick or D-pad | Left thumb, anywhere on the left half |
| Super Bounce | Space, W or Up | Left click | A | Tap the right half |
| Menus | Arrows, Enter, Esc | Hover, click, wheel | D-pad, A, B | Buttons on the screen, or two taps on the row |
| Pause | Esc or P | — | Start | Button on the right panel |
| Fullscreen | F11 or Alt+Enter | — | — | — |
| Screenshot | F2 | — | — | — |
| Record video (needs ffmpeg) | F3 | — | — | — |

The keyboard is the default; change it in **Options**. A ring closes around the pogo stick when a
landing is near: press when it lights up. Pressing too early blocks the button for 0.35 s, and
pressing again meanwhile restarts the wait. Leave by one side of the column to enter by the other.
Falling below the screen ends the climb.

In Debug builds, **F9** wins and **F10** loses the current climb.

## Learn from the code

| Chapter | What you will learn |
|---|---|
| [1. Architecture](docs/01-architecture/README.md) | Layers, a pure Core, events, controllers, data instead of `if` |
| [2. Pogo physics](docs/02-pogo-physics/README.md) | The life of a frame, jumps, swept landing, the timing window, a field that is always climbable |
| [3. How-to recipes](docs/03-how-to/README.md) | Add a text, a meteor, a stage, a sound; capture screenshots and videos; publish |
| [4. Progression](docs/04-progression/README.md) | Stages, stars, saves and balance by simulation |
| [5. Audio](docs/05-audio/README.md) | Sounds and music without files |

The build enforces: warnings are errors, no implicit usings, nullable reference types and XML
documentation on every public member.

## Contributing and license

See [CONTRIBUTING](CONTRIBUTING.md). The code is under the [MIT License](LICENSE).

## Credits

Original concept: [To the Moon and Beyond: One Leap For My Cheese](https://github.com/cpzjunior/project-ideas/tree/main/game-concepts/beginner/to-the-moon-and-beyond-one-leap-for-my-cheese), from the
[project-ideas](https://github.com/cpzjunior/project-ideas) repository. The concept is inspired by Doodle Jump.

Fonts: [Archivo Black](https://github.com/Omnibus-Type/ArchivoBlack) and Anonymous Pro (Mark
Simonson), under the SIL Open Font License (see `src/ToTheMoonAndBeyond/Content/Fonts`).
Music and sound effects: original, generated by the game's code.
