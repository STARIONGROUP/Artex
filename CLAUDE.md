# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Artex is a single lightweight ASP.NET Core service hosting NuGet V3, Maven and kpar repositories

## Build & Test Commands

```bash
# Restore, build, test
dotnet restore Artex.sln
dotnet build Artex.sln
dotnet test Artex.sln --no-restore --no-build --verbosity normal

# Run a single test project
dotnet test Artex.Tests/Artex.Tests.csproj --no-restore --no-build --verbosity normal

# Run a single test by name
dotnet test Artex.sln --no-restore --no-build --filter "FullyQualifiedName~TestClassName.TestMethodName"

# Build with CI flag (used in GitHub Actions)
dotnet build --no-restore /p:ContinuousIntegrationBuild=true

# Test with coverage
dotnet test Artex.sln --no-restore --no-build --verbosity normal /p:CollectCoverage=true /p:CoverletOutput="../CoverageResults/" /p:MergeWith="../CoverageResults/coverage.json" /p:CoverletOutputFormat=\"opencover,json\"
```

**Test framework**: NUnit 4.x. Target: .NET 10.0. Libraries target .NET Standard 10.0.

## Architecture

### Project Structure

| Project | Purpose |
|---------|---------|
| **Artex** | Carter based rest endpoints to provide minimal lightweight nuget, maven and kpar repositories

## Code Style

- 4 spaces indentation, no tabs
- No `_` prefix on member names; use `this.` for instance members
- Use `var` unless the type is ambiguous
- Use C# type aliases (`int`, `string`, not `Int32`, `String`)
- Always wrap blocks in curly braces, even single-line
- `using` statements go inside the namespace
- `System.*` namespaces go first, then other namespaces shall be sorted alphabeticaly
- **No `#region` directives**
- All public members require XML documentation (`///`)

## Code Quality

- We use SonarQube with a quality gate that expects **at least 80% code coverage on new code**.
- When writing new code, always add or update unit tests to meet this coverage threshold.
- Run coverage locally with the `dotnet test` coverage command in Build & Test Commands above.

### File Header

Every `.cs` file must have the Apache 2.0 copyright header:
```csharp
// -------------------------------------------------------------------------------------------------
// <copyright file="FileName.cs" company="Starion Group S.A.">
//
//   Copyright (C) 2026 Starion Group S.A.
//
//   Licensed under the Apache License, Version 2.0 (the "License");
//   ...
// </copyright>
// ------------------------------------------------------------------------------------------------
```

## Git Workflow

- Default branch: `development` (never work directly on main)
- Create feature branches from `development`
- Rebase before submitting PRs

## Local do's and dont's

- This is a C# codebase, refrain from using Python to verify the correctness of the implementation.