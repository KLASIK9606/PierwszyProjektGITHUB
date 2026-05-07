using System;

namespace MojPierwszyProjekt
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kalkulator");
            Console.WriteLine("2 + 3 = " + Kalkulator.Dodaj(2, 3));
            Console.WriteLine("10 - 4 = " + Kalkulator.Odejmij(10, 4));
            Console.ReadLine();
        }
    }
}