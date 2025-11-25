namespace ConsoleApp3
{
    internal class Program
    {
        /***********************************************************************
         * nazwa funkcji : NWD
         * argumenty : int a, int b
         * opis : Funkcja przyjmuje dwa argumenty calkowite i oblicza ich największy wspolny dzielnik (NWD).
         ******************************************************************/
        static int NWD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }
        /***********************************************************************
         * nazwa funkcji : getCzas
         * argumenty : brak
         * opis : Funkcja pobiera od uzytkownika czas w sekundach i zwraca go jako wartosc calkowita.
         ******************************************************************/
        static int getCzas()
        {
            var czas = 0;
            while (czas <= 0)
            {
                Console.Write("Czas: "); czas = int.Parse(Console.ReadLine());
                if (czas < 0)
                {
                    Console.WriteLine("Czas nie moze byc ujemny!");
                }
            }
            return czas;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Podaj czas w sekundach!" );
            Console.WriteLine("");
            var czas1 = getCzas();
            var czas2 = getCzas();
            var czas3 = getCzas();
            var czas4 = getCzas();
            var nwd = NWD(NWD(NWD(czas1, czas2), czas3), czas4);
            Console.WriteLine($"Najwiekszy wspolny dzielnik podanych czasow to: {nwd} sekund");

        }
    }
}
