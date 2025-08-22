using GameCard.Core.Game.Domain.Entities;
using GameCard.Core.RoomModule.Domain.Entities;

namespace GameCard.Core.RoomModule.Presentation.Hubs.DTO
{
    public record GameStartedDto(Room Room, DateTime Timestamp);
}
