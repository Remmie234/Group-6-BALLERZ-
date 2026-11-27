using SportsTournamentSystem.DataAccess;
using SportsTournamentSystem.Services;
using SportsTournamentSystem.UI;

namespace SportsTournamentSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Initialize Data Access, Business Logic, and Presentation layers
            FileRepository repository = new FileRepository("teams.json", "matches.json");
            TournamentService tournamentService = new TournamentService(repository);
            ConsoleMenu menu = new ConsoleMenu(tournamentService);

            menu.Run();
        }
    }
}