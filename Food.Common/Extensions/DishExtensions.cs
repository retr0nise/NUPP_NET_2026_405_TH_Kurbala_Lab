using Food.Common.Models;

namespace Food.Common.Extensions;

public static class DishExtensions
{
    // Метод розширення. Параметр this дає змогу писати dish.ToMenuLine().
    public static string ToMenuLine(this Dish dish)
    {
        return $"{dish.Name} ({dish.WeightGrams} г) — {Dish.FormatPrice(dish.Price)}";
    }
}
