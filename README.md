# Sports Tournament Management System

A .NET 8 console application for managing a sports tournament. It lets an organizer register teams, generate round-robin fixtures, record match results, and review standings.

## Features

- Register teams with a team name and coach or manager name.
- View registered teams.
- Generate a fixture for every unique pair of registered teams.
- Record match scores and automatically update team statistics.
- View standings, ordered by points, goal difference, goals scored, then team name.
- Search fixtures by a full or partial team name.
- Save teams and fixtures as JSON files between runs.

## Requirements

- .NET 8 SDK

## Run the application

From the repository directory, run:

```powershell
dotnet run --project .\SportsTournamentSystem.csproj
```

Use the numbered menu to select an action. Enter `0` to exit.

## Data files

The application reads and writes `teams.json` and `matches.json` in its current working directory. The files are created when data is saved; they do not need to be created manually.

## Project layout

- `Program.cs` — application entry point and dependency setup.
- `UI/ConsoleMenu.cs` — interactive console menu and input handling.
- `Services/TournamentService.cs` — tournament operations and standings.
- `DataAccess/FileRepository.cs` — JSON persistence.
- `Models/Team.cs` and `Models/Match.cs` — tournament data models.