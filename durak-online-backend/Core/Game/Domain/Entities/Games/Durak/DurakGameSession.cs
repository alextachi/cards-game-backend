using GameCard.Core.Game.Domain.DTO;
using GameCard.Core.Game.Domain.Enums;
using GameCard.Core.Game.Domain.Extensions;
using GameCard.Core.Game.Domain.Interfaces;
using GameCard.Core.PlayerModule.Domain.DTO;
using GameCard.Core.PlayerModule.Domain.Entities;

namespace GameCard.Core.Game.Domain.Entities.Games.Durak
{
    public class CardPair
    {
        public Card AttackingCard { get; set; }
        public Card? DefendingCard { get; set; }
    }

    public class DurakGameSession : IGameSession
    {
        public Guid Id { get; }
        public Guid RoomId { get; }
        public GameState Status { get; private set; }

        private readonly List<Player> _players;
        private Dictionary<Guid, List<Card>> _playerHands;
        private List<CardPair> _cardsOnTable;
        private Card _trumpCard;
        private Guid _currentAttackerId;
        private Guid _currentDefenderId;
        private Deck _deck;
        private GameType _gameType { get; }

        private readonly IActionStrategyFactory _strategyFactory;
        private readonly Random _random;

        private MoveStatus _currentMoveStatus;
        private readonly HashSet<Guid> _playersWhoPassed;
        private readonly List<Guid> _attackers;

        public DurakGameSession(Guid roomId, IEnumerable<Player> players, IActionStrategyFactory strategyFactory, GameType gameType)
        {
            Id = Guid.NewGuid();
            RoomId = roomId;
            _players = players.ToList();
            _playerHands = _players.ToDictionary(p => p.Id, p => new List<Card>());
            _strategyFactory = strategyFactory;
            _gameType = gameType;

            _cardsOnTable = new List<CardPair>();
            _deck = new Deck();
            _random = new Random();
            Status = GameState.WaitingToStart;
            _currentMoveStatus = MoveStatus.Attack;
            _playersWhoPassed = new HashSet<Guid>();
            _attackers = new List<Guid>();
        }

        public void StartGame()
        {
            _deck.Shuffle();
            foreach (var player in _players)
            {
                _playerHands[player.Id].AddRange(_deck.Draw(6));
            }
            //DrawCardsToPlayers();

            _trumpCard = _deck.Draw();
            _currentAttackerId = DetermineFirstAttacker();
            _currentDefenderId = DetermineDefender();

            Status = GameState.InProgress;
            _currentMoveStatus = MoveStatus.Attack;
            _attackers.Add(_currentAttackerId);

            Console.WriteLine($"[Durak]: GameStarted");
            Console.WriteLine($"[Durak]: Trum card = {_trumpCard.Rank} | {_trumpCard.Suit}");
        }

        private Guid DetermineFirstAttacker()
        {
            // TODO: Реализовать первого игрока по младшему козырю
            return _players.First().Id;
        }

        private Guid DetermineDefender()
        {
            var attackerIndex = _players.FindIndex(p => p.Id == _currentAttackerId);
            return _players[(attackerIndex + 1) % _players.Count].Id;
        }

        public void HandlePlayerAction(PlayerAction action)
        {
            Console.WriteLine($"[DurakGameSession]: Action -> Player:{action.PlayerId} | Type:{action.Type}");
            var strategy = _strategyFactory.GetStrategy(action.Type);
            Console.WriteLine($"[DurakGameSession]: found strategy {strategy?.ActionType}");
            strategy.Execute(this, action);
        }

        public void PlayerPassesTurn(Guid playerId)
        {
            _playersWhoPassed.Add(playerId);
        }

        /// <summary>
        /// Проверяет условия для завершения хода после успешного отбоя.
        /// Завершает ход, если все карты отбиты и все атакующие спасовали.
        /// </summary>
        public void CheckAndEndTurn()
        {
            // Ход заканчивается только если все карты отбиты И все атакующие/подкидывающие спасовали.
            if (AreAllCardsBeaten() && AreAllAttackersPassed())
            {
                Console.WriteLine("[DurakGameSession]: Все карты отбиты и атакующие спасовали. Ход завершен.");
                //NextTurn();
                NextTurnOnSuccessfulDefense();
            }
        }

