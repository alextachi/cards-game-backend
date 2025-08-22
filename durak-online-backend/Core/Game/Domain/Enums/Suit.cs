using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System.Runtime.Serialization;

namespace GameCard.Core.Game.Domain.Enums
{
    [JsonConverter(typeof(StringEnumConverter))]
    public enum Suit
    {
        [EnumMember(Value = "hearts")]
        Hearts = 0,     // Червы

        [EnumMember(Value = "diamonds")]
        Diamonds = 1,   // Бубны

        [EnumMember(Value = "clubs")]
        Clubs = 2,      // Трефы

        [EnumMember(Value = "spades")]
        Spades = 3      // Пики
    }
}
