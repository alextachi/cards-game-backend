using GameCard.Core.Game.Domain.Enums;
using System.Reflection;
using System.Runtime.Serialization;

namespace GameCard.Core.Common.Helpers
{
    public static class CardValueHelper
    {
        private static readonly Dictionary<Rank, int> _rankValueMap = new()
        {
            [Rank.Two] = 2,
            [Rank.Three] = 3,
            [Rank.Four] = 4,
            [Rank.Five] = 5,
            [Rank.Six] = 6,
            [Rank.Seven] = 7,
            [Rank.Eight] = 8,
            [Rank.Nine] = 9,
            [Rank.Ten] = 10,
            [Rank.Jack] = 11,
            [Rank.Queen] = 12,
            [Rank.King] = 13,
            [Rank.Ace] = 14
        };

        public static int GetRankValue(Rank rank)
        {
            return _rankValueMap.TryGetValue(rank, out var value) ? value : 0;
        }

        public static string GetEnumStringValue(Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            var attribute = field?.GetCustomAttribute<EnumMemberAttribute>();
            return attribute?.Value ?? value.ToString().ToLower();
        }

        public static T GetEnumFromStringValue<T>(string value) where T : Enum
        {
            foreach (var field in typeof(T).GetFields())
            {
                var attribute = field.GetCustomAttribute<EnumMemberAttribute>();
                if (attribute?.Value == value)
                {
                    return (T)field.GetValue(null);
                }
            }

            // Fallback: try to parse as string
            if (Enum.TryParse(typeof(T), value, true, out var result))
            {
                return (T)result;
            }

            throw new ArgumentException($"Invalid value for enum {typeof(T).Name}: {value}");
        }
    }
}
