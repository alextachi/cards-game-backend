using GameCard.Core.Common.Helpers;
using GameCard.Core.Game.Domain.Enums;

namespace GameCard.Core.Game.Domain.Extensions
{
    public static class CardExtensions
    {
        public static int GetValue(this Rank rank) => CardValueHelper.GetRankValue(rank);

        public static string GetStringValue(this Enum enumValue) => CardValueHelper.GetEnumStringValue(enumValue);

        public static T ToEnum<T>(this string value) where T : Enum => CardValueHelper.GetEnumFromStringValue<T>(value);

        public static bool IsPictureCard(this Rank rank)
        {
            return rank == Rank.Jack || rank == Rank.Queen || rank == Rank.King;
        }

        public static bool IsAce(this Rank rank) => rank == Rank.Ace;
    }
}
