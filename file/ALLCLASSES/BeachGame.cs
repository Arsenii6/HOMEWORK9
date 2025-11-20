using IGames;
using Teams;

namespace BeachGames
{
    public class BeachGame : IGame
    {
        public string GetName() => "Пляж";
        public void Play(List<Team> teams)
        {
            Random random = new Random();
            foreach (var team in teams)
            {
                int points = random.Next(1, 6);
                team.Score += points;
                Console.WriteLine($"{team.Country} получает {points} очков на пляже");
            }
        }
    }
}