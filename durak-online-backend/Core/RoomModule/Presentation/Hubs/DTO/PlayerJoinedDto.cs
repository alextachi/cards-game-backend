using GameCard.Core.RoomModule.Domain.Entities;

namespace GameCard.Core.RoomModule.Presentation.Hubs.DTO
{
    public record PlayerJoinedDto(Guid PlayerId, string PlayerName, Room Room);
}
