using Teams;
namespace IGames
{
    public interface IGame
    {
        void Play(List<Team> teams);
        string GetName();
    }

}
