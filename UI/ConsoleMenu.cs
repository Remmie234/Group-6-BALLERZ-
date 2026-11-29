using System;
using System.Collections.Generic;
using System.Linq;
using SportsTournamentSystem.Models;
using SportsTournamentSystem.Services;

namespace SportsTournamentSystem.UI
{
    public class ConsoleMenu
    {
        private readonly TournamentService _service;

        public ConsoleMenu(TournamentService service)
        {
            _service = service;
        }

        public void Run()
        {
            bool running = true;

            while (running)
            {
                Console.Clear();
                PrintHeader("SPORTS TOURNAMENT MANAGEMENT SYSTEM (GROUP 6)");
                Console.WriteLine("1. Register New Team");
                Console.WriteLine("2. View Registered Teams");
                Console.WriteLine("3. Generate Round-Robin Fixtures");
                Console.WriteLine("4. View All Fixtures");
                Console.WriteLine("5. Record Match Result");
                Console.WriteLine("6. View Tournament Standings");
                Console.WriteLine("7. Search Fixtures by Team");
                Console.WriteLine("0. Exit");
                Console.WriteLine(new string('-', 60));

                int choice = ReadValidatedInt("Select an option (0-7): ", 0, 7);
                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        HandleRegisterTeam();
                        break;
                    case 2:
                        HandleViewTeams();
                        break;
                    case 3:
                        HandleGenerateFixtures();
                        break;
                    case 4:
                        HandleViewFixtures();
                        break;
                    case 5:
                        HandleRecordResult();
                        break;
                    case 6:
                        HandleViewStandings();
                        break;
                    case 7:
                        HandleSearchFixtures();
                        break;
                    case 0:
                        running = false;
                        Console.WriteLine("Exiting Sports Tournament Management System. Goodbye!");
                        break;
                }

                if (running)
                {
                    Console.WriteLine("\nPress any key to return to the main menu...");
                    Console.ReadKey(true);
                }
            }
        }

        private void HandleRegisterTeam()
        {
            PrintHeader("REGISTER NEW TEAM");
            Console.Write("Enter Team Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Coach / Manager Name: ");
            string coach = Console.ReadLine();

            bool success = _service.RegisterTeam(name, coach, out string message);
            Console.WriteLine(success ? $"\n[SUCCESS] {message}" : $"\n[ERROR] {message}");
        }

        private void HandleViewTeams()
        {
            PrintHeader("REGISTERED TEAMS");
            List<Team> teams = _service.GetAllTeams();

            if (teams.Count == 0)
            {
                Console.WriteLine("No teams have been registered yet.");
                return;
            }

            Console.WriteLine($"{"ID",-6} {"Team Name",-25} {"Coach / Manager",-25}");
            Console.WriteLine(new string('-', 60));
            foreach (var team in teams)
            {
                Console.WriteLine($"{team.TeamId,-6} {team.Name,-25} {team.CoachName,-25}");
            }
        }

        private void HandleGenerateFixtures()
        {
            PrintHeader("GENERATE ROUND-ROBIN FIXTURES");

            if (_service.HasExistingFixtures())
            {
                Console.Write("Fixtures already exist. Regenerating will reset all match scores and standings. Continue? (Y/N): ");
                string confirm = Console.ReadLine()?.Trim().ToUpper();
                if (confirm != "Y")
                {
                    Console.WriteLine("\nFixture generation cancelled.");
                    return;
                }
            }

            bool success = _service.GenerateFixtures(out string message);
            Console.WriteLine(success ? $"\n[SUCCESS] {message}" : $"\n[ERROR] {message}");
        }

        private void HandleViewFixtures()
        {
            PrintHeader("TOURNAMENT FIXTURES");
            List<Match> matches = _service.GetAllFixtures();

            if (matches.Count == 0)
            {
                Console.WriteLine("No fixtures generated yet. Please register teams and generate fixtures first.");
                return;
            }

            foreach (var match in matches)
            {
                Console.WriteLine(match.GetSummary());
            }
        }

        private void HandleRecordResult()
        {
            PrintHeader("RECORD MATCH RESULT");
            List<Match> unplayed = _service.GetAllFixtures().Where(m => !m.IsCompleted).ToList();

            if (unplayed.Count == 0)
            {
                Console.WriteLine("There are no unplayed fixtures available.");
                return;
            }

            Console.WriteLine("Scheduled Fixtures:");
            foreach (var match in unplayed)
            {
                Console.WriteLine(match.GetSummary());
            }
            Console.WriteLine(new string('-', 60));

            int matchId = ReadValidatedInt("Enter Match ID to record: ", 1, int.MaxValue);
            Match selectedMatch = unplayed.FirstOrDefault(m => m.MatchId == matchId);

            if (selectedMatch == null)
            {
                Console.WriteLine("\n[ERROR] Invalid Match ID or match has already been completed.");
                return;
            }

            int homeScore = ReadValidatedInt($"Enter goals scored by {selectedMatch.HomeTeamName}: ", 0, 999);
            int awayScore = ReadValidatedInt($"Enter goals scored by {selectedMatch.AwayTeamName}: ", 0, 999);

            bool success = _service.SubmitResult(matchId, homeScore, awayScore, out string message);
            Console.WriteLine(success ? $"\n[SUCCESS] {message}" : $"\n[ERROR] {message}");
        }

        private void HandleViewStandings()
        {
            PrintHeader("TOURNAMENT LEAGUE STANDINGS");
            List<Team> standings = _service.GetStandings();

            if (standings.Count == 0)
            {
                Console.WriteLine("No teams registered yet.");
                return;
            }

            Console.WriteLine($"{"Pos",-4} {"Team",-22} {"MP",-4} {"W",-4} {"D",-4} {"L",-4} {"GF",-4} {"GA",-4} {"GD",-5} {"Pts",-4}");
            Console.WriteLine(new string('-', 68));

            int position = 1;
            foreach (var t in standings)
            {
                string gdFormatted = t.GetGoalDifference() > 0 ? $"+{t.GetGoalDifference()}" : t.GetGoalDifference().ToString();
                Console.WriteLine($"{position,-4} {t.Name,-22} {t.Played,-4} {t.Wins,-4} {t.Draws,-4} {t.Losses,-4} {t.GoalsFor,-4} {t.GoalsAgainst,-4} {gdFormatted,-5} {t.GetPoints(),-4}");
                position++;
            }
        }

        private void HandleSearchFixtures()
        {
            PrintHeader("SEARCH FIXTURES BY TEAM");
            Console.Write("Enter team name (or part of name): ");
            string query = Console.ReadLine();

            List<Match> results = _service.SearchFixturesByTeam(query);
            if (results.Count == 0)
            {
                Console.WriteLine("\nNo fixtures found matching that team name.");
                return;
            }

            Console.WriteLine($"\nFound {results.Count} matching fixture(s):");
            foreach (var match in results)
            {
                Console.WriteLine(match.GetSummary());
            }
        }

        private int ReadValidatedInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (int.TryParse(input, out int value) && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine($"[Invalid Input] Please enter a whole number between {min} and {max}.");
            }
        }

        private void PrintHeader(string title)
        {
            Console.WriteLine(new string('=', 60));
            Console.WriteLine($"  {title}");
            Console.WriteLine(new string('=', 60));
        }
    }
}