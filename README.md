# GameBase

**English** | [Português](README.pt-BR.md)

A Unity 6 (URP, 3D) base template for AI-guided game development, built on TDD and a modular architecture. This repository is the starting point for new games: clone it, derive from it and build with the rules already written down for the assistant (Claude Code) to follow.

## Philosophy (the 6 pillars)

1. **Game Database, always start with the data.** Gameplay values live in ScriptableObjects (`Definition`) registered in `GameDatabase.asset`, never in code.
2. **Simulation and View.** Rules live in plain, testable C# classes. MonoBehaviours are thin adapters and views.
3. **Dealing With Time.** Time enters through a single entry point (`SimulationLoop` and `ITickable`), so pause, time scale and deterministic tests come for free.
4. **Reusable Systems and Glue.** Each mechanic is an independent module in `Assets/Modules/`, documented and ready to publish.
5. **DOD and TDD.** Data is kept apart from logic, and logic starts from a failing test.
6. **Performance by Default.** No per-frame allocations in hot paths, pooling and cached references, so the code never makes the game heavy.

Details in `docs/arquitetura.md` and `docs/pilares/` (written in Portuguese).

## Requirements

- **Unity 6000.5.7f1** (through Unity Hub)
- **Git LFS:** run `git lfs install` after cloning. **This template holds no binary files** (see "Deriving a game"). The LFS setup in `.gitattributes` takes over in derived games
- **UnityYAMLMerge** for smart merging of scenes and prefabs, configured once per machine:

```powershell
git config merge.unityyamlmerge.name "Unity SmartMerge"
git config merge.unityyamlmerge.driver "\"C:/Program Files/Unity/Hub/Editor/6000.5.7f1/Editor/Data/Tools/UnityYAMLMerge.exe\" merge -p %O %B %A %A"
```

## Getting started

1. Clone the repository (or use it as a template) and open the folder in Unity Hub.
2. Open `Assets/_Project/Scenes/Main.unity`.
3. Run the tests with the editor closed: `powershell -ExecutionPolicy Bypass -File scripts/run-tests.ps1`, or use the Test Runner in the editor. All green means the setup is fine.

## Structure

| Path | Purpose |
|---|---|
| `Assets/GameBase/` | Reusable core (Core and Database) |
| `Assets/Modules/` | Mechanic modules. `Health/` is the living reference |
| `Assets/_Project/` | The game itself: scenes, settings, data and composition |
| `docs/` | Architecture, pillars and guides |
| `.claude/` | Rules per file type, commands and assistant permissions |
| `scripts/` | `run-tests.ps1` (test suite from the CLI), `new-metas.ps1` (creates missing `.meta` files) and `check-metas.ps1` (checks metas and binaries) |

## Developing with Claude Code

`CLAUDE.md` guides the assistant, and the rules in `.claude/rules/` load automatically by file type. Commands:

| Command | What it does |
|---|---|
| `/tdd <feature>` | Red, green, refactor flow that starts from the data |
| `/novo-modulo <Name>` | Full structure for a new module |
| `/novo-dado <Type> <name>` | New `Definition` instance registered in the database |
| `/rodar-testes [platform]` | Runs the suite from the CLI and reports failures |
| `/publicar-modulo <Name>` | Checklist and UPM files to publish a module |

## Deriving a game

Important: **this template repository holds no binary assets** (images, audio, models), because GitHub does not allow a repository with LFS content to be marked as a template. Art lives in the derived games, where the LFS setup in `.gitattributes` takes over automatically.

1. Create a new repository from this template.
2. Rename the product and company in `ProjectSettings > Player`.
3. Build mechanics as modules (`/novo-modulo`) and game-specific code in `_Project`.
4. A mature module can come back to the template or be published (`/publicar-modulo`).

## License

[MIT](LICENSE) © 2026 Gabriel Canarin Salazar.
