Contribute only changes that improve gameplay, correctness, clarity, accessibility or teaching value.

* Keep `Core/` free of MonoGame; communicate through `EventBus` events.
* Document every public member with `/// <summary>`, write every `using`, keep the build free of warnings.
* Run `dotnet build` and `dotnet test`; cover changes in `Core/` with tests.
* Comments in English explain why.
* Rules are data: extend `PogoRules`, `FieldMix`, `ClimbRules` or `StageCatalog` before adding branches.
* The main path must stay climbable with plain bounces (`MeteorFieldTests`).
* Back balance changes with `Simulation.Run` results and update docs/04-progression.
* Add UI keys to all five `Content/Lang` files, Latin-1 only.
* Keep `.md`, `.pt-BR.md` and `.ai.md` in sync.
* No image, sound or music files; new fonts need redistribution rights.
* Keep csproj `<Version>` equal to `GameInfo.Version`.

Open an issue before new modes, stages or architecture changes. MIT License.