        /// <summary>
        /// Проверяет, спасовали ли все игроки, которые могли подкинуть карты.
        /// </summary>
        public bool AreAllAttackersPassed()
        {
            // Получаем список игроков, которые могут подкинуть карты (все, кроме защитника).
            var playersWhoCanThrowIn = _players.Where(p => p.Id != _currentDefenderId).ToList();

            if (_cardsOnTable.Count > 0)
            {
                // Если на столе уже есть карты, то проверяем, спасовали ли все, кто мог подкинуть.
                return playersWhoCanThrowIn.All(p => _playersWhoPassed.Contains(p.Id));
            }

            // Если на столе нет карт, то пас может сделать только первый атакующий.
            // Проверяем, спасовал ли он.
            return _playersWhoPassed.Contains(_currentAttackerId);
        }

        public bool AreAllCardsBeaten()
        {
            return _cardsOnTable.Count > 0 && _cardsOnTable.All(pair => pair.DefendingCard != null);
        }

        public void EndGame()
        {
            Status = GameState.Finished;
        }

        public GameSessionState GetStateForPlayer(Guid playerId)
        {
            return new DurakGameSessionState(this, playerId);
        }

        public List<PlayerInfo> GetAllPlayersInfo()
        {
            return _players.Select((p, i) => new PlayerInfo
            {
                Id = p.Id,
                Name = p.Name,
                CardCount = _playerHands.GetValueOrDefault(p.Id)?.Count ?? 0,
                Order = i,
            }).ToList();
        }

        public List<CardPair> GetCardsOnTable() => _cardsOnTable;

        public Card GetTrumpCard() => _trumpCard;

        public int GetCardsInDeckCount() => _deck.Count;

        public Guid GetCurrentTurnPlayerId()
        {
            if (_currentMoveStatus == MoveStatus.Defense)
            {
                return _currentDefenderId;
            }
            return _currentAttackerId;
        }

        public List<Card> GetPlayerHand(Guid playerId) => _playerHands.GetValueOrDefault(playerId) ?? new List<Card>();

        public Card? GetPlayerCard(Guid playerId, string cardId)
        {
            return _playerHands.GetValueOrDefault(playerId)?.FirstOrDefault(c => c.Id == cardId);
        }

        public Card? RemovePlayerCard(Guid playerId, string cardId)
        {
            var hand = _playerHands.GetValueOrDefault(playerId);
            var cardToRemove = hand?.FirstOrDefault(c => c.Id == cardId);
            if (hand != null && cardToRemove != null)
            {
                hand.Remove(cardToRemove);
                return cardToRemove;
            }
            return null;
        }

        public Guid GetCurrentAttackerId() => _currentAttackerId;

        public Guid GetCurrentDefenderId() => _currentDefenderId;

        public string GetPlayerName(Guid playerId) => _players.FirstOrDefault(p => p.Id == playerId)?.Name ?? "Unknown Player";

        public Player GetPlayer(Guid playerId)
        {
            return _players.FirstOrDefault(p => p.Id == playerId);
        }

        public bool IsValidMove(Player player, Card? card, ActionType actionType, string? targetCardId = null)
        {
            if (Status != GameState.InProgress) return false;
            if (card != null && GetPlayerCard(player.Id, card.Id) == null)
            {
                Console.WriteLine($"[DurakGameSession]: Игрок {player.Id} пытается использовать карту, которой нет в его руке.");
                return false;
            }

            if (_playersWhoPassed.Contains(player.Id) && actionType != ActionType.TakeCards)
            {
                Console.WriteLine($"[DurakGameSession]: Игрок {player.Name} уже спасовал на этом ходу.");
                return false;
            }

            switch (actionType)
            {
                case ActionType.PlaceCard:
                    if (player.Id != _currentAttackerId && _cardsOnTable.Count == 0) return false;
                    return IsValidPlaceCard(player, card);
                case ActionType.AttackCard:
                    if (_currentMoveStatus != MoveStatus.Defense) return false;
                    return IsValidAttackCard(player, card, targetCardId);
                case ActionType.TakeCards:
                    return IsValidTakeCards(player);
                case ActionType.TransferAttack:
                    if (_currentMoveStatus != MoveStatus.Defense) return false;
                    return IsValidTransfer(player, card);
                case ActionType.ThrowIn:
                    if (_currentMoveStatus != MoveStatus.Defense) return false;
                    return CanThrowInCard(player, card);
                case ActionType.Pass:
                    return player.Id != _currentDefenderId;
                default:
                    return false;
            }
        }

        private bool IsValidPlaceCard(Player player, Card? card)
        {
            if (card == null) return false;

            if (player.Id != _currentAttackerId && !IsThrowInPlayer(player))
            {
                return false;
            }

            if (_cardsOnTable.Count == 0)
            {
                return true;
            }
            
            return _cardsOnTable.Any(c => c.AttackingCard.Rank == card.Rank || c.DefendingCard?.Rank == card.Rank);
        }

