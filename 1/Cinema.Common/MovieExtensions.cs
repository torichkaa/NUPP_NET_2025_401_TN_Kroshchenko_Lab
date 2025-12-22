namespace Cinema.Common
{
    public static class MovieExtensions
    {
        // метод розширення
        public static bool IsLong(this Movie movie)
        {
            return movie.Duration > 120;
        }
    }
}
