using IGames;
using Teams;
namespace file.ALLCLASSES
{
    public class MyCustomGame : IGame
    {
        public string GetName() => "My game";
        public void Play(List<Team> teams)
        {
            Random random = new Random();
            foreach (var team in teams)
            {
                int points = random.Next(5, 15);
                team.Score += points;
                Console.WriteLine($"{team.Country} играет в мою игру и получает {points} очков!");
            }
        }
    }
}
