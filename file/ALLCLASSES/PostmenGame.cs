using IGames;
using Teams;
namespace PostmenGames
{
    public class PostmenGame : IGame
    {
        public string GetName() => "Почтальоны";
        public void Play(List<Team> teams)
        {
            Random random = new Random();
            foreach (var team in teams)
            {
                int points = random.Next(2, 9);
                team.Score += points;
                Console.WriteLine($"{team.Country} доставляет почту и получает {points} очков");
            }
        }
    }
}
