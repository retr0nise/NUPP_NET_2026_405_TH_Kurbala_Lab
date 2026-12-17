using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using Food.Common.Interfaces;

namespace Food.Common.Services;

// Делегат задає параметри методу, який реагує на зміну колекції.
public delegate void ItemChangedHandler<T>(string action, T element);

// Узагальнений сервіс приймає будь-який клас з ідентифікатором.
public class CrudService<T> : ICrudService<T> where T : class, IEntity
{
    private Dictionary<Guid, T> _items = new();

    // Подія сповіщає підписників про успішну зміну окремого запису.
    public event ItemChangedHandler<T>? ItemChanged;

    // Метод додавання. У словнику кожному Id відповідає один об’єкт.
    public void Create(T element)
    {
        ArgumentNullException.ThrowIfNull(element);
        if (element.Id == Guid.Empty)
            throw new ArgumentException("Порожній ідентифікатор.", nameof(element));
        if (!_items.TryAdd(element.Id, element))
            throw new InvalidOperationException("Запис із таким Id вже існує.");

        ItemChanged?.Invoke("Додано", element);
    }

    // Метод пошуку за ідентифікатором.
    public T Read(Guid id)
    {
        if (!_items.TryGetValue(id, out var element))
            throw new KeyNotFoundException($"Запис з Id {id} не знайдено.");

        return element;
    }

    // Метод повертає копію списку елементів на момент виклику.
    public IEnumerable<T> ReadAll()
    {
        return _items.Values.ToArray();
    }

    // Метод оновлення замінює запис лише за наявним ключем.
    public void Update(T element)
    {
        ArgumentNullException.ThrowIfNull(element);
        if (!_items.ContainsKey(element.Id))
            throw new KeyNotFoundException("Немає запису для оновлення.");

        _items[element.Id] = element;
        ItemChanged?.Invoke("Оновлено", element);
    }

    // Метод видалення повідомляє, який саме об’єкт вилучено.
    public void Remove(T element)
    {
        ArgumentNullException.ThrowIfNull(element);
        if (!_items.Remove(element.Id, out var removed))
            throw new KeyNotFoundException("Немає запису для видалення.");

        ItemChanged?.Invoke("Видалено", removed);
    }

    // Додаткове завдання. Серіалізація колекції у файл JSON.
    public void Save(string filePath)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic)
        };
        string json = JsonSerializer.Serialize(ReadAll(), options);
        File.WriteAllText(filePath, json);
    }

    // Додаткове завдання. Завантаження колекції з файлу JSON.
    public void Load(string filePath)
    {
        string json = File.ReadAllText(filePath);
        var elements = JsonSerializer.Deserialize<List<T>>(json)
            ?? throw new InvalidDataException("Файл не містить списку записів.");

        // Якщо файл некоректний, поточна колекція залишиться без змін.
        var loaded = new Dictionary<Guid, T>();
        foreach (var element in elements)
        {
            if (element is null || element.Id == Guid.Empty || !loaded.TryAdd(element.Id, element))
                throw new InvalidDataException("Порожній запис або некоректний чи повторний Id.");
        }

        _items = loaded;
    }
}
