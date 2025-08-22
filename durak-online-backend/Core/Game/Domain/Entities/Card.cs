using GameCard.Core.Game.Domain.Enums;

namespace GameCard.Core.Game.Domain.Entities
{
    public class Card
    {
        public string Id { get; private set; }
        public Suit Suit { get; private set; }
        public Rank Rank { get; private set; }

        public Card(string id, Suit suite, Rank rank)
        {
            Id = id;
            Suit = suite;
            Rank = rank;
        }

        public Card(Card other)
        {
            Id = other.Id;
            Suit = other.Suit;
            Rank = other.Rank;
        }
    }
}
