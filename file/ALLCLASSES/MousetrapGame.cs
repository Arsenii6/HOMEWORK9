using IGames;
using Teams;

namespace MousetrapGames
{
    public class MousetrapGame : IGame
    {
        public string GetName() => "Мышеловка";
        public void Play(List<Team> teams)
        {
            Random random = new Random();
            foreach (var team in teams)
            {
                int points = random.Next(2, 8);
                team.Score += points;
                Console.WriteLine($"{team.Country} ловит мышей и получает {points} очков");
            }
        }
    }
}
