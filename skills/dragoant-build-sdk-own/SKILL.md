---
name: dragoant-build-sdk-own
description: Build a DragoAnt repository with DragoAnt.Build.Sdk.Own, the SDK of the DragoAnt repositories on top of DragoAnt.Build.Sdk. Use when global.json names DragoAnt.Build.Sdk.Own, when Directory.Build.props sets DA_Team, when a build reports DAOWN001, when a new DragoAnt package or repository is made, or when a setting is repeated in several DragoAnt repositories. For everything else about the SDK use dragoant-build-sdk, which is in the package DragoAnt.Build.Sdk.
---

# DragoAnt.Build.Sdk.Own

It sets DragoAnt's values and then imports the public `DragoAnt.Build.Sdk`. So every property, code and page of the public SDK holds here: its skill is in `~/.nuget/packages/dragoant.build.sdk/<version>/skills/dragoant-build-sdk/`. This one has only what is different.

## Set up a repository

`global.json` at the root of the git repository names this SDK and not the public one:

```json
{
  "sdk": { "version": "11.0.100", "rollForward": "latestFeature" },
  "msbuild-sdks": { "DragoAnt.Build.Sdk.Own": "1.0.0" },
  "test": { "runner": "Microsoft.Testing.Platform" }
}
```

```xml
<!-- Directory.Build.props -->
<Project>
  <PropertyGroup>
    <DA_Team>generators</DA_Team>
    <TargetFrameworks>net8.0;net10.0</TargetFrameworks>
  </PropertyGroup>
  <Import Project="Sdk.props" Sdk="DragoAnt.Build.Sdk.Own" />
</Project>

<!-- Directory.Build.targets -->
<Project>
  <Import Project="Sdk.targets" Sdk="DragoAnt.Build.Sdk.Own" />
</Project>
```

Do not write the owner, license, icon, copyright, `Nullable`, `ImplicitUsings`, `LangVersion` or `TreatWarningsAsErrors`: they come from here.

## The teams

| `DA_Team` | Repositories | What it adds |
| --- | --- | --- |
| `generators` | Extensions.DependencyInjection, Extensions.T4, Roslyn | the Roslyn module, tag `roslyn`, no CA1062, CA1711, NU5128 |
| `data` | Extensions.EntityFrameworkCore, Shared | no EF1001; `*.SqlServer.Tests` run only with `-p:RunSqlServerTests=true` |
| `observability` | Observer, Extensions.System.Text.Json, SerilogSinksInMemory | tag `observability` |
| `tools` | MonoRepo, the tool in MSBuildKit | `net10.0` that rolls forward, tag `dotnet-tool` |

`DAOWN001`: the name is no team. The message lists them; without the line a repository gets what everyone gets.

## For every repository

`<EnforcePublicApiDocs>true</EnforcePublicApiDocs>` in a library makes a public member without a documentation comment an error.

## Where a setting belongs

| Who needs it | Where |
| --- | --- |
| one repository | its `Directory.Build.props` |
| two or more of one kind | `Sdk/teams/<team>.props`; `<team>.targets` only for a line that needs the csproj |
| every repository | `Sdk/Sdk.props`, `Sdk/Sdk.targets` |
| any company | the public SDK |

A list grows with `$(NoWarn);…` in front. A default has a condition, so a repository can choose otherwise.
