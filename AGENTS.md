# Agent instructions: Groundwork

Rules for anyone, human or agent, who changes this library. This file is the source of truth. Tool-specific files such as
`CLAUDE.md` only import it, so put new rules here. The [README](README.md) says what the packages are and how to use them.

When a rule and a habit disagree, the rule wins. When this file and the code disagree, say so instead of guessing.

## The rules that matter most

1. **A package only uses the layers below it.** Core packages never use each other.
2. **Nothing in `src` knows an engine or a game.** Engines belong in `adapters`, and games in their own repos.
3. **Every package stands alone:** its own project, tests and README, and no NuGet dependencies.
4. **Several games depend on this.** A change that suits one must not quietly break another.
5. **`dotnet test` passes before every commit.** Never weaken a test to get there.

## Where code goes

| If it... | It goes in |
| --- | --- |
| does one job and needs nothing, or only Foundation | `src/Core/<Name>` |
| combines two or more Core packages | `src/Systems/<Name>` |
| is tiny, and at least two packages need it | `src/Foundation` |
| turns a package into something an engine can show, play or edit | `adapters/<Engine>/<Name>` |
| is a component or editor tool that only makes sense in Unity | `adapters/Unity/Toolkit` |
| mentions a creature, level, currency or balance number | the game, not here |

- **Add code when a second project needs it,** or when it is already generic and tested. Don't add it because it might be
  useful one day.
- **Keep Foundation small.** Everything depends on it, so every change to it reaches everyone.
- **When two Core packages seem to need each other,** pass the data in as a parameter, or combine them in a Systems package.
  Don't add a reference to get around the rule.
- **Keep adapters thin.** They convert and forward. Logic worth testing belongs in `src`, where the tests can reach it.

`tests/Architecture.Tests` enforces the layers. If it fails, change the design, not the test.

## Design

**Keep it simple (KISS).**
- Write the plainest code that does the job. A function beats a class, and a class beats a framework.
- Don't build options, hooks or abstractions that nobody uses yet (YAGNI).
- Write an interface only when there are two implementations, or when a test needs a fake.

**Don't repeat yourself (DRY).**
- Each rule, number or format has one home. For example, a field's `[Description]` is written once in `src`, and the Unity
  Inspector reads it from there.
- DRY is about knowledge, not about lines that look alike. A few repeated lines between two packages are better than a
  dependency between them.

**Object-oriented design (OOP and SOLID).**
- **One responsibility.** A class has one reason to change. If its summary needs "and" twice, split it.
- **Encapsulation.** Keep state private and expose read-only views. Offer methods that keep the object valid, not setters.
- **Composition over inheritance.** Classes are `sealed` unless they are meant to be extended.
- **Dependencies are handed in,** through constructors or parameters. Nothing looks for its collaborators.
- **Extend from outside.** A game adds its own content through data, delegates or a small interface, without editing the package.
- **Values behave like values.** Small types that are copied around are `readonly struct`s with equality.

**Predictable behaviour.**
- No static state that changes, and no singletons, in `src`. The Unity Toolkit has `Singleton<T>` and `GameLog` for games that want
  them, but no package depends on them being there.
- Never read the clock or create unseeded random numbers inside a package. Take time, a seed or an `Rng` as a parameter.
- The same input gives the same output. Games rely on this for saves and replays.
- Reject bad arguments at once, with a message that says what was wrong. Don't log and carry on.

## Code

- `src` and `adapters` must compile in Unity 6.3: **.NET Standard 2.1 and C# 9**. That rules out records, `init`, file-scoped
  namespaces and global usings. Tests, samples and the site use C# 12. Never set `latest`: it means something else on each SDK,
  and has broken the build on GitHub that way.
- Nullable reference types are on, and warnings are errors in `dotnet` builds.
- The namespace is the package name, such as `Groundwork.Saves`. One main public type per file, named after the file.
- PascalCase for types and members, `_camelCase` for private fields. In types that Unity serializes, such as `SynthLayer`,
  settings are public PascalCase fields.
- Every public type gets a `<summary>` in plain English that says what it is for. Comments explain why, not what.
- Make a type public only if a user of the package needs it. Everything public is a promise.
- Don't allocate in code that runs every frame or for every sample.

## Unity menus

Everything is under the name Groundwork, in the place where Unity users look for it. A test checks this.

| What | Where |
| --- | --- |
| Windows and commands | `Tools/Groundwork/<Name>` |
| Components | `Groundwork/<Group>/<Name>` in Add Component, where the group is the folder the script is in |
| Assets | `Groundwork/<Name>` in Create |

Names are what the user reads, so they have spaces and capitals: `Time Scale`. A game uses its own name in the same three places.

## Tests

- Every change in behaviour comes with a test, and every bug fix with a test that failed before it.
- Test what a user of the package would notice, not private details. Name tests like sentences:
  `Store_AFailedSave_LeavesTheOldOneAlone`.
