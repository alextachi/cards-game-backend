using GameCard.Core.Common.Hubs.Presentation;
using GameCard.Core.Game.Domain.DTO;
using GameCard.Core.Game.Domain.Enums;
using GameCard.Core.PlayerModule.Domain.Entities;
using GameCard.Core.RoomModule.Application.Interfaces;
using GameCard.Core.RoomModule.Domain.DTO;
using GameCard.Core.RoomModule.Domain.Enums;
using GameCard.Core.RoomModule.Presentation.Hubs.DTO;
using GameCard.Core.RoomModule.Presentation.Hubs.Interfaces;
using GameCard.Core.SessionModule.Application.Interfaces;

namespace GameCard.Core.RoomModule.Presentation.Hubs
{
    public class RoomHub : BaseHub<IRoomHubClient>
    {
        private readonly IRoomManager _roomManager;

        public RoomHub(IRoomManager roomManager, ISessionManager sessionManager)
            : base(sessionManager)
        {
            Console.WriteLine("[RoomHub]: Created");
            _roomManager = roomManager;
        }

        public async Task<RoomCreationResult> CreateRoom(string roomName, GameType type, int maxPlayers = 4, bool isPrivate = false)
        {
            var session = GetPlayerSession();

            Console.WriteLine($"[RoomHub.CreateRoom]: Session = #{session?.PlayerId} {session?.Name}");

            if (session == null)
                return new RoomCreationResult { Success = false, Error = "Session not found" };

            try
            {
                var player = new Player(session.PlayerId, session.Name);
                var room = _roomManager.CreateRoom(roomName, type, player, maxPlayers, isPrivate);

                await Groups.AddToGroupAsync(Context.ConnectionId, room.Id.ToString());
                await Clients.Caller.RoomCreated(new RoomCreatedDto(room));
                await Clients.Group(room.Id.ToString()).PlayerJoined(new PlayerJoinedDto(
                    session.PlayerId, session.Name, room
                ));

                return new RoomCreationResult { Success = true, Room = room, RoomCode = room.Code };
            }
            catch (Exception ex)
            {
                return new RoomCreationResult { Success = false, Error = ex.Message };
            }
        }

        public async Task<bool> JoinRoom(string roomCode)
        {
            var session = GetPlayerSession();
            if (session == null) return false;

            var room = _roomManager.GetRoomByCode(roomCode);
            if (room == null) return false;

            var player = new Player(session.PlayerId, session.Name);
            if (!room.AddPlayer(player)) return false;

            await Groups.AddToGroupAsync(Context.ConnectionId, room.Id.ToString());
            await Clients.Group(room.Id.ToString()).PlayerJoined(new PlayerJoinedDto(
                session.PlayerId, session.Name, room
            ));

            return true;
        }

