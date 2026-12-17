namespace Food.Common.Models;

// Наслідування від Dish.
public sealed class Onigiri : Dish
{
    public string Filling { get; }
    public string RiceType { get; }
    public bool HasNori { get; }

    // Конструктор похідного класу.
    public Onigiri(Guid id, string name, decimal price, int weightGrams,
        string filling, string riceType, bool hasNori)
        : base(id, name, price, weightGrams)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filling);
        ArgumentException.ThrowIfNullOrWhiteSpace(riceType);
        Filling = filling;
        RiceType = riceType;
        HasNori = hasNori;
    }

    // Перевизначення методу опису.
    public override string Describe()
    {
        string wrapping = HasNori ? "з норі" : "без норі";
        return $"{Filling}, {RiceType} рис, {wrapping}";
    }
}