- Use fixed seeds. Tests never depend on the time, the network or each other.
- `dotnet test` does **not** compile the Unity adapters. After changing one, or a public type it uses, open a game that uses
  it in Unity. If you can't, say plainly that it hasn't been checked there.

## Working in the submodule

Games hold this repo at `shared/groundwork`, pinned to one commit. It is a full git repo inside the game's repo, so a library
change is always **two commits: one here, then one in the game that moves its pin.**

**Changing the library from inside a game**

```sh
cd shared/groundwork
git switch main && git pull --ff-only    # a submodule starts on no branch, and commits made there are easily lost
# edit, then
dotnet test
git commit -am "Say what changed"        # git add new files first
cd ../..
# build and test the game against it, then
git add shared/groundwork
git commit -m "Update Groundwork: say why"
```

**Moving a game to a newer version**

```sh
git -C shared/groundwork fetch --tags
git -C shared/groundwork checkout v0.2.0
git add shared/groundwork                # then test the game and commit
```

- **Push the library before the game.** Otherwise the game points at a commit nobody else can fetch.
  `git push --recurse-submodules=check` refuses to push a game in that state.
- **Pin games to commits on `main`,** and to a tagged version for a release.
- **Never mix game code into a library commit,** and never copy library code into a game to change it there.
- **Don't discard changes you find in `shared/groundwork`.** They may be unpushed work. Run `git status` inside it first.
- `git submodule update` puts the submodule back on its pinned commit and takes it off its branch. Commit first.
- After cloning a game, or switching to a branch with another pin, run `git submodule update --init`.

## Changing something games already use

- **Look for its users first.** Search every game you can reach. If you can't reach one, say so.
- **Prefer adding to changing.** Keep the old way working and mark it `[Obsolete("Use X instead.")]` for one version, when that
  is cheap.
- **Renaming or moving a type can break saved games.** Saves store full type names, so a game needs a `Renamed(before, now)`
  entry for each type it saves. Nested types need their own. See the [Saves README](src/Core/Saves/README.md), and mark such
  a change **Breaking** in the changelog.
- **Never change or regenerate the `guid` in a `.meta` file.** Unity finds files by it. When you move or rename a file, move
  its `.meta` with it.

## Versions

The whole repo has one version. While it starts with 0, the middle number goes up for new features and breaking changes, and the
last for fixes. Changes to docs or tests alone need no new version.

For a new version, in one commit:

1. Pick a number that nobody has used, on any branch. Work on another machine may have taken the next one already:

   ```sh
   git fetch origin --tags
   git tag --sort=-v:refname | head -3
   git grep '<Version>' $(git for-each-ref --format='%(refname)' refs/heads refs/remotes) -- Directory.Build.props
   ```

2. Set it in `Directory.Build.props`.
3. Set it in every `package.json`, including `com.progklb.groundwork.*` under `dependencies`.
4. Add a `## x.y.z (date)` section to `CHANGELOG.md`, written for someone who uses the packages.
5. Run `dotnet test`, which checks that these agree, and commit.
6. Tag that commit once it is on `main`: `git tag -a vx.y.z -m "Groundwork x.y.z"`. Never move a tag that has been pushed.

## The website

https://progklb.github.io/groundwork/ is built from `site/` and published by every push to `main`. It shows each package's README, so
those are always current. The rest is up to you, in the same commit as the change:

- **When a package changes in a way its users notice,** check that its demo still shows it well, and its line in
  `site/wwwroot/finds.json` still describes it. Give a big new feature a place in the demo.
- **When an adapter is added,** give it a line in `finds.json` and a picture in `art.js`. No test checks adapters.
- **Build it and look at it** before you commit, in a wide and a narrow window. The README says how. `dotnet test` doesn't build the
  site, and when the build fails on GitHub, the old site simply stays up.

## Adding a package

1. Create `src/<Layer>/<Name>/` with `Groundwork.<Name>.csproj`, `Groundwork.<Name>.asmdef`, `package.json`, `csc.rsp` and
   `README.md`. Copy them from an existing package and change the names.
2. Give the `.csproj` and the `.asmdef` the same references.
3. Create `tests/<Name>.Tests`, and add both projects to `Groundwork.sln`.
4. Run `tools/make-metas.sh`, which gives new files their Unity `.meta` files.
5. Add it to the table in the README.
6. Put it on the website: a line in `site/wwwroot/finds.json`, a picture in `art.js`, and a demo made of `site/Demos/<Name>Demo.cs`
   and `site/wwwroot/demos/<Name>.js`. The page shows the package's README by itself.
7. Release a new version.

## Git

- One logical change per commit, once it builds and its tests pass. The message says what changed and why.
- Never credit an AI tool in a commit: no "Made with", "Generated by" or `Co-Authored-By` lines, and no session links.
- Tag every new version, as described under Versions, and nothing else.
- Don't push, or rewrite history that has been pushed, unless you were asked to.
- Never commit build output. It goes in `artifacts/`, because Unity would import any `.dll` it found beside the source.
