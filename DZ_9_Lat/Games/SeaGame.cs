
namespace BigRacesApp
{
    public class SeaGame : IGame
    {
        public string Name => "Море";

        public int Play(Team team)
        {
            int points = Random.Shared.Next(1, 11);
            Console.WriteLine($"Команда {team.Country} удерживается на водной платформе и получает {points} очк.");
            return points;
        }
    }
}
