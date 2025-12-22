using System;

namespace Cinema.Common
{
    // клас-нащадок (наслідування)
    public class ActionMovie : Movie
    {
        // додаткова властивість
        public int StuntCount { get; set; }

        // конструктор
        public ActionMovie(string title, int duration, int stuntCount)
            : base(title, duration)
        {
            StuntCount = stuntCount;
        }

        // перевизначений метод
        public override string GetGenre()
        {
            return "Action";
        }
    }
}

