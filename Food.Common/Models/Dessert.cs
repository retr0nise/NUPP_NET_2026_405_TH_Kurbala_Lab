namespace Food.Common.Models;

// Наслідування від Dish.
public sealed class Dessert : Dish
{
    public string Flavor { get; }
    public int Pieces { get; }
    public bool ContainsMilk { get; }

    // Конструктор похідного класу.
    public Dessert(Guid id, string name, decimal price, int weightGrams,
        string flavor, int pieces, bool containsMilk)
        : base(id, name, price, weightGrams)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(flavor);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pieces);
        Flavor = flavor;
        Pieces = pieces;
        ContainsMilk = containsMilk;
    }

    // Перевизначення методу опису.
    public override string Describe()
    {
        string milk = ContainsMilk ? "з молоком" : "без молока";
        return $"{Flavor}, {Pieces} шт., {milk}";
    }
}