        private bool IsThrowInPlayer(Player player)
        {
            return player.Id != _currentDefenderId && _cardsOnTable.Count > 0;
        }

        private bool IsValidAttackCard(Player player, Card? card, string? targetCardId)
        {
            if (player.Id != _currentDefenderId)
            {
                Console.WriteLine("Ошибка: Игрок не является защитником.");
                return false;
            }
            if (string.IsNullOrEmpty(targetCardId))
            {
                Console.WriteLine("Ошибка: Не указана карта для отбоя.");
                return false;
            }

            var cardPair = _cardsOnTable.FirstOrDefault(pair => pair.AttackingCard.Id == targetCardId);

            if (cardPair == null)
            {
                Console.WriteLine("Ошибка: Атакующая карта не найдена на столе.");
                return false;
            }

            if (cardPair.DefendingCard != null)
            {
                Console.WriteLine("Ошибка: Эта карта уже отбита.");
                return false;
            }

            var attackingCard = cardPair.AttackingCard;
            var defendingCard = card;
            if (defendingCard == null) return false;

            var defendingCardValue = defendingCard.Rank.GetValue();
            var attackingCardValue = attackingCard.Rank.GetValue();

            // Если атакующая карта — козырь, а защищающая — нет.
            if (attackingCard.Suit == _trumpCard.Suit && defendingCard.Suit != _trumpCard.Suit)
            {
                return false;
            }

            // Отбой козырем
            if (defendingCard.Suit == _trumpCard.Suit)
            {
                // Отбой козырем не-козырной карты
                if (attackingCard.Suit != _trumpCard.Suit)
                {
                    return true;
                }
                // Отбой козырем, который больше атакующего козыря
                if (attackingCard.Suit == _trumpCard.Suit && defendingCardValue > attackingCardValue)
                {
                    return true;
                }
            }

            // Отбой картой той же масти и большего достоинства
            if (defendingCard.Suit == attackingCard.Suit && defendingCardValue > attackingCardValue)
            {
                return true;
            }

            Console.WriteLine($"Ошибка: Неверная карта для отбоя. Защищающая карта ({defendingCard.Rank} {defendingCard.Suit}) не может побить атакующую ({attackingCard.Rank} {attackingCard.Suit}).");
            return false;
        }

        private bool IsValidTakeCards(Player player)
        {
            return player.Id == _currentDefenderId && _cardsOnTable.Count > 0 && !AreAllCardsBeaten();
        }

        public bool IsValidTransfer(Player player, Card? card)
        {
            if (_gameType != GameType.DurakTransfer) return false;
            if (player.Id != _currentDefenderId) return false;
            if (_cardsOnTable.Count != 1) return false;
            var attackingCard = _cardsOnTable.FirstOrDefault()?.AttackingCard;
            return attackingCard != null && attackingCard.Rank == card?.Rank;
        }

        public void PlaceCardOnTable(Card card)
        {
            _cardsOnTable.Add(new CardPair { AttackingCard = card });
            _currentMoveStatus = MoveStatus.Defense;
        }

        public void AttackCardOnTable(string attackingCardId, Card defendingCard)
        {
            var pair = _cardsOnTable.FirstOrDefault(p => p.AttackingCard.Id == attackingCardId);
            if (pair != null)
            {
                pair.DefendingCard = defendingCard;
            }
        }

        public bool CanThrowInCard(Player player, Card? card)
        {
            if (player.Id == _currentDefenderId)
            {
                return false;
            }

            var defenderCardCount = _playerHands.GetValueOrDefault(_currentDefenderId)?.Count ?? 0;
            if (_cardsOnTable.Count >= Math.Min(6, defenderCardCount))
            {
                return false;
            }

            if (card == null)
            {
                return false;
            }

            // Карта должна соответствовать рангу хотя бы одной карты на столе.
            return _cardsOnTable.Any(p => p.AttackingCard.Rank == card.Rank || (p.DefendingCard != null && p.DefendingCard.Rank == card.Rank));
        }

        public void ThrowInCard(Player player, Card card)
        {
            if (CanThrowInCard(player, card))
            {
                _cardsOnTable.Add(new CardPair { AttackingCard = card });
                _playerHands.GetValueOrDefault(player.Id)?.Remove(card);

                // Добавляем подкидывающего игрока в список атакующих
                if (!_attackers.Contains(player.Id))
                {
                    _attackers.Add(player.Id);
                }
            }
            else
            {
                throw new InvalidOperationException("Нельзя подкинуть эту карту.");
            }
        }