        public async Task LeaveRoom(string roomCode)
        {
            var session = GetPlayerSession();
            if (session == null) return;

            var room = _roomManager.GetRoomByCode(roomCode);
            if (room == null) return;

            if (room.RemovePlayer(session.PlayerId))
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, room.Id.ToString());
                await Clients.Group(room.Id.ToString()).PlayerLeft(new PlayerLeftDto(
                    session.PlayerId, session.Name, room.Players.Count
                ));
            }
        }

        public async Task<bool> StartGame(string roomCode)
        {
            Console.WriteLine($"[Room = {roomCode}] Try to start game...");
            var session = GetPlayerSession();
            if (session == null)
            {
                await Clients.Caller.ReceiveError("Session not found. Please log in again.");
                return false;
            }

            var room = _roomManager.GetRoomByCode(roomCode);
            if (room == null)
            {
                await Clients.Caller.ReceiveError("Room not found.");
                return false;
            }

            if (room.Owner.Id != session.PlayerId)
            {
                await Clients.Caller.ReceiveError("Only the room owner can start the game.");
                return false;
            }

            if (room.Players.Count < 2)
            {
                await Clients.Caller.ReceiveError("Minimum of 2 players required to start the game.");
                return false;
            }

            try
            {
                // 1. Запускаем игру в RoomManager, что инициирует раздачу карт
                _roomManager.StartGame(room.Id);

                // 2. Уведомляем всех игроков в группе, что игра началась
                await Clients.Group(room.Id.ToString()).GameStarted(new GameStartedDto(room, DateTime.UtcNow));

                // 3. Отправляем каждому игроку его уникальное состояние, включая карты в руке
                var gameSession = _roomManager.GetGameSession(room.Id);
                if (gameSession != null)
                {
                    // Проходим по всем игрокам в комнате
                    foreach (var player in room.Players)
                    {
                        // Получаем состояние игры, специфичное для текущего игрока
                        var state = gameSession.GetStateForPlayer(player.Id);

                        await Clients.Group(player.Id.ToString()).ReceiveGameState(state);
                    }
                }

                return true;
            }
            catch (InvalidOperationException ex)
            {
                await Clients.Caller.ReceiveError(ex.Message);
                return false;
            }
        }

        public async Task<RoomValidationResult> ValidateRoom(Guid roomId)
        {
            var session = GetPlayerSession();
            if (session == null)
            {
                return new RoomValidationResult { Success = false, Error = "Session not found." };
            }

            var room = _roomManager.GetRoom(roomId);
            if (room == null)
            {
                return new RoomValidationResult { Success = false, Error = "Room not found." };
            }

            // Проверка, является ли игрок уже участником комнаты
            var isPlayerInRoom = room.Players.Any(p => p.Id == session.PlayerId);

            if (isPlayerInRoom && room.Status == RoomStatus.InProgress)
            {
                // Игрок уже в игре и обновил страницу, просто возвращаем ему данные комнаты
                return new RoomValidationResult { Success = true, Room = room, IsAlreadyInRoom = true };
            }

            if (room.Status != RoomStatus.Waiting)
            {
                return new RoomValidationResult { Success = false, Error = "Game has already started or is completed." };
            }

            if (room.Players.Count >= room.MaxPlayers)
            {
                return new RoomValidationResult { Success = false, Error = "Room is full." };
            }


            if (room.IsPrivate)
            {
                return new RoomValidationResult { Success = false, Error = "This is a private room." };
            }

            return new RoomValidationResult { Success = true, Room = room, IsAlreadyInRoom = isPlayerInRoom };
        }

        public async Task HandlePlayerAction(Guid roomId, PlayerAction action)
        {
            Console.WriteLine($"Triggering action");
            var session = GetPlayerSession();
            if (session == null || session.PlayerId != action.PlayerId)
            {
                Console.WriteLine($"[RoomHub.HandlePlayerAction] Player session not found for room #{roomId}. Session player = {session.PlayerId} | Action player = {action.PlayerId}");
                return;
            }

            try
            {
                Console.WriteLine($"Triggering Room manager for HandlePlayerAction");
                _roomManager.HandlePlayerAction(roomId, action);

                var room = _roomManager.GetRoom(roomId);

                Console.WriteLine($"[RoomHub] Searching room with ID[{roomId}] -> {room?.Name}");

                if (room != null && room.Status == RoomStatus.InProgress)
                {
                    Console.WriteLine("[RoomHub]: Dispatching game state for players");
                    foreach (var player in room.Players)
                    {
                        Console.WriteLine($"[RoomHub]: Send state for player #{player.Id} [{player.Name}]");
                        var gameSession = _roomManager.GetGameSession(roomId);
                        var state = gameSession.GetStateForPlayer(player.Id);
                        await Clients.Group(player.Id.ToString()).ReceiveGameState(state);
                    }
                }
            }
            catch (Exception ex)
            {
                await Clients.Caller.ReceiveError($"Invalid move: {ex.Message}");
            }
        }

        public async Task PlaceCard(Guid roomId, PlaceCardData data)
        {
            try
            {
                Console.WriteLine($"[RoomHub]: Room #{roomId} | Place card {data.CardId}");
                var playerId = GetPlayerSession()?.PlayerId ?? Guid.Empty;
                var action = new PlayerAction { PlayerId = playerId, Type = ActionType.PlaceCard, Data = data };
                Console.WriteLine($"[ROomHub]: Try to handle action");
                await HandlePlayerAction(roomId, action);
            }catch(Exception e)
            {
                Console.WriteLine($"[RoomHub]: {e}");
            }
        }

        public async Task AttackCard(Guid roomId, AttackCardData data)
        {
            try
            {
                Console.WriteLine($"[RoomHub]: Room #{roomId} | Attack card {data.DefendingCardId} -> {data.AttackingCardId}");
                var playerId = GetPlayerSession()?.PlayerId ?? Guid.Empty;
                var action = new PlayerAction { PlayerId = playerId, Type = ActionType.AttackCard, Data = data };
                await HandlePlayerAction(roomId, action);
            }catch(Exception e)
            {
                Console.WriteLine($"[RoomHub]: {e}");
            }
        }

        public async Task TakeCards(Guid roomId)
        {
            try
            {
                Console.WriteLine($"[RoomHub]: Room #{roomId} | Take cards");
                var playerId = GetPlayerSession()?.PlayerId ?? Guid.Empty;
                var action = new PlayerAction { PlayerId = playerId, Type = ActionType.TakeCards, Data = null };
                await HandlePlayerAction(roomId, action);
            }catch(Exception e)
            {
                Console.WriteLine($"[RoomHub]: {e}");
            }
        }

        public async Task TransferAttack(Guid roomId, TransferAttackData data)
        {
            try
            {
                Console.WriteLine($"[RoomHub]: Room #{roomId} | TransferAttack card {data.CardId}");
                var playerId = GetPlayerSession()?.PlayerId ?? Guid.Empty;
                var action = new PlayerAction { PlayerId = playerId, Type = ActionType.TransferAttack, Data = data };
                await HandlePlayerAction(roomId, action);
            }catch(Exception e)
            {
                Console.WriteLine($"[RoomHub]: {e}");
            }
        }

        public async Task ThrowIn(Guid roomId, ThrowInCardData data)
        {
            try
            {
                Console.WriteLine($"[RoomHub]: Room #{roomId} | ThrowIn card {data.CardId}");
                var playerId = GetPlayerSession()?.PlayerId ?? Guid.Empty;
                var action = new PlayerAction { PlayerId = playerId, Type = ActionType.ThrowIn, Data = data };
                await HandlePlayerAction(roomId, action);
            }
            catch (Exception e)
            {
                Console.WriteLine($"[RoomHub]: {e}");
            }
        }

        public async Task PassMove(Guid roomId)
        {
            try
            {
                Console.WriteLine($"[RoomHub]: Room #{roomId} | Pass move");
                var playerId = GetPlayerSession()?.PlayerId ?? Guid.Empty;
                var action = new PlayerAction { PlayerId = playerId, Type = ActionType.Pass, Data = null };
                await HandlePlayerAction(roomId, action);
            }
            catch (Exception e)
            {
                Console.WriteLine($"[RoomHub]: {e}");
            }
        }
    }
}
