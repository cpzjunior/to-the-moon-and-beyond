| 🇺🇸 [en](CONTRIBUTING.md) | 🇧🇷 [pt-BR](CONTRIBUTING.pt-BR.md) | 🤖 [ai](CONTRIBUTING.ai.md) |
|---|---|---|

# Contributing

Bug fixes, gameplay ideas, balance adjustments, translations and clearer code or docs are welcome.
The code is meant to be read as much as played.

## Issues

For a bug, include the version (main menu), operating system, controls, stage, steps, what happened
and what you expected. For an idea, explain how it changes the way the game is played.

## Pull requests

Keep them focused. Open an issue first for new modes, new stages or architecture changes. Before opening:

- run `dotnet build` and `dotnet test`: warnings are errors;
- play the change at least once: tests do not show whether something is fun.

## Code

- Keep `Core/` free of MonoGame, and communicate through events.
- Document every public member and write every `using`.
- Write comments in English that explain why.
- Cover changes in `Core/` with tests, and back balance changes with [simulations](docs/04-progression/README.md#balance-by-simulation).

## Texts and assets

- A new text needs its key in the five files of `src/ToTheMoonAndBeyond/Content/Lang/`, in Latin-1.
- Update every version of a document: `.md`, `.pt-BR.md` and `.ai.md`. If you cannot translate, say so.
- Art stays as shapes and audio stays synthesized. New fonts need a license that allows redistribution.

## License

Contributions are distributed under the [MIT License](LICENSE).
