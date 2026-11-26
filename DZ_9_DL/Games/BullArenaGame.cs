
namespace DZ_9_DL
{
    public class BullArenaGame : IGame
    {
        public string Name => "Арена с быком";

        public int Play(Team team)
        {
            int points = BigRaces.Rnd.Next(1, 11);
            Console.WriteLine($"Команда {team.Country} уворачивается от быка на арене и получает {points} очк.");
            return points;
        }
    }
}
