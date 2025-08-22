using GameCard.Core.Game.Domain.DTO;
using GameCard.Core.Game.Domain.Enums;
using GameCard.Core.Game.Domain.Interfaces;
using GameCard.Core.PlayerModule.Domain.Entities;
using GameCard.Core.RoomModule.Domain.Entities;

namespace GameCard.Core.RoomModule.Application.Interfaces
{
    public interface IRoomManager
    {
        Room CreateRoom(string name, GameType type, Player owner, int maxPlayers = 4, bool isPrivate = false);
        Room GetRoom(Guid roomId);
        Room GetRoomByCode(string code);
        bool JoinRoom(string code, Player player);
        bool LeaveRoom(Guid roomId, Guid playerId);
        void StartGame(Guid roomId);
        IEnumerable<Room> GetAllRooms();
        void CleanupOldRooms();
        void HandlePlayerAction(Guid roomId, PlayerAction action);
        IGameSession GetGameSession(Guid roomId);
    }
}
