using GameCard.Core.Game.Domain.DTO;
using GameCard.Core.Game.Domain.Enums;
using GameCard.Core.Game.Domain.Factories;
using GameCard.Core.Game.Domain.Interfaces;
using GameCard.Core.PlayerModule.Domain.Entities;
using GameCard.Core.RoomModule.Application.Interfaces;
using GameCard.Core.RoomModule.Domain.Entities;
using GameCard.Core.RoomModule.Domain.Enums;
using System.Collections.Concurrent;

namespace GameCard.Core.RoomModule.Application.Managers
{
    public class RoomManager : IRoomManager
    {
        private readonly ConcurrentDictionary<Guid, Room> _rooms = new();
        private readonly ConcurrentDictionary<string, Guid> _roomCodes = new();
        private readonly ConcurrentDictionary<Guid, IGameSession> _gameSessions = new();
        private readonly GameSessionFactory _gameSessionFactory;

        public RoomManager(GameSessionFactory gameSessionFactory)
        {
            _gameSessionFactory = gameSessionFactory;
        }

        public Room CreateRoom(string name, GameType type, Player owner, int maxPlayers = 4, bool isPrivate = false)
        {
            var room = new Room(name, type, owner, maxPlayers, isPrivate);

            if (_rooms.TryAdd(room.Id, room))
            {
                _roomCodes.TryAdd(room.Code, room.Id);
                return room;
            }

            throw new InvalidOperationException("Failed to create room");
        }

        public void StartGame(Guid roomId)
        {
            var room = GetRoom(roomId);
            if (room != null && room.Players.Count >= 2 && room.Status == RoomStatus.Waiting)
            {
                var gameType = room.GameType;
                var gameSession = _gameSessionFactory.CreateSession(roomId, gameType, room.Players);
                _gameSessions.TryAdd(roomId, gameSession);

                room.StartGame();
                gameSession.StartGame();
            }
        }

        public IGameSession GetGameSession(Guid roomId)
        {
            _gameSessions.TryGetValue(roomId, out var gameSession);
            return gameSession;
        }

        public void HandlePlayerAction(Guid roomId, PlayerAction action)
        {
            if (_gameSessions.TryGetValue(roomId, out var gameSession))
            {
                gameSession.HandlePlayerAction(action);
            }
        }

        public Room GetRoom(Guid roomId)
        {
            
            _rooms.TryGetValue(roomId, out var room);
            return room;
        }

        public Room GetRoomByCode(string code)
        {
            if (_roomCodes.TryGetValue(code, out var roomId))
            {
                return GetRoom(roomId);
            }
            return null;
        }

        public bool JoinRoom(string code, Player player)
        {
            var room = GetRoomByCode(code);
            if (room != null)
            {
                return room.AddPlayer(player);
            }
            return false;
        }

        public bool LeaveRoom(Guid roomId, Guid playerId)
        {
            var room = GetRoom(roomId);
            if (room != null)
            {
                return room.RemovePlayer(playerId);
            }
            return false;
        }

        public IEnumerable<Room> GetAllRooms()
        {
            return _rooms.Values.Where(r => r.Status == RoomStatus.Waiting);
        }

        public void CleanupOldRooms()
        {
            var oldRooms = _rooms.Values
                .Where(r => r.CreatedAt < DateTime.UtcNow.AddHours(-1) ||
                           r.Status == RoomStatus.Completed)
                .ToList();

            foreach (var room in oldRooms)
            {
                _rooms.TryRemove(room.Id, out _);
                _roomCodes.TryRemove(room.Code, out _);
            }
        }
    }
}
