


namespace DZ_9_DL
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BigRaces show = new BigRaces();
            Organizer olivier = new Organizer("Оливье Ганьян");

            show.AddTeam(new Team("Россия", 15));
            show.AddTeam(new Team("Франция", 15));
            show.AddTeam(new Team("Китай", 15));
            show.AddTeam(new Team("Казахстан", 15));

            olivier.AddGameToShow(show, new BeachGame());
            olivier.AddGameToShow(show, new MousetrapGame());
            olivier.AddGameToShow(show, new SeaGame());
            olivier.AddGameToShow(show, new FishingGame());
            olivier.AddGameToShow(show, new PostmenGame());
            olivier.AddGameToShow(show, new SlideGame());
            olivier.AddGameToShow(show, new BullArenaGame());

            show.StartShow();
        }
    }
}