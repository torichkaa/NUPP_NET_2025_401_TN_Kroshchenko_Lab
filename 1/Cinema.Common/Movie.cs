using System;

namespace Cinema.Common
{
    // базовий (абстрактний) клас
    public abstract class Movie : IEntity
    {
        // властивість
        public Guid Id { get; set; }

        // властивість
        public string Title { get; set; }

        // властивість
        public int Duration { get; set; }

        // конструктор
        protected Movie(string title, int duration)
        {
            Id = Guid.NewGuid();
            Title = title;
            Duration = duration;
        }

        // метод
        public abstract string GetGenre();
    }
}
