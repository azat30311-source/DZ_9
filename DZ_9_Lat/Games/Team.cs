
namespace BigRacesApp
{
    public class Team
    {
        public string Country { get; private set; }
        public int MembersCount { get; private set; }
        public int Score { get; private set; }

        public Team(string country, int membersCount = 15)
        {
            if (string.IsNullOrWhiteSpace(country))
                throw new ArgumentException("Название страны не может быть пустым.");
            if (membersCount <= 0)
                throw new ArgumentException("Количество участников должно быть больше 0.");

            Country = country;
            MembersCount = membersCount;
            Score = 0;
        }

        public void AddScore(int points)
        {
            if (points > 0)
                Score += points;
        }
    }
}
