using IGames;
using Teams;
namespace SeaGames
{
    public class SeaGame : IGame
    {
        public string GetName() => "Море";

        public void Play(List<Team> teams)
        {
            Random random = new Random();
            foreach (var team in teams)
            {
                int points = random.Next(3, 10);
                team.Score += points;
                Console.WriteLine($"{team.Country} покоряет море и получает {points} очков");
            }
        }
    }
}
