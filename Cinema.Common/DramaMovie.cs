using System;

namespace Cinema.Common
{
    // клас-нащадок (друге наслідування)
    public class DramaMovie : Movie
    {
        // додаткова властивість
        public bool HasSadEnding { get; set; }

        // конструктор
        public DramaMovie(string title, int duration, bool hasSadEnding)
            : base(title, duration)
        {
            HasSadEnding = hasSadEnding;
        }

        // перевизначений метод
        public override string GetGenre()
        {
            return "Drama";
        }
    }
}