        /// <summary>
        /// Передает ход после успешного отбоя.
        /// </summary>
        public void NextTurn()
        {
            var defenderIndex = _players.FindIndex(p => p.Id == _currentDefenderId);
            _currentAttackerId = _players[(defenderIndex + 1) % _players.Count].Id;
            var newAttackerIndex = _players.FindIndex(p => p.Id == _currentAttackerId);
            _currentDefenderId = _players[(newAttackerIndex + 1) % _players.Count].Id;

            // Очищаем стол и сбрасываем состояние
            _cardsOnTable.Clear();
            _playersWhoPassed.Clear();
            _currentMoveStatus = MoveStatus.Attack;
            // TODO: Раздать карты игрокам
        }

        public void NextTurnOnSuccessfulDefense()
        {

            _currentAttackerId = _currentDefenderId;
            var attackerIndex = _players.FindIndex(p => p.Id == _currentAttackerId);
            _currentDefenderId = _players[(attackerIndex + 1) % _players.Count].Id;

            _cardsOnTable.Clear();

            DrawCardsToPlayers();

            _playersWhoPassed.Clear();
            _currentMoveStatus = MoveStatus.Attack;

            _attackers.Clear();
            _attackers.Add(_currentAttackerId);
        }

        public void TakeAllCardsFromTable(Player player)
        {
            if (player.Id != _currentDefenderId)
            {
                throw new InvalidOperationException("Только защитник может взять карты со стола.");
            }

            var cardsToTake = _cardsOnTable.SelectMany(pair => new[] { pair.AttackingCard, pair.DefendingCard }).Where(c => c != null).ToList();
            _playerHands[player.Id].AddRange(cardsToTake!);
            _cardsOnTable.Clear();

            var currentDefenderIndex = _players.FindIndex(p => p.Id == _currentDefenderId);

            _currentAttackerId = _players[(currentDefenderIndex + 1) % _players.Count].Id;

            var newAttackerIndex = _players.FindIndex(p => p.Id == _currentAttackerId);
            _currentDefenderId = _players[(newAttackerIndex + 1) % _players.Count].Id;

            DrawCardsToPlayers();

            // Сбрасываем состояние
            _playersWhoPassed.Clear();
            _currentMoveStatus = MoveStatus.Attack;

            _attackers.Clear();
            _attackers.Add(_currentAttackerId);
        }

        public void DrawCardsToPlayers()
        {
            Console.WriteLine("--- Начинается раздача карт ---");

            var startPlayerIndex = _players.FindIndex(p => p.Id == _currentAttackerId);
            if (startPlayerIndex == -1) startPlayerIndex = 0;

            var playersInOrder = new List<Player>();
            for (int i = 0; i < _players.Count; i++)
            {
                playersInOrder.Add(_players[(startPlayerIndex + i) % _players.Count]);
            }

            foreach (var player in playersInOrder)
            {
                var hand = _playerHands.GetValueOrDefault(player.Id);

                if (hand != null && hand.Count < 6)
                {
                    var cardsToDraw = 6 - hand.Count;
                    Console.WriteLine($"[Раздача]: Игрок {player.Name} (ID: {player.Id}) имеет {hand.Count} карт. Нужно добрать {cardsToDraw} карт.");

                    if (_deck.Count > 0)
                    {
                        var drawnCards = _deck.Draw(cardsToDraw);

                        if (drawnCards != null)
                        {
                            hand.AddRange(drawnCards);
                            Console.WriteLine($"[Раздача]: Игрок {player.Name} получил {drawnCards.Count} карт из колоды. Теперь у него {hand.Count} карт.");
                        }
                        else
                        {
                            Console.WriteLine("[Раздача]: Колода пуста. Карты не были получены.");
                            break;
                        }
                    }
                    else
                    {
                        Console.WriteLine("[Раздача]: Колода пуста, карты не могут быть розданы.");
                        break;
                    }
                }
                else
                {
                    Console.WriteLine($"[Раздача]: Игрок {player.Name} (ID: {player.Id}) имеет достаточно карт ({hand?.Count ?? 0}). Пропуск раздачи.");
                }
            }
            Console.WriteLine("--- Раздача карт завершена ---");
        }

        public void TransferAttack(Card card)
        {
            _cardsOnTable.Add(new CardPair { AttackingCard = card });
            _currentAttackerId = _currentDefenderId;
            var nextDefenderIndex = (_players.IndexOf(_players.FirstOrDefault(p => p.Id == _currentAttackerId)) + 1) % _players.Count;
            _currentDefenderId = _players[nextDefenderIndex].Id;
            _currentMoveStatus = MoveStatus.Attack;
        }

        public MoveStatus GetCurrentMoveStatus()
        {
            return _currentMoveStatus;
        }
    }
}
