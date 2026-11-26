
namespace BigRacesApp
{
    public class BeachGame : IGame
    {
        public string Name => "Пляж";

        public int Play(Team team)
        {
            int points = Random.Shared.Next(1, 11);
            Console.WriteLine($"Команда {team.Country} ({team.MembersCount} чел.) проходит эстафету на песке и получает {points} очк.");
            return points;
        }
    }
}
