using GameCard.Core.Game.Domain.DTO;
using GameCard.Core.Game.Domain.Entities;
using GameCard.Core.Game.Domain.Entities.Games.Durak;
using GameCard.Core.Game.Domain.Enums;
using GameCard.Core.PlayerModule.Domain.DTO;
using GameCard.Core.PlayerModule.Domain.Entities;

namespace GameCard.Core.Game.Domain.Interfaces
{
    public interface IGameSession
    {
        Guid Id { get; }
        Guid RoomId { get; }
        GameState Status { get; }

        void StartGame();
        void HandlePlayerAction(PlayerAction action);
        void EndGame();

        GameSessionState GetStateForPlayer(Guid playerId);

        List<PlayerInfo> GetAllPlayersInfo();
        List<CardPair> GetCardsOnTable();
        Card GetTrumpCard();
        int GetCardsInDeckCount();
        Guid GetCurrentTurnPlayerId();
        List<Card> GetPlayerHand(Guid playerId);
        Card? GetPlayerCard(Guid playerId, string cardId);
        Card? RemovePlayerCard(Guid playerId, string cardId);
        Guid GetCurrentAttackerId();
        Guid GetCurrentDefenderId();
        string GetPlayerName(Guid playerId);
        Player GetPlayer(Guid playerId);

        bool IsValidMove(Player player, Card card, ActionType actionType, string? targetCardId = null);
        void PlaceCardOnTable(Card card);
        void NextTurn();

        void TakeAllCardsFromTable(Player player);
        void DrawCardsToPlayers();
        void TransferAttack(Card card);
        bool IsValidTransfer(Player player, Card card);

        MoveStatus GetCurrentMoveStatus();
        bool AreAllAttackersPassed();
        bool AreAllCardsBeaten();
        //bool IsValidPass(Player player);
        void PlayerPassesTurn(Guid playerId);
        void CheckAndEndTurn();
    }
}
