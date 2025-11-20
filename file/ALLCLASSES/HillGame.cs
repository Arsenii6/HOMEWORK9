using IGames;
using Teams;
namespace HillGames
{
    public class HillGame : IGame
    {
        public string GetName() => "Горка";
        public void Play(List<Team> teams)
        {
            Random random = new Random();
            foreach (var team in teams)
            {
                int points = random.Next(4, 12);
                team.Score += points;
                Console.WriteLine($"{team.Country} катается с горки и получает {points} очков");
            }
        }
    }
}
