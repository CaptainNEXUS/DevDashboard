# DevDashboard project rules

This file holds the rules specific to this project. The general rules are the other files in `.claude/rules/`.

## Stack

- Desktop: csharp, nuget, tests with xunit.
- Use only the package manager listed for each part.

## Command output

- Run build, test, format and other verbose commands through `node .claude/tooling/run-quiet.mjs <command>`. It prints one line when the command passes, plus any warnings, and the full output goes to `.claude/logs/`. Read the log only when the summary is not enough. A hook denies `dotnet build`, `test`, `format`, `publish` and `restore` when they run without it.

## Hooks

- This project's own hooks and the context they add live in `.claude/hooks/`, not in `.claude/tooling/`, which belongs to the Project Architect kit. Keep the kit files identical to the kit so updates do not conflict.
