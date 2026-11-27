using System;

namespace SportsTournamentSystem.Models
{
    public class Match
    {
        public int MatchId { get; set; }
        public int HomeTeamId { get; set; }
        public int AwayTeamId { get; set; }
        public string HomeTeamName { get; set; }
        public string AwayTeamName { get; set; }
        public int HomeScore { get; set; }
        public int AwayScore { get; set; }
        public bool IsCompleted { get; set; }

        // Parameterless constructor required for JSON serialization
        public Match() { }

        public Match(int matchId, Team homeTeam, Team awayTeam)
        {
            MatchId = matchId;
            HomeTeamId = homeTeam.TeamId;
            AwayTeamId = awayTeam.TeamId;
            HomeTeamName = homeTeam.Name;
            AwayTeamName = awayTeam.Name;
            HomeScore = 0;
            AwayScore = 0;
            IsCompleted = false;
        }

        public void RecordResult(int homeScore, int awayScore)
        {
            if (homeScore < 0 || awayScore < 0)
            {
                throw new ArgumentException("Scores cannot be negative.");
            }

            HomeScore = homeScore;
            AwayScore = awayScore;
            IsCompleted = true;
        }

        public string GetSummary()
        {
            string scoreDisplay = IsCompleted ? $"{HomeScore} - {AwayScore}" : "vs";
            string status = IsCompleted ? "Completed" : "Scheduled";
            return $"[ID: {MatchId,2}] {HomeTeamName,-18} {scoreDisplay,7}   {AwayTeamName,-18} | Status: {status}";
        }
    }
}