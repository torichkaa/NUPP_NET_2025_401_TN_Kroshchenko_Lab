namespace Cinema.Common
{
    public static class CinemaStatistics
    {
        // статичне поле (загальна кількість проданих квитків)
        public static int TotalTicketsSold;

        // статичний конструктор
        static CinemaStatistics()
        {
            TotalTicketsSold = 0;
        }

        // статичний метод
        public static void RegisterSale()
        {
            TotalTicketsSold++;
        }
    }
}
