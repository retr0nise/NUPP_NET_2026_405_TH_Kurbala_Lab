namespace Food.Common.Models;

// Наслідування від Dish.
public sealed class Ramen : Dish
{
    public string Broth { get; }
    public string Noodles { get; }
    public int SpiceLevel { get; }

    // Конструктор похідного класу викликає конструктор Dish.
    public Ramen(Guid id, string name, decimal price, int weightGrams,
        string broth, string noodles, int spiceLevel)
        : base(id, name, price, weightGrams)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(broth);
        ArgumentException.ThrowIfNullOrWhiteSpace(noodles);
        if (spiceLevel is < 0 or > 5)
            throw new ArgumentOutOfRangeException(nameof(spiceLevel), "Вкажіть гостроту від 0 до 5.");

        Broth = broth;
        Noodles = noodles;
        SpiceLevel = spiceLevel;
    }

    // Метод створює оновлену страву з тим самим ключем для Update.
    public Ramen WithPrice(decimal newPrice)
    {
        return new Ramen(Id, Name, newPrice, WeightGrams, Broth, Noodles, SpiceLevel);
    }

    // Перевизначення абстрактного методу.
    public override string Describe()
    {
        return $"{Broth} бульйон, {Noodles} локшина, гострота {SpiceLevel}/5";
    }
}
