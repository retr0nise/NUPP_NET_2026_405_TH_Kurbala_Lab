namespace Food.Common.Interfaces;

// Ключ, за яким сервіс знаходить об’єкти різних класів.
public interface IEntity
{
    Guid Id { get; }
}
