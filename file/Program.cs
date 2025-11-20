using BeachGames;
using BigRaces;
using file.ALLCLASSES;
using FishingGames;
using MousetrapGames;
using PostmenGames;
using SeaGames;
using Teams;
using HillGames;
class Program
{
    static void Main()
    {
        BigRace bigRace = new BigRace();
        bigRace.AddTeam(new Team("Россия"));
        bigRace.AddTeam(new Team("Франция"));
        bigRace.AddTeam(new Team("Китай"));
        bigRace.AddTeam(new Team("Казахстан"));
        bigRace.AddGame(new BeachGame());
        bigRace.AddGame(new MousetrapGame());
        bigRace.AddGame(new SeaGame());
        bigRace.AddGame(new FishingGame());
        bigRace.AddGame(new PostmenGame());
        bigRace.AddGame(new HillGame());
        bigRace.AddGame(new MyCustomGame());
        bigRace.StartChampionship();
    }
}