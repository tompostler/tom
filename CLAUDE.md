# tom

## Build and test

```sh
dotnet build src/tom.slnx
dotnet test src/tests/tests.csproj
dotnet run --project src/tom -f net11.0 -- <args>
```

Validate a change to a CLI command by running it with `dotnet run`, without asking first.
Run it on each target framework when the change depends on the runtime or the OS, and keep any files it reads or writes in the session scratchpad.

`global.json` pins the SDK and the `Microsoft.Build.NoTargets` version for `_repo`, and `.config/dotnet-tools.json` pins `nbgv`.
Central package management, so package versions go in `Directory.Packages.props` and the `PackageReference` in the csproj carries no version.

## Projects

- `util` is the `Unlimitedinf.Utilities` package and `tom` is the `Unlimitedinf.Tom` dotnet tool; both ship for every framework in `Directory.Build.props`.
- `tom.exe` is the self-contained single-file build of the same CLI that CI publishes for win-x64 and linux-x64.
  Apart from its own copy of `Program.cs`, it has no code of its own: it links the command files from `src/tom` one by one.
  A new command in `tom` is missing from `tom.exe` until it is linked in `tom.exe.csproj` and registered in `src/tom.exe/Program.cs`.
  `tom.exe` leaves out `wss` and does not reference `ws`.

## Docs

- `docs/chart-system-stats.md`: scheduling `--collect` with cron or Task Scheduler, and which Linux mounts count as disks.

## Releases

Every commit to `main` builds and tests, but the NuGet push, the version-file update and the tag only happen on the twice-daily scheduled run (`build/ci.yml`) or a manual run.
So a `util` change that number-sequence needs is not on NuGet until the next scheduled run, unless a run is queued by hand.

## Constraints

- **Changing the target frameworks also means changing `build/ci.yml`.**
  CI installs the SDK from `global.json` plus a separate runtime for the older framework, which the tests also run on.
- **SkiaSharp stays on the major version ScottPlot is built against**; the reason is next to it in `Directory.Packages.props`.
