# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

```bash
dotnet run          # build and run
dotnet build        # build only
```

## Purpose

This is a learning project for studying software design patterns through C# implementations. Each pattern gets its own directory (e.g. `Ambassador/`).

## Structure

- `Program.cs` — entry point; calls the `Demo` static method of whichever pattern is being studied
- `<PatternName>/` — one directory per pattern, containing a single self-contained `.cs` file
- Each pattern file defines all its classes and a static `Demo` / `RunAsync` method that exercises the pattern end-to-end

## Conventions

- All classes for a pattern live in one file under `namespace DesignPatterns.<PatternName>`
- `Program.cs` imports that namespace with `using` and calls the demo method directly
- Simulated failures/state use `static` fields on the fake service class to persist across calls within a single run
