
namespace BigRacesApp
{
    public class MousetrapGame : IGame
    {
        public string Name => "Мышеловка";

        public int Play(Team team)
        {
            int points = Random.Shared.Next(1, 11);
            Console.WriteLine($"Команда {team.Country} выбирается из гигантской мышеловки и получает {points} очк.");
            return points;
        }
    }
}
