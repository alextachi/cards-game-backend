using GameCard.Core.Game.Domain.Entities;

namespace GameCard.Core.PlayerModule.Domain.Entities
{
    public class Player
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public List<Card> Cards { get; set; } = new List<Card>();

        public Player(Guid id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}
