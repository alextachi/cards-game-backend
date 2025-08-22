using GameCard.Core.Game.Domain.Enums;

namespace GameCard.Core.Game.Domain.Entities
{
    public class Deck
    {
        private readonly List<Card> _cards;
        private readonly Random _random;
        public int Count => _cards.Count;

        public Deck()
        {
            _cards = new List<Card>();
            _random = new Random();
            CreateStandardDeck();
        }

        private void CreateStandardDeck()
        {
            _cards.Clear();

            foreach (Suit suit in Enum.GetValues(typeof(Suit)))
            {
                foreach (Rank rank in Enum.GetValues(typeof(Rank)).Cast<Rank>().Skip(6))
                {
                    var id = $"{suit}_{rank}";
                    _cards.Add(new Card(id, suit, rank));
                }
            }
        }

        public void Shuffle()
        {
            int n = _cards.Count;
            while (n > 1)
            {
                n--;
                int k = _random.Next(n + 1);
                Card value = _cards[k];
                _cards[k] = _cards[n];
                _cards[n] = value;
            }
        }

        public Card Draw()
        {
            if (_cards.Count == 0)
            {
                throw new InvalidOperationException("The deck is empty.");
            }

            var card = _cards[0];
            _cards.RemoveAt(0);
            return card;
        }

        public List<Card> Draw(int count)
        {
            if (count > _cards.Count)
            {
                throw new InvalidOperationException("Not enough cards in the deck.");
            }

            var drawnCards = _cards.Take(count).ToList();
            _cards.RemoveRange(0, count);
            return drawnCards;
        }
    }
}
