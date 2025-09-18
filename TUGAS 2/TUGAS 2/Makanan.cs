using System;

namespace TUGAS_2
{
    public class Makanan
    {
        public string Nama { get; set; }
        public string Deskripsi { get; set; }
        public int Harga { get; set; }

        public Makanan() { }

        public Makanan(string nama, string deskripsi, int harga)
        {
            Nama = nama;
            Deskripsi = deskripsi;
            Harga = harga;
        }

        public virtual void Info(bool tampilkanHarga = false)
        {
            Console.WriteLine($"- {Nama}");
            Console.WriteLine($"  Deskripsi: {Deskripsi}");
            if (tampilkanHarga)
            {
                Console.WriteLine($"  Harga    : Rp {Harga:N0}");
            }
            Console.WriteLine();
        }
    }
}