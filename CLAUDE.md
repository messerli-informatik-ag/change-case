# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

`Messerli.ChangeCase` is a small NuGet library of `string` extension methods (`ToPascalCase`, `ToCamelCase`, `ToSnakeCase`, `ToUpperSnakeCase`, `ToKebabCase`, `FirstCharacterToUpperCase`, `FirstCharacterToLowerCase`) that converts identifiers between casing styles. It handles abbreviations (`HTTPConnection` → `HttpConnection`) and numbers (`end_2_end` → `End2End`). The README documents expected behavior for each method, including using the methods as method groups (`Select(StringCaseExtensions.ToPascalCase)`), so keep the public signatures stable.

## Commands

```sh
dotnet restore
dotnet build --configuration Release --no-restore /p:TreatWarningsAsErrors=true   # what CI runs
dotnet test --configuration Release
dotnet test --filter-class "Messerli.ChangeCase.Test.ToPascalCaseTest"            # one test class
dotnet test --filter-method "*NamesAnyCasingConvertCorrectlyToPascalCase"          # one test method
dotnet pack --configuration Release --output nupkg
```

- The SDK is pinned in `global.json` (.NET 11 SDK, `rollForward: latestFeature`). The library targets `netstandard2.0;net10.0;net11.0`, and the tests run on `net10.0` and `net11.0`.
- Tests use xUnit v3 on the Microsoft Testing Platform (`"test": {"runner": "Microsoft.Testing.Platform"}` in `global.json`). VSTest-style `--filter` expressions and `coverlet.collector` don't apply. The test project is an `Exe`.
- `TreatWarningsAsErrors` is on for all projects. `Messerli.CodeStyle`, Funcky's built-in analyzers and `Funcky.Analyzers` (library only) run on every build, so analyzer warnings such as IDE0161 (file-scoped namespaces) fail the build.

## Build setup

- Package versions are managed centrally through the `Microsoft.Build.CentralPackageVersions` MSBuild SDK (declared in `global.json`). Projects use `<PackageReference Include="X" />` with **no version**, and the versions live in `Packages.props`. Add new dependencies there.
- `Directory.Build.props` holds the shared settings (`LangVersion latest`, nullable, implicit usings, `IsPackable=false` by default), NuGet metadata and deterministic-build settings. SourceLink comes from the SDK. Only `Messerli.ChangeCase.csproj` sets `IsPackable=true`.
- Code must compile for `netstandard2.0`. Language features that need runtime types (`init`, `required`, records with `init` properties) need polyfills there.
- The package version is set in `Messerli.ChangeCase.csproj` (`<Version>`). Record user-visible changes in `ChangeLog.md`.
- Releasing: publishing a GitHub Release runs `.github/workflows/publish.yml`. It fails unless the release tag (`v2.0.0` or `2.0.0`) matches `<Version>`. It then builds, tests, packs and pushes to nuget.org using Trusted Publishing (OIDC, `NuGet/login`), with the nuget.org profile name in the `NUGET_USER` repository variable. No API key is stored.

## Architecture

All code lives in one `public static partial class StringCaseExtensions`, split across three files:

- `StringCaseExtensions.cs` contains the public API. Each casing method is `FormatIdentifier(partFormatter, separator)`: split the identifier into lowercase words, format each word, then join them.
- `StringCaseExtensions.Private.cs` contains the splitting logic. `SelectSplitStrategy` picks one of two strategies for the whole string:
  - If the string contains any separator in `NameSeparators` (`-`, `_`, `.`), `SplitOnSeparators` splits on those separators only.
  - Otherwise `SplitOnCasing` splits on case transitions. A run of 2+ uppercase letters is an abbreviation and extends until the next lowercase character (so the last uppercase letter goes to the next word). A run of 2+ digits is grouped as one word. Otherwise a word ends at the next uppercase letter or digit.
  - Splitting is driven by Funcky's `Enumerable.Successors` over `ExtractElement` delegates that return `Option<SplitResult>`. The sequence ends when a delegate returns `None`.
- `StringCaseExtensions.SplitResult.cs` contains `SplitResult`, a private struct holding the word and the next start index. **It lowercases the word**, so every formatter receives lowercase input.

The code is written in a functional style using Funcky 4 (`Option`, `Match`, `FirstOrNone`, `WithIndex`, `bool.Then`, `JoinToString`, `Enumerable.Successors`). Follow this style rather than adding imperative loops. Funcky 4 removed the static `Sequence` class; its members are now static extension members on `Enumerable`.

## Tests

There is one test class per public method (`To<Case>Test.cs`). Each is an xUnit `[Theory]` with `[InlineData(input, expected)]` rows. To cover a new behavior, add rows to the relevant theories. A splitting change usually affects all casing methods, so update every test class.
