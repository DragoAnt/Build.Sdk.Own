# DragoAnt.Build.Sdk.Own

The MSBuild SDK that the DragoAnt repositories build with. It is also the working example of a company's own SDK on top of [DragoAnt.Build.Sdk](https://github.com/DragoAnt/MSBuildKit): about a hundred lines that set a name, a license, an icon and a few rules, and then import the public one.

**It is not for your repositories.** It puts DragoAnt's name on what it builds. Take [DragoAnt.Build.Sdk](https://www.nuget.org/packages/DragoAnt.Build.Sdk), or [make one like this](https://github.com/DragoAnt/MSBuildKit/blob/main/docs/how-tos/company-sdk.md).

## What to copy from it

| File | What it shows |
| --- | --- |
| `Sdk/Sdk.props` | defaults with a condition, then the import of the public SDK at one exact version |
| `Sdk/Sdk.targets` | lines that need the project, after the import, and a check with a message that says the fix |
| `Sdk/teams/` | one file for each group of repositories that share something |
| `Directory.Build.props` | the SDK builds itself with the files beside it |
| `skills/` | an agent skill for what is different from the public SDK |
| `tests/` | small repositories that build with these files: a value, a team, a rule that must stop the build |

## Questions and criticism

Something is unclear, or you would do it another way? [Open an issue](https://github.com/DragoAnt/Build.Sdk.Own/issues). Honest criticism is welcome.

## License

MIT
