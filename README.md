# Groundwork

Small, engine-agnostic C# packages for games, each with its own tests. Take only the ones you need.

**[Dig through them on the website](https://progklb.github.io/groundwork/)**, where you can try each one in your browser.

| Layer | Package | What it does |
| --- | --- | --- |
| Foundation | [Foundation](src/Foundation) | Seeded random numbers, noise, grid points, an ordered map |
| Core | [Saves](src/Core/Saves) | Saves whole object graphs safely, and still loads them after the code changes |
| Core | [Sound](src/Core/Sound) | Describes sounds as recipes and renders them to samples |
| Core | [Geometry](src/Core/Geometry) | Builds low-poly meshes and 2D shapes in code, and writes .obj files |
| Core | [UtilityAI](src/Core/UtilityAI) | Lets agents choose actions by scoring how useful each one is |
| Core | [Genetics](src/Core/Genetics) | Genes with inheritance, mutation and populations |
| Core | [Needs](src/Core/Needs) | Needs that run down over time, grow urgent and do harm |
| Core | [Currency](src/Core/Currency) | Prices, wallets and bills in any number of currencies |
| Core | [Pathfinding](src/Core/Pathfinding) | Ways across grids, graphs and whole maps at once |
| Core | [Events](src/Core/Events) | Tells the rest of the game what happened |
| Core | [Dice](src/Core/Dice) | Dice such as 2d6+3, and d20 checks |
| Core | [Stats](src/Core/Stats) | Named stats with modifiers, and meters such as health |
| Core | [StateMachine](src/Core/StateMachine) | State machines written in a few lines, which can be nested |
| Core | [Timing](src/Core/Timing) | Timers, cooldowns, schedules and fixed steps |
| Core | [Motion](src/Core/Motion) | Springs, easing and tweens that make things feel alive |
| Core | [Logging](src/Core/Logging) | A small log with levels and topics |
| Core | [Names](src/Core/Names) | Invents names and short texts from rules, or in the style of examples |
| Systems | [Evolution](src/Systems/Evolution) | Evolves anything you can breed and score |
| Unity | [Sound for Unity](adapters/Unity/Sound) | Turns recipes into AudioClips and shows them in the Inspector |
| Unity | [Geometry for Unity](adapters/Unity/Geometry) | Turns meshes into Unity's, and takes Unity vectors and colours |
| Unity | [Toolkit for Unity](adapters/Unity/Toolkit) | Ready-made components for audio, cameras, movement, states, logging and singletons, and a few editor tools |

## Layers

```
your game
  adapters/Unity, adapters/Godot   wrap packages for one engine
  src/Systems                      combine Core packages
  src/Core                         one system each, using only Foundation
  src/Foundation                   uses nothing
```

A package may only use the layers below it, and nothing in `src` may mention an engine. The
[architecture tests](tests/Architecture.Tests/ArchitectureTests.cs) fail the build otherwise.

Everything in `src` targets .NET Standard 2.1 and C# 9, so it loads in Unity 6.3 as well as in Godot and ordinary .NET.

## Use it in a project

Add the repo as a submodule. The game then stays on one exact version, and you can edit the source from inside it.

```sh
git submodule add ../groundwork.git shared/groundwork
```

**.NET or Godot:** reference the projects you need.

```xml
<ProjectReference Include="../../shared/groundwork/src/Core/Saves/Groundwork.Saves.csproj" />
```

**Unity:** list the packages in `Packages/manifest.json`. A package's dependencies have to be listed too.

```json
"com.progklb.groundwork.sound": "file:../shared/groundwork/src/Core/Sound",
"com.progklb.groundwork.sound.unity": "file:../shared/groundwork/adapters/Unity/Sound"
```

Then add the assembly, such as `Groundwork.Sound`, to the references of your `.asmdef`.

After cloning a game that uses it, run `git submodule update --init`.

## Work on it

```sh
dotnet test                                 # everything
dotnet run --project samples/SoundDemo      # writes a few .wav files
dotnet run --project samples/GeometryDemo   # writes a small 3D scene as an .obj file
```

The rules for changing the library, adding packages, making versions and working in the submodule are in
[AGENTS.md](AGENTS.md).

## The website

It is in [`site`](site) and runs the real packages as WebAssembly. Every push to `main` publishes it. To see it on your own machine:

```
dotnet publish site -c Release -o artifacts/site
python3 -m http.server -d artifacts/site/wwwroot
```

## Licence

[MIT](LICENSE). Use it in anything, including games you sell, as long as you keep the copyright notice.
