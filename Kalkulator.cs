using System;

namespace MojPierwszyProjekt
{
    class Kalkulator
    {
        public static int Dodaj(int a, int b)
        {
            return a + b;
        }

        public static int Odejmij(int a, int b)
        {
            return a - b;
        }
        public static int Pomnoz(int a, int b)
        {
            return a * b;
        }

        public static double Podziel(int a, int b)
        {
            if (b == 0)
                throw new DivideByZeroException("Nie można dzielić przez zero!");
            return (double)a / b;
        }

        public static double Potega(int podstawa, int wykladnik)
        {
            return Math.Pow(podstawa, wykladnik);
        }

        public static double Modulo(int a, int b)
        {
            return a % b 
        }
        public static double BezwzglednaWartosc(int a, int b)
        {
            if (a >= 0) {return a} else return (a * (-1))
            if (b >= 0) { return b} else return (b * (-1))
        }
    }
}