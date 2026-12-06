# This project

This repository's own instructions: its conventions, the commands that build and test it, the domain it serves, and any standing tasks or prompts that belong to this project and no other. `CLAUDE.md` loads this file and every session reads it after the kit's rules.

The project-process kit writes this file once and never touches it again, and `CLAUDE.md` is the kit's, replaced whole every time the bootstrap runs, so anything written there is lost. Write here instead. Where this file and the kit disagree about this project, this file wins, except that nothing here lifts the branch rule: the work still happens on a branch and ends as a pull request.

## The game

Shallow Water is a canal-based game. The story is being written from scratch; nothing from earlier versions of it carries forward. The story bible is `docs/story/`, starting at `docs/story/README.md`: it is the source of truth for the series title, the world, the protagonist, the demo and every chapter after it.

It must be playable on every platform: web, PC, Xbox and PlayStation.

## Engine

Unity 6 LTS, targeting WebGPU for the web build. It reaches every platform above from one project.

The game logic lives in plain C# classes that know nothing about Unity. Unity scripts only connect that logic to scenes, input and rendering. That boundary keeps a later move to Unreal a translation of the Unity layer, not a rewrite of the game.

## Compiling and testing

Nothing in the cloud runs Unity, so the game layer is compiled and tested outside it, and nothing is pushed until it has been:

```
cd tests && python3 ../tools/dotnet_sdk dotnet test ShallowWater.Tests
```

That one command compiles every file under `Assets/Game` the way Unity compiles it, C# 9 against .NET Standard 2.1 with no engine reference, and then runs the unit tests against the result. A compile error or a failing test stops it. `scripts/check-before-push.sh` runs it, so `python3 tools/push_check` runs it before every push and *Run test suite* runs it on every pull request.

- **`tests/ShallowWater.Game`** is the compile gate: a project with no code of its own that takes in `Assets/Game/**/*.cs`. A new file under `Assets/Game` is in it without being listed. It is kept at Unity's language version on purpose, because code that builds under a later C# and not under C# 9 is what has stopped the project opening before.
- **`tests/ShallowWater.Tests`** holds the unit tests, in NUnit, the framework Unity's own test runner uses. One folder per folder of `Assets/Game`, one `<Subject>Tests.cs` per subject, each test named for the behaviour it holds in five words or fewer. A change to the game's logic brings its test with it; a rule that changes on purpose changes its test in the same pull request. The tests assert how the boat, the lines and the rifles behave, not the figures they are tuned to, so retuning a constant does not break them.
- **`tools/dotnet_sdk`** is the project-process kit's own tool. It fetches Microsoft's .NET SDK into the user's cache the first time it is run, in a few seconds, so a fresh cloud session, a project thread and GitHub's runner all have it with nothing installed by hand. The SDK is named in `tests/global.json`, not at the root, so that it never comes between an editor and the solution Unity generates there; that is why the command is run from `tests`.

The Unity layer in `Assets/Unity`, `Assets/Editor` and the shaders need the engine and are not compiled here. Unity is still the only check on those.

## Brand

The interface is drawn in one brand, the title and the HUD alike. `docs/design/brand.md` gives every colour, typeface, spacing and timing its role, and what it is never for; the tokens themselves are in `Assets/Unity/Resources/Hud/Brand.uss`. A new screen or widget reads those tokens and is built from the pieces the sheet lists, and no other stylesheet states a colour, a typeface or a duration of its own. A look the brand does not yet name is added to the brand first, with its role, and then used. The palettes that light the world are not part of it: `docs/graphics.md` describes those. The brand outside the interface is the brand kit in `docs/brand/README.md`: the logo and its lockups, the emblem, the rules for a picture, the voice, and the finished key art, store assets and promotional images. A title, a store page, a trailer card or a poster is made from the kit, and the kit names every colour by its token.
