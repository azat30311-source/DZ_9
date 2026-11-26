namespace DZ_9_DL
{
    public class BeachGame : IGame
    {
        public string Name => "Пляж";

        public int Play(Team team)
        {
            int points = BigRaces.Rnd.Next(1, 11);
            Console.WriteLine($"Команда {team.Country} ({team.MembersCount} чел.) проходит эстафету на песке и получает {points} очк.");
            return points;
        }
    }
}
