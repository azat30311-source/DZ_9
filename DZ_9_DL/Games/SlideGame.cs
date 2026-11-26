namespace DZ_9_DL
{
    public class SlideGame : IGame
    {
        public string Name => "Горка";

        public int Play(Team team)
        {
            int points = BigRaces.Rnd.Next(1, 11);
            Console.WriteLine($"Команда {team.Country} штурмует скользкую финальную горку и получает {points} очк.");
            return points;
        }
    }
}
