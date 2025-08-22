using GameCard.Core.Game.Domain.Entities;
using GameCard.Core.Game.Domain.Entities.Games.Durak;
using GameCard.Core.Game.Domain.Enums;
using GameCard.Core.Game.Domain.Interfaces;
using GameCard.Core.PlayerModule.Domain.DTO;
using GameCard.Core.PlayerModule.Domain.Entities;

namespace GameCard.Core.Game.Domain.DTO
{
    public class DurakGameSessionState : GameSessionState
    {
        public Guid PlayerId { get;set; }
        public List<PlayerInfo> Players { get; set; }
        public List<CardPair> CardsOnTable { get; set; }
        public Card TrumpCard { get; set; }
        public int CardsInDeckCount { get; set; }
        public string AttackerName { get; set; }
        public Guid AttackerId { get; set; }
        public string DefenderName { get; set; }
        public Guid DefenderId { get; set; }
        public Guid RoomId { get; set; }
        public MoveStatus MoveStatus { get; set; }

        public List<Card> PlayerHand { get; set; }


        public DurakGameSessionState(IGameSession session, Guid playerId)
        {
            PlayerId = playerId;
            SessionId = session.Id;
            Status = session.Status;
            CurrentTurnPlayerId = session.GetCurrentTurnPlayerId();
            RoomId = session.RoomId;

            CardsOnTable = session.GetCardsOnTable().Select(c => c).ToList();
            TrumpCard = new Card(session.GetTrumpCard());
            CardsInDeckCount = session.GetCardsInDeckCount();

            Players = session.GetAllPlayersInfo();
            PlayerHand = session.GetPlayerHand(playerId).Select(c => new Card(c)).ToList();

            var attackerId = session.GetCurrentAttackerId();
            var defentedId = session.GetCurrentDefenderId();

            AttackerName = session.GetPlayerName(attackerId);
            DefenderName = session.GetPlayerName(defentedId);
            DefenderId = defentedId;
            AttackerId = attackerId;

            MoveStatus = session.GetCurrentMoveStatus();
        }

    }
}
