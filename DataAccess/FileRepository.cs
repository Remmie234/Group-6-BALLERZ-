using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using SportsTournamentSystem.Models;

namespace SportsTournamentSystem.DataAccess
{
    public class FileRepository
    {
        private readonly string _teamsFilePath;
        private readonly string _matchesFilePath;
        private readonly JsonSerializerOptions _jsonOptions;

        public FileRepository(string teamsFilePath = "teams.json", string matchesFilePath = "matches.json")
        {
            _teamsFilePath = teamsFilePath;
            _matchesFilePath = matchesFilePath;
            _jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        }

        public void SaveTeams(List<Team> teams)
        {
            try
            {
                string json = JsonSerializer.Serialize(teams, _jsonOptions);
                File.WriteAllText(_teamsFilePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Storage Error] Failed to save teams: {ex.Message}");
            }
        }

        public List<Team> LoadTeams()
        {
            try
            {
                if (!File.Exists(_teamsFilePath))
                {
                    return new List<Team>();
                }

                string json = File.ReadAllText(_teamsFilePath);
                return JsonSerializer.Deserialize<List<Team>>(json) ?? new List<Team>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Storage Error] Failed to load teams: {ex.Message}");
                return new List<Team>();
            }
        }

        public void SaveMatches(List<Match> matches)
        {
            try
            {
                string json = JsonSerializer.Serialize(matches, _jsonOptions);
                File.WriteAllText(_matchesFilePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Storage Error] Failed to save matches: {ex.Message}");
            }
        }

        public List<Match> LoadMatches()
        {
            try
            {
                if (!File.Exists(_matchesFilePath))
                {
                    return new List<Match>();
                }

                string json = File.ReadAllText(_matchesFilePath);
                return JsonSerializer.Deserialize<List<Match>>(json) ?? new List<Match>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Storage Error] Failed to load matches: {ex.Message}");
                return new List<Match>();
            }
        }
    }
}