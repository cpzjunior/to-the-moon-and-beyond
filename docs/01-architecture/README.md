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

Keyboard, mouse, gamepad and the test bot implement `IExplorerController` and return an
`ExplorerCommand` (steering and button). They receive a read-only `IClimbView` and never move the
explorer: `Core` applies the same limits to all of them. This is the **Strategy** pattern.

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
