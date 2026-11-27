using System;

namespace SportsTournamentSystem.Models
{
    public class Team
    {
        // Encapsulated properties matching the UML Class Diagram
        public int TeamId { get; set; }
        public string Name { get; set; }
        public string CoachName { get; set; }
        public int Played { get; set; }
        public int Wins { get; set; }
        public int Draws { get; set; }
        public int Losses { get; set; }
        public int GoalsFor { get; set; }
        public int GoalsAgainst { get; set; }

        // Parameterless constructor required for JSON serialization
        public Team() { }

        public Team(int teamId, string name, string coachName)
        {
            TeamId = teamId;
            Name = name;
            CoachName = coachName;
            ResetStats();
        }

        // Computed properties for Goal Difference and League Points
        public int GetGoalDifference()
        {
            return GoalsFor - GoalsAgainst;
        }

        public int GetPoints()
        {
            // Win = 3 pts, Draw = 1 pt, Loss = 0 pts (FR-07)
            return (Wins * 3) + (Draws * 1);
        }

        public void UpdateStats(int goalsScored, int goalsConceded)
        {
            Played++;
            GoalsFor += goalsScored;
            GoalsAgainst += goalsConceded;

            if (goalsScored > goalsConceded)
            {
                Wins++;
            }
            else if (goalsScored == goalsConceded)
            {
                Draws++;
            }
            else
            {
                Losses++;
            }
        }

        public void ResetStats()
        {
            Played = 0;
            Wins = 0;
            Draws = 0;
            Losses = 0;
            GoalsFor = 0;
            GoalsAgainst = 0;
        }
    }
}