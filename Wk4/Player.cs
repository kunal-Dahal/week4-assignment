namespace Wk4.Wk4
{
    public class Player
    {
        public string? playerName;

        public int level;

        public int health;

        public Player()
        {
            Console.WriteLine("Default constructor has called");
        }

        public Player(string playerName, int level, int health)
        {
            this.playerName = playerName;
            this.level = level;
            this.health = health;
        }
    }
}
