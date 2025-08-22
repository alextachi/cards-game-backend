using GameCard.Core.RoomModule.Domain.Entities;

namespace GameCard.Core.RoomModule.Domain.DTO
{
    public class RoomCreationResult
    {
        public bool Success { get; set; }
        public string Error { get; set; }
        public Room Room { get; set; }
        public string RoomCode { get; set; }
    }
}
