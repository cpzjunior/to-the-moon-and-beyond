| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 1. Architecture

The game is one project split by folders. One rule holds it together: **`Core/` does not know MonoGame**.

| Folder | Job | Business application equivalent |
|---|---|---|
| `Core/` | Rules, physics, field, bot, progression | Domain |
| `Scenes/` | Screens and the flow between them | Controllers or pages |
| `Rendering/`, `UI/`, `Audio/` | What you see and hear | Views |
| `Input/`, `Settings/`, `Localization/` | Devices, files, texts | Infrastructure |
| `Platform/` | What changes between desktop, browser and Android | Infrastructure |
| `MoonGame.cs` | Creates and connects everything | Composition root |

Dependencies point only into Core. That is why the tests can play hundreds of climbs in seconds,
without a window.

## Events

`Climb` never plays a sound. It publishes what happened, and whoever cares reacts:

```csharp
_events.Publish(new SuperBounced(Explorer.Position, _chain));
```

`ClimbScene` subscribes in `Enter` and disposes the subscriptions in `Exit`. Forgetting the second half
would keep a dead scene alive and play every sound twice.

## Controllers

Keyboard, mouse, gamepad, touch and the test bot implement `IExplorerController` and return an
`ExplorerCommand` (steering and button). They receive a read-only `IClimbView` and never move the
explorer: `Core` applies the same limits to all of them. This is the **Strategy** pattern.

## One game, several platforms

`Platform/IGamePlatform.cs` lists everything that changes between systems: where the saves go,
whether the game can quit, whether it runs in a window, which controls exist.
Scenes ask it questions ("can I quit?") and never check which system they run on.

| Project | Platform class | Saves | Left out |
|---|---|---|---|
| `src/ToTheMoonAndBeyond` | `DesktopPlatform` | Files | — |
| `src/ToTheMoonAndBeyond.Web` | `WebPlatform` | The browser's `localStorage` | Captures, "Quit" |
| `src/ToTheMoonAndBeyond.Android` | `AndroidPlatform` | Files of the app | Captures, window options |

The web and Android projects include the source files of the desktop project, instead of
referencing a library, because each one compiles against a different MonoGame package.

Touch follows the same idea: `TouchStick` turns a finger into a direction and knows nothing about meteors.
A bounce counts when the finger lands, so a tap is as precise as a key.

## Rules are data

`ClimbRules`, `FieldMix`, `PogoRules` and `CheeseRules` are records. The endless climb is not a second game:
it is a `ClimbRules` whose `Cheese` is null. A new stage is a new entry in `StageCatalog`.

## Time instead of state

The altitude of the cheese and the position of drifting meteors are **pure functions of time**. Nothing needs
updating, replays match, and the bot can ask where a meteor *will* be.

## Scenes, screen and saves

- `SceneManager` changes scenes at the start of the next update, never in the middle of the current one.
- Everything is drawn on a virtual 1280x720 screen and scaled with black bars.
- `settings.json` and `progress.json` live in the user's application data (on Windows,
  `%APPDATA%\ToTheMoonAndBeyond`). They are sanitized on load: a broken file never stops the game.
  If that folder cannot be used, `SaveFolder` tries the home folder and then a temporary one, with a warning.
