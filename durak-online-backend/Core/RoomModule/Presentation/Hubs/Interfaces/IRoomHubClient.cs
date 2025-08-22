using GameCard.Core.Game.Domain.DTO;
using GameCard.Core.Game.Domain.Entities;
using GameCard.Core.RoomModule.Domain.Entities;
using GameCard.Core.RoomModule.Presentation.Hubs.DTO;

namespace GameCard.Core.RoomModule.Presentation.Hubs.Interfaces
{
    public interface IRoomHubClient
    {
        Task PlayerJoined(PlayerJoinedDto data);
        Task PlayerLeft(PlayerLeftDto data);
        Task RoomCreated(RoomCreatedDto data);
        Task GameStarted(GameStartedDto data);

        Task ReceiveGameState(GameSessionState state);
        Task ReceiveError(string message);
    }
}
