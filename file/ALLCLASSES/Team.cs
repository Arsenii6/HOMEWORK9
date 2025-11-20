namespace Teams
{
    public class Team
    {
        public string Country { get; set; }
        public int Score { get; set; }

        public Team(string country)
        {
            Country = country;
            Score = 0;
        }
    }
}
