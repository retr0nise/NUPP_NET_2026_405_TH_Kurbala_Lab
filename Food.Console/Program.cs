using System.Text;
using Food.Common.Extensions;
using Food.Common.Interfaces;
using Food.Common.Models;
using Food.Common.Services;
using Console = System.Console;

Console.OutputEncoding = new UTF8Encoding(false);

var service = new CrudService<Dish>();
ICrudService<Dish> menu = service;
string filePath = Path.Combine(AppContext.BaseDirectory, "menu.json");

// Підписка на подію. Кожну зміну виводить окремий обробник.
service.ItemChanged += PrintChange;

var ramen = new Ramen(Guid.NewGuid(), "Місо-рамен", 235m, 510, "курячий", "пшенична", 2);
var onigiri = new Onigiri(Guid.NewGuid(), "Онігірі", 85m, 120, "лосось", "білий", true);
var dessert = new Dessert(Guid.NewGuid(), "Моті", 110m, 90, "манго", 2, false);

Console.WriteLine("1. Create — додаємо страви");
menu.Create(ramen);
menu.Create(onigiri);
menu.Create(dessert);

Console.WriteLine("\n2. ReadAll — початкове меню");
PrintMenu(menu);

Console.WriteLine("\n3. Read — шукаємо страву за Id");
Dish found = menu.Read(onigiri.Id);
Console.WriteLine($"   {found.Id} — {found.Name}");
Console.WriteLine($"   Дві порції коштують {Dish.FormatPrice(found.CostFor(2))}.");

Console.WriteLine("\n4. Update — змінюємо ціну рамену");
menu.Update(ramen.WithPrice(249m));
Console.WriteLine($"   Було {Dish.FormatPrice(ramen.Price)}, тепер {Dish.FormatPrice(menu.Read(ramen.Id).Price)}.");

Console.WriteLine("\n5. Save — зберігаємо меню");
service.Save(filePath);
Console.WriteLine($"   Збережено {menu.ReadAll().Count()} страви у файлі {Path.GetFileName(filePath)}.");

Console.WriteLine("\n6. Remove — прибираємо десерт");
menu.Remove(dessert);
Console.WriteLine($"   У меню залишилися {string.Join(" та ", menu.ReadAll().Select(d => d.Name))}.");

Console.WriteLine("\n7. Load — відновлюємо меню з файлу");
service.Load(filePath);
PrintMenu(menu);

// Перевірка результату за початковими ідентифікаторами.
if (menu.ReadAll().Count() != 3 ||
    menu.Read(ramen.Id) is not Ramen { Price: 249m, SpiceLevel: 2 } ||
    menu.Read(onigiri.Id) is not Onigiri { Filling: "лосось" } ||
    menu.Read(dessert.Id) is not Dessert { Pieces: 2 })
{
    throw new InvalidDataException("Дані після завантаження не збігаються зі збереженими.");
}

Console.WriteLine("\nПеревірку пройдено. Десерт відновлено, нову ціну рамену збережено.");

// Статична локальна функція, яка відповідає сигнатурі делегата.
static void PrintChange(string action, Dish dish)
{
    Console.WriteLine($"   [Подія] {action} — {dish.Name}");
}

// Поліморфізм. Для кожної страви викликається її власний метод Describe().
static void PrintMenu(ICrudService<Dish> menu)
{
    foreach (var dish in menu.ReadAll())
    {
        Console.WriteLine($"   {dish.ToMenuLine()}");
        Console.WriteLine($"     {dish.Describe()}");
    }
}
