using IGames;
using Teams;

namespace BigRaces
{
    public class BigRace
    {
        private List<Team> teams;
        private List<IGame> games;
        public BigRace()
        {
            teams = new List<Team>();
            games = new List<IGame>();
        }
        public void AddTeam(Team team)
        {
            teams.Add(team);
        }
        public void AddGame(IGame game)
        {
            games.Add(game);
        }
        public void StartChampionship()
        {
            Console.WriteLine("=== БОЛЬШИЕ ГОНКИ ===");
            Console.WriteLine("Начинаем чемпионат!\n");
            foreach (var game in games)
            {
                Console.WriteLine($"Игра: {game.GetName()}");
                game.Play(teams);
                Console.WriteLine("---");
            }
            ShowResults();
        }
        private void ShowResults()
        {
            Console.WriteLine("\n=== ФИНАЛЬНЫЕ РЕЗУЛЬТАТЫ ===");
            for (int i = 0; i < teams.Count - 1; i++)
            {
                for (int j = i + 1; j < teams.Count; j++)
                {
                    if (teams[i].Score < teams[j].Score)
                    {
                        Team temp = teams[i];
                        teams[i] = teams[j];
                        teams[j] = temp;
                    }
                }
            }
            foreach (var team in teams)
            {
                Console.WriteLine($"{team.Country}: {team.Score} очков");
            }
            Console.WriteLine($"\nПОБЕДИТЕЛЬ: {teams[0].Country}!");
        }
    }
}
       