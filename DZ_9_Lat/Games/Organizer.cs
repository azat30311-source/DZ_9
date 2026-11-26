
namespace BigRacesApp
{
    public class Organizer
    {
        public string Name { get; private set; }

        public Organizer(string name)
        {
            Name = name;
        }

        public void AddGameToShow(BigRaces show, IGame game)
        {
            Console.WriteLine($"Организатор {Name} добавляет игру «{game.Name}».");
            show.AddGame(game);
        }
    }
}
