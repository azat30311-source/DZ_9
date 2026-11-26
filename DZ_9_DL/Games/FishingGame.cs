
namespace DZ_9_DL
{
    public class FishingGame : IGame
    {
        public string Name => "Рыбалка";

        public int Play(Team team)
        {
            int points = BigRaces.Rnd.Next(1, 11);
            Console.WriteLine($"Команда {team.Country} вылавливает призы с движущейся дорожки и получает {points} очк.");
            return points;
        }
    }
}