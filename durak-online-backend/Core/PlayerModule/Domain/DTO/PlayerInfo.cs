namespace GameCard.Core.PlayerModule.Domain.DTO
{
    public class PlayerInfo
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int CardCount { get; set; }
        public int Order { get; set; }

    }
}
