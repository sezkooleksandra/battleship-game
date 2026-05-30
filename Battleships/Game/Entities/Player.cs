namespace Battleships.Game.Entities
{
    // Учасник матчу з іменем та власним полем.
    public class Player
    {
        public Player(string name, Field field)
        {
            Name = name;
            Field = field;
        }

        public string Name { get; }
        public Field Field { get; }

        public override string ToString() => $"Player {Name}";
    }
}
