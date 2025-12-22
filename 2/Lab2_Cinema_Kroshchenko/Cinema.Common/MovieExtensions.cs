namespace Cinema.Common;

public static class MovieExtensions
{
    public static bool IsLong(this Movie movie) => movie.Duration >= 120;

    public static string GetGenre(this Movie movie) =>
        movie switch
        {
            ActionMovie => "Action",
            DramaMovie => "Drama",
            _ => "Unknown"
        };
}
