namespace GameCard.Core.RoomModule.Presentation.Hubs.DTO
{
    public record PlayerLeftDto(Guid PlayerId, string PlayerName, int RemainingPlayers);
}
