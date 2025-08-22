using GameCard.Core.RoomModule.Application.Interfaces;
using GameCard.Core.SessionModule.Application.Interfaces;
using GameCard.Core.SessionModule.Domain.Entities;
using Microsoft.AspNetCore.SignalR;

namespace GameCard.Core.Game.Presentation.Hubs
{
    public class GameHub : Hub
    {
        private readonly ISessionManager _sessionManager;
        private readonly IRoomManager _roomManager;

        public GameHub(ISessionManager sessionManager, IRoomManager roomManager)
        {
            _sessionManager = sessionManager;
            _roomManager = roomManager;
        }

        public override async Task OnConnectedAsync()
        {
            var httpContext = Context.GetHttpContext();
            var token = httpContext.Request.Query["sessionToken"];

            var session = _sessionManager.GetSession(token);
            if (session != null)
            {
                session.ConnectionId = Context.ConnectionId;

                await Groups.AddToGroupAsync(Context.ConnectionId, session.PlayerId.ToString());

                Console.WriteLine($"Player {session.Name} connected: {Context.ConnectionId}");
            }

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            var httpContext = Context.GetHttpContext();
            var token = httpContext.Request.Query["sessionToken"];

            var session = _sessionManager.GetSession(token);
            if (session != null)
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, session.PlayerId.ToString());
                Console.WriteLine($"Player {session.Name} disconnected");
            }

            await base.OnDisconnectedAsync(exception);
        }

        public async Task JoinRoom(string roomCode)
        {
            var session = GetPlayerSession();
            if (session == null) return;

            var room = _roomManager.GetRoomByCode(roomCode);
            if (room != null)
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, room.Id.ToString());

                // Уведомляем всех в комнате
                await Clients.Group(room.Id.ToString()).SendAsync("PlayerJoined", new
                {
                    PlayerId = session.PlayerId,
                    PlayerName = session.Name,
                    Room = room
                });

                Console.WriteLine($"Player {session.Name} joined room {roomCode}");
            }
        }

        public async Task PlayCard(string roomCode, string cardId, string cardData)
        {
            var session = GetPlayerSession();
            if (session == null) return;

            await Clients.Group(roomCode).SendAsync("CardPlayed", new
            {
                PlayerId = session.PlayerId,
                PlayerName = session.Name,
                CardId = cardId,
                CardData = cardData,
                Timestamp = DateTime.UtcNow
            });

            Console.WriteLine($"Player {session.Name} played card {cardId}");
        }

        // Чат в комнате
        public async Task SendMessage(string roomCode, string message)
        {
            var session = GetPlayerSession();
            if (session == null) return;

            await Clients.Group(roomCode).SendAsync("MessageReceived", new
            {
                PlayerId = session.PlayerId,
                PlayerName = session.Name,
                Message = message,
                Timestamp = DateTime.UtcNow
            });
        }

        // Начать игру
        public async Task StartGame(string roomCode)
        {
            var session = GetPlayerSession();
            if (session == null) return;

            var room = _roomManager.GetRoomByCode(roomCode);
            if (room != null && room.Owner.Id == session.PlayerId)
            {
                _roomManager.StartGame(room.Id);

                await Clients.Group(roomCode).SendAsync("GameStarted", new
                {
                    Room = room,
                    Timestamp = DateTime.UtcNow
                });
            }
        }

        private PlayerSession GetPlayerSession()
        {
            var httpContext = Context.GetHttpContext();
            var token = httpContext.Request.Query["sessionToken"];
            return _sessionManager.GetSession(token);
        }
    }
}
