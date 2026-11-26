
namespace BigRacesApp
{
    public class PostmenGame : IGame
    {
        public string Name => "Почтальоны";

        public int Play(Team team)
        {
            int points = Random.Shared.Next(1, 11);
            Console.WriteLine($"Команда {team.Country} доставляет посылки через препятствия и получает {points} очк.");
            return points;
        }
    }
}
