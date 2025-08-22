using GameCard.Core.RoomModule.Domain.Entities;

namespace GameCard.Core.RoomModule.Presentation.Hubs.DTO
{
    public class RoomValidationResult
    {
        public bool Success { get; set; }
        public string Error { get; set; }
        public Room Room { get; set; }
        public bool IsAlreadyInRoom { get; set; }
    }
}
