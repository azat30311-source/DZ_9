namespace DZ_9_DL
{
    public class PostmenGame : IGame
    {
        public string Name => "Почтальоны";

        public int Play(Team team)
        {
            int points = BigRaces.Rnd.Next(1, 11);
            Console.WriteLine($"Команда {team.Country} доставляет посылки через препятствия и получает {points} очк.");
            return points;
        }
    }
}