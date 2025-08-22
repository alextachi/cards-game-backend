using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System.Runtime.Serialization;

namespace GameCard.Core.Game.Domain.Enums
{
    [JsonConverter(typeof(StringEnumConverter))]
    public enum Rank
    {
        [EnumMember(Value = "A")]
        Ace = 0,

        [EnumMember(Value = "2")]
        Two = 1,

        [EnumMember(Value = "3")]
        Three = 2,

        [EnumMember(Value = "4")]
        Four = 3,

        [EnumMember(Value = "5")]
        Five = 4,

        [EnumMember(Value = "6")]
        Six = 5,

        [EnumMember(Value = "7")]
        Seven = 6,

        [EnumMember(Value = "8")]
        Eight = 7,

        [EnumMember(Value = "9")]
        Nine = 8,

        [EnumMember(Value = "10")]
        Ten = 9,

        [EnumMember(Value = "J")]
        Jack = 10,

        [EnumMember(Value = "Q")]
        Queen = 11,

        [EnumMember(Value = "K")]
        King = 12
    }
}
