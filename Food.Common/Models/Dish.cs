using System.Globalization;
using System.Text.Json.Serialization;
using Food.Common.Interfaces;

namespace Food.Common.Models;

// Ознака виду страви потрібна для відновлення похідних класів із JSON.
[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(Ramen), "ramen")]
[JsonDerivedType(typeof(Onigiri), "onigiri")]
[JsonDerivedType(typeof(Dessert), "dessert")]
public abstract class Dish : IEntity
{
    public Guid Id { get; }
    public string Name { get; }
    public decimal Price { get; }
    public int WeightGrams { get; }

    // Статичне поле спільне для всіх страв.
    private static readonly CultureInfo PriceCulture;

    // Статичний конструктор виконується один раз для типу Dish.
    static Dish()
    {
        PriceCulture = CultureInfo.GetCultureInfo("uk-UA");
    }

    // Конструктор базового класу перевіряє спільні властивості.
    protected Dish(Guid id, string name, decimal price, int weightGrams)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Потрібен ідентифікатор страви.", nameof(id));
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfNegative(price);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(weightGrams);

        Id = id;
        Name = name;
        Price = price;
        WeightGrams = weightGrams;
    }

    // Метод екземпляра обчислює вартість замовлених порцій.
    public decimal CostFor(int portions)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(portions);
        return Price * portions;
    }

    // Статичний метод можна викликати без створення об’єкта.
    public static string FormatPrice(decimal amount)
    {
        return amount.ToString("F2", PriceCulture) + " грн";
    }

    // Абстрактний метод реалізує кожен похідний клас.
    public abstract string Describe();
}
