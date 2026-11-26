
namespace BigRacesApp
{
    public interface IGame
    {
        string Name { get; }
        int Play(Team team);
    }
}
