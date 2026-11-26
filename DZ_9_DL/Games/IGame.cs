namespace DZ_9_DL
{
    public interface IGame
    {
        string Name { get; }
        int Play(Team team);
    }
}
