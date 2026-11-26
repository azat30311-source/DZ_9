namespace DZ_9_DL
{
    public class BigRaces
    {
        public static readonly Random Rnd = new Random();

        private readonly List<Team> _teams = new List<Team>();
        private readonly List<IGame> _games = new List<IGame>();

        public void AddTeam(Team team)
        {
            if (team == null)
                throw new ArgumentNullException(nameof(team));

            _teams.Add(team);
        }

        public void AddGame(IGame game)
        {
            if (game == null)
                throw new ArgumentNullException(nameof(game));

            if (_games.Any(g => g.Name == game.Name))
            {
                Console.WriteLine($"Игра «{game.Name}» уже есть в программе шоу.");
                return;
            }

            _games.Add(game);
        }

        public void PlayGame(IGame game)
        {
            Console.WriteLine($"\n--- Испытание: {game.Name} ---");
            foreach (Team team in _teams)
            {
                int points = game.Play(team);
                team.AddScore(points);
            }
        }

        public void StartShow()
        {
            if (_teams.Count == 0 || _games.Count == 0)
            {
                Console.WriteLine("Недостаточно команд или игр для начала шоу.");
                return;
            }

            Console.WriteLine($"=== ШОУ «БОЛЬШИЕ ГОНКИ» НАЧИНАЕТСЯ! Всего игр: {_games.Count} ===");

            var shuffledGames = _games.OrderBy(_ => Rnd.Next()).ToList();

            foreach (IGame game in shuffledGames)
            {
                PlayGame(game);
            }

            PrintResults();
        }

        public void PrintResults()
        {
            Console.WriteLine("\n=== ИТОГОВАЯ ТАБЛИЦА ===");
            foreach (Team team in _teams.OrderByDescending(t => t.Score))
            {
                Console.WriteLine($"{team.Country}: {team.Score} очк.");
            }
        }
    }
}
