using System;
using System.Text.Json.Serialization;

namespace Cinema.Common;

/// <summary>
/// Базовий (абстрактний) клас фільму.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(ActionMovie), typeDiscriminator: "action")]
[JsonDerivedType(typeof(DramaMovie), typeDiscriminator: "drama")]
public abstract class Movie : IEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Title { get; set; }

    /// <summary>Тривалість у хвилинах.</summary>
    public int Duration { get; set; }

    protected Movie(string title, int duration)
    {
        // Конструктор використовується для ініціалізації базових властивостей.
        Title = title;
        Duration = duration;
    }
}
