using System;

namespace TUGAS_2
{
    class Program
    {
        static void Main(string[] args)
        {
            var m1 = new Makanan("Nasi Goreng", "Makanan lezat khas Indonesia", 15000);
            var mn1 = new Minuman("Es Teh", "Minuman segar pelepas dahaga", 5000);

            Console.WriteLine("============================");
            Console.WriteLine("      DAFTAR MENU HARI INI");
            Console.WriteLine("============================\n");

            Console.WriteLine("[Makanan]");
            m1.Info(true);

            Console.WriteLine("[Minuman]");
            mn1.Info(true);

            Console.WriteLine("============================");
            Console.ReadKey();
        }
    }
}