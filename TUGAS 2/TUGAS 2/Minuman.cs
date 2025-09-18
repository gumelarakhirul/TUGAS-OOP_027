using System;

namespace TUGAS_2
{
    public class Minuman : Makanan
    {
        public Minuman() : base() { }

        public Minuman(string nama, string deskripsi, int harga)
            : base(nama, deskripsi, harga)
        {
        }

        public override void Info(bool tampilkanHarga = false)
        {
            Console.WriteLine($"- {Nama} (Minuman)");
            Console.WriteLine($"  Deskripsi: {Deskripsi}");
            if (tampilkanHarga)
            {
                Console.WriteLine($"  Harga    : Rp {Harga:N0}");
            }
            Console.WriteLine();
        }
    }
}