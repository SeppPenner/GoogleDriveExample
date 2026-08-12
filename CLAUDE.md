# Project rules for Claude

## What this is

GoogleDriveExample is a small example library around the NuGet package
[Google.Apis.Drive.v3](https://www.nuget.org/packages/Google.Apis.Drive.v3/). It authenticates a
user against Google Drive, reads the storage quota of the account, uploads a file and gives
everybody who has the link read access to it. None of the Drive protocol is implemented here, the
project is a thin wrapper with events for the upload progress. The repository is a code example, it
is **not** published as a NuGet package: no `GeneratePackageOnBuild`, no push script, no installer.
Consumers copy the classes or reference the project.

One solution `src/GoogleDriveExample.sln` with exactly two projects:

- `src/GoogleDriveExample/GoogleDriveExample.csproj`, `OutputType` `Library`, the actual code.
- `src/GoogleDriveExample.Tests/GoogleDriveExample.Tests.csproj`, MSTest, added in version 1.0.8.0.

Layout inside `src/GoogleDriveExample`:

- `Implementation/CustomGDriveService.cs` plus `Interfaces/ICustomGDriveService.cs`: the public
  entry point. `GetDriveService` authenticates and hands out the `DriveService` that every other
  method needs, `GetQuotaUsed` and `GetQuotaTotal` read the storage quota, `UploadToGDrive` uploads
  a file and returns its share link, `GetRootFolderId` names the parent folder for that upload. The
  private helpers `CreatePermissionForFile`, `GetService`, `GetClientSecrets`, `GetBody`,
  `GetMimeType` and the four event raising methods do one thing each, keep new logic in that shape.
- `Events/UploadFinishedEventArgs.cs` and `Events/UploadProgressChangedEventArgs.cs`: the payload of
  the two events of the service.
- `GlobalUsings.cs`: all usings of the project, including the aliases `GoogleFile` and `IOFile`.

Layout inside `src/GoogleDriveExample.Tests`:

- `MimeTypeTests.cs`: the default for a file without extension, for an empty file name and for an unknown
  extension, plus the two spellings of an extension and the Turkish culture.
- `UploadFinishedEventArgsTests.cs` and `UploadProgressChangedEventArgsTests.cs`: what the constructors
  store, the empty file name of a fresh `UploadProgressChangedEventArgs` and that both types are
  `EventArgs`.
- `GlobalUsings.cs`: all usings of the test project.

Repository root: `README.md` (the only user documentation, with the usage sample and a copy of the
interface), `Changelog.md`, `License.txt` (MIT), `.gitattributes` and `.gitignore`. The
`.editorconfig` sits in `src`, not in the root. There is no `Updating.md`, no `HowToUse.md`, no
screenshots and no `.github` folder.

## Build

```powershell
dotnet build src/GoogleDriveExample.sln
```

```powershell
dotnet test src/GoogleDriveExample.sln
```

- Single target framework `net10.0-windows` in both projects, no multi-targeting.
  `RuntimeIdentifiers` is `win-x64` in the library.
- All build properties live directly in the two `.csproj` files and are duplicated there. There is
  **no** `Directory.Build.props` in this repository.
- `TreatWarningsAsErrors` is enabled in both projects, so every warning breaks the build, NuGet
  warnings (`NU****`) from restore included. A clean build reports zero warnings, keep it that way.
- `NU1803` (HTTP source usage during restore) is the one warning suppressed via `NoWarn`. Fix
  warnings instead of extending that list. `NuGetAudit` and `NuGetAuditMode=all` are on, so a
  vulnerable transitive package fails the build too.
- Versions come from GitVersion.MsBuild out of the git tags, for example `1.0.8-1` for the first
  commit after tag `1.0.7`. Never edit a version property or an assembly version by hand.
- Restore needs nuget.org. Several private feeds are configured globally on this machine. If one of
  them answers 404 for public packages, restore fails with `NU1301`. Then build with an explicit
  source:
  `dotnet build src/GoogleDriveExample.sln --source https://api.nuget.org/v3/index.json`.
- Tests are MSTest, in the single test project `src/GoogleDriveExample.Tests`, which follows the same
  package set as the sibling repositories: `Microsoft.NET.Test.Sdk`, `MSTest.TestAdapter`,
  `MSTest.TestFramework`, `coverlet.collector` and `GitVersion.MsBuild`. `dotnet test` runs 11 tests,
  they need no network, no Google account and no fixture outside the repository. Never claim a test
  run happened without running it.
- The tests cover what works without Google, which is the two event argument classes and the MIME
  type lookup. `GetMimeType` is `internal` for exactly that reason and the library grants access with
  an `InternalsVisibleTo` item. Everything else needs an authenticated `DriveService`, which means a
  Google account, a client id, a client secret and a consent in the browser. A behaviour change that
  touches the Drive calls can therefore not be verified from here, say so instead of claiming a
  successful run.

## Code conventions

Follow the surrounding code, it is consistent throughout every file:

- File header comment block with `<copyright file="..." company="Hämmer Electronics">` and a
  `<summary>`, then the file-scoped namespace.
- XML doc comments on every type and every member, private members included, no exceptions.
  Implementations of an interface member additionally carry `<inheritdoc cref="..."/>` and
  `<seealso cref="..."/>` pointing at that interface.
- `Nullable`, `ImplicitUsings` and `LangVersion latest` are enabled.
- New `using` directives go into `GlobalUsings.cs`, inside the existing `#pragma warning disable
  IDE0065` block, never at the top of a file. The editorconfig requires usings inside the namespace
  (`csharp_using_directive_placement=inside_namespace:warning`), which global usings cannot satisfy,
  that is what the pragma is for. Do not add other pragmas. The comment text in that block is German
  because Visual Studio generated it, leave it alone.
- Fields, properties, methods and events are always accessed with `this.` qualification
  (`dotnet_style_qualification_for_*` at severity `warning`).
- `src/.editorconfig` also enforces braces everywhere, no multiple blank lines, four spaces, CRLF,
  UTF-8, file scoped namespaces, `System` usings sorted first and `IDE0005` as warning. Analyzer
  warnings are fixed, not silenced.

## Known quirks

Do not silently "clean up" these, they are existing behaviour:

- **Two `File` types, two aliases.** `GlobalUsings.cs` aliases
  `GoogleFile = Google.Apis.Drive.v3.Data.File` and `IOFile = System.IO.File`. Both types are called
  `File`, so an unqualified `File` in this project is ambiguous. Use the aliases, do not qualify by
  hand.
- **Every uploaded file becomes public.** `UploadToGDrive` always calls `CreatePermissionForFile`
  with type `anyone` and role `reader`, so everyone who has the returned link can read the file.
  That is the documented purpose of this example, not an oversight.
- **The scope list asks for everything.** `GetDriveService` requests all eight `DriveService.Scope`
  values, although `Scope.Drive` alone already covers the read only ones. Changing the list changes
  the consent screen and invalidates tokens that users already granted.
- **The token store folder carries the assembly version.** `FileDataStore` and `ApplicationName` are
  both fed with `Assembly.GetExecutingAssembly().FullName`, so the OAuth token lands in
  `%APPDATA%\GoogleDriveExample, Version=1.0.7.0, Culture=neutral, PublicKeyToken=null`. Because
  GitVersion writes a new assembly version for every release, a new version starts with an empty
  token store and the user consents again. Fixing that would silently orphan the tokens of the
  installed versions.
- **The event arguments hide their data behind methods.** Both `UploadFinishedEventArgs` and
  `UploadProgressChangedEventArgs` keep their values in private properties and expose them through
  `GetStatus` and `GetSentBytes`, and `UploadFinishedEventArgs.GetStatus` returns the file name, not
  a status. The events are plain `EventHandler`, not `EventHandler<T>`, so subscribers cast the
  arguments themselves. All of that is public API of an example that people copy, it stays.
- **`RuntimeIdentifiers win-x64` in a library.** Nothing here is architecture specific, the property
  only limits what a `dotnet publish -r` of a consumer could pick. It is harmless, leave it.
- **No `Microsoft.Win32.Registry` package.** `GetMimeType` reads the MIME type of a file extension
  from `HKEY_CLASSES_ROOT`, but the package that used to provide that API was dropped in version
  1.0.8.0. `Microsoft.Win32.Registry.dll` is part of the `Microsoft.NETCore.App` shared framework,
  the `-windows` target framework is what makes it visible. Do not add the package back.
- **AppVeyor badge without CI in the repository.** `README.md` links an AppVeyor build that is
  configured outside of this repository. There is no `.github` folder and no pipeline file here.
- **`src/GoogleDriveExample.sln.DotSettings`** is tracked and holds nothing but a ReSharper user
  dictionary with the single entry `H_00E4mmer`. Leave it alone.
- **`.gitattributes` sets `* text=auto`** and every other rule of the Visual Studio template below it
  is commented out. There is no binary file in this repository that would need its own rule.

## Releasing

1. Make the change.
2. Add an entry at the top of `Changelog.md` in the existing format:
   `* **Version 1.0.8.0 (2026-08-12)** : Short description.`
3. Commit that.
4. Tag the commit with the plain version number, no `v` prefix (`1.0.7`, `1.0.6`, ...). The existing
   tags are lightweight tags, create new ones the same way.
5. Push the commits and the tag.

The version in the `Changelog.md` has four parts (`1.0.8.0`), the tag has three (`1.0.8`).
GitVersion turns the tag into the assembly version, so an untagged commit produces something like
`1.0.8-1+Branch.master.Sha...`. There is no installer to build and no package to push, so the
release ends with the push.

## Git

- **Never amend a commit.** No `git commit --amend`, not for a typo in the message, not to add a
  forgotten file, not even when the commit is still local. Write a follow-up commit instead. The
  release versions come from tags on exact commits, an amended commit leaves its tag pointing at a
  commit that no longer exists in the branch.

## Writing style

- Commit messages are written **in English only**: short, precise subject line, explanatory body
  when needed.
- Code comments and comments in project files such as `.csproj` are **always English**, regardless
  of the language used in the conversation.
- **No em dashes or en dashes** (`—`, `–`), neither in prose, commit messages, code comments nor
  documentation. Use a regular hyphen, comma, colon, parentheses or a separate sentence.
- German texts (documentation, chat replies) always use real umlauts and ß, never ASCII
  transliterations such as `ae`, `oe`, `ue` or `ss`. Identifiers, file names and configuration keys
  stay unchanged where umlauts are technically undesirable.
