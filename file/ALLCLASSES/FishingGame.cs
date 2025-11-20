using IGames;
using Teams;

namespace FishingGames
{
    public class FishingGame : IGame
    {
        public string GetName() => "Рыбалка";
        public void Play(List<Team> teams)
        {
            Random random = new Random();
            foreach (var team in teams)
            {
                int points = random.Next(1, 7);
                team.Score += points;
                Console.WriteLine($"{team.Country} рыбачит и получает {points} очков");
            }
        }
    }
}
