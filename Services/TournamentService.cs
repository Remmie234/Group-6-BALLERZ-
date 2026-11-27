using System;
using System.Collections.Generic;
using System.Linq;
using SportsTournamentSystem.DataAccess;
using SportsTournamentSystem.Models;

namespace SportsTournamentSystem.Services
{
    public class TournamentService
    {
        private readonly List<Team> _teams;
        private readonly List<Match> _matches;
        private readonly FileRepository _repository;

        public TournamentService(FileRepository repository)
        {
            _repository = repository;
            _teams = _repository.LoadTeams();
            _matches = _repository.LoadMatches();
        }

        // FR-01 & FR-02: Register a new team with duplicate and blank validation
        public bool RegisterTeam(string name, string coachName, out string message)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                message = "Team name cannot be empty.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(coachName))
            {
                message = "Coach/Manager name cannot be empty.";
                return false;
            }

            string cleanName = name.Trim();
            bool exists = _teams.Any(t => t.Name.Equals(cleanName, StringComparison.OrdinalIgnoreCase));
            if (exists)
            {
                message = $"A team named '{cleanName}' is already registered.";
                return false;
            }

            int nextId = _teams.Count > 0 ? _teams.Max(t => t.TeamId) + 1 : 1;
            Team newTeam = new Team(nextId, cleanName, coachName.Trim());
            _teams.Add(newTeam);
            _repository.SaveTeams(_teams);

            message = $"Team '{cleanName}' registered successfully with Team ID #{nextId}.";
            return true;
        }

        // FR-03: Retrieve all registered teams
        public List<Team> GetAllTeams()
        {
            return new List<Team>(_teams);
        }

        public bool HasExistingFixtures()
        {
            return _matches.Count > 0;
        }

        // FR-04: Generate round-robin fixtures across all registered teams
        public bool GenerateFixtures(out string message)
        {
            if (_teams.Count < 2)
            {
                message = "At least 2 registered teams are required to generate fixtures.";
                return false;
            }

            _matches.Clear();
            foreach (var team in _teams)
            {
                team.ResetStats();
            }

            int matchId = 1;
            for (int i = 0; i < _teams.Count - 1; i++)
            {
                for (int j = i + 1; j < _teams.Count; j++)
                {
                    _matches.Add(new Match(matchId++, _teams[i], _teams[j]));
                }
            }

            _repository.SaveMatches(_matches);
            _repository.SaveTeams(_teams);

            message = $"Successfully generated {_matches.Count} round-robin fixtures for {_teams.Count} teams.";
            return true;
        }

        // FR-05 & FR-10: Retrieve all fixtures or filter by team name
        public List<Match> GetAllFixtures()
        {
            return new List<Match>(_matches);
        }

        public List<Match> SearchFixturesByTeam(string teamQuery)
        {
            if (string.IsNullOrWhiteSpace(teamQuery))
            {
                return new List<Match>();
            }

            string query = teamQuery.Trim();
            return _matches
                .Where(m => m.HomeTeamName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                            m.AwayTeamName.Contains(query, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // FR-06 & FR-07: Record match result and update both teams' statistics
        public bool SubmitResult(int matchId, int homeScore, int awayScore, out string message)
        {
            if (homeScore < 0 || awayScore < 0)
            {
                message = "Scores must be non-negative integers (0 or greater).";
                return false;
            }

            Match match = _matches.FirstOrDefault(m => m.MatchId == matchId);
            if (match == null)
            {
                message = $"Fixture with Match ID #{matchId} was not found.";
                return false;
            }

            if (match.IsCompleted)
            {
                message = $"Match ID #{matchId} ({match.HomeTeamName} vs {match.AwayTeamName}) has already been recorded.";
                return false;
            }

            Team homeTeam = _teams.FirstOrDefault(t => t.TeamId == match.HomeTeamId);
            Team awayTeam = _teams.FirstOrDefault(t => t.TeamId == match.AwayTeamId);

            if (homeTeam == null || awayTeam == null)
            {
                message = "Error locating participating teams in the registry.";
                return false;
            }

            match.RecordResult(homeScore, awayScore);
            homeTeam.UpdateStats(homeScore, awayScore);
            awayTeam.UpdateStats(awayScore, homeScore);

            _repository.SaveMatches(_matches);
            _repository.SaveTeams(_teams);

            message = $"Result recorded: {match.HomeTeamName} {homeScore} - {awayScore} {match.AwayTeamName}. Standings updated.";
            return true;
        }

        // FR-08: Sort teams by Points (desc), Goal Difference (desc), Goals For (desc)
        public List<Team> GetStandings()
        {
            return _teams
                .OrderByDescending(t => t.GetPoints())
                .ThenByDescending(t => t.GetGoalDifference())
                .ThenByDescending(t => t.GoalsFor)
                .ThenBy(t => t.Name)
                .ToList();
        }
    }
}