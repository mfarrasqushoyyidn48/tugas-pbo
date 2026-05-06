using System;
using System.Collections.Generic;


namespace TugasPBO
{
    public class Item
    {
        public string Judul { get; set; }
        public int Tahun { get; set; }

        public Item(string judul, int tahun)
        {
            Judul = judul;
            Tahun = tahun;
        }

        public virtual void Deskripsi()
        {
            Console.WriteLine($"Item ini berjudul {Judul}, dirilis tahun {Tahun}");
        }

        public void InfoItem()
        {
            Console.WriteLine($"Item ini memiliki judul {Judul}, dirilis pada tahun {Tahun}");
        }
    }
    public class Buku : Item
    {
        public string Penulis { get; set; }

        public Buku(string judul, int tahun, string penulis) : base(judul, tahun)
        {
            Penulis = penulis;
        }

        public void CekPenulis()
        {
            Console.WriteLine($"Penulis buku ini adalah: {Penulis}");
        }

        public override void Deskripsi()
        {
            Console.WriteLine($"Buku: {Judul}, Penulis: {Penulis}, Tahun: {Tahun}");
        }
    }
    public class Majalah : Item
    {
        public string Edisi { get; set; }

        public Majalah(string judul, int tahun, string edisi) : base(judul, tahun)
        {
            Edisi = edisi;
        }

        public void InfoEdisi()
        {
            Console.WriteLine($"Edisi Majalah: {Edisi}");
        }

        public override void Deskripsi()
        {
            Console.WriteLine($"Majalah: {Judul}, Edisi: {Edisi}, Tahun: {Tahun}");
        }
    }

    public class Novel : Buku
    {
        public Novel(string judul, int tahun, string penulis) : base(judul, tahun, penulis) { }
        public void BacaSinopsis() => Console.WriteLine($"Membaca sinopsis novel {Judul}...");
    }

    public class Komik : Buku
    {
        public Komik(string judul, int tahun, string penulis) : base(judul, tahun, penulis) { }
        public void TampilkanIlustrasi() => Console.WriteLine($"Menampilkan ilustrasi komik {Judul}...");
    }
    public class MajalahAnak : Majalah
    {
        public MajalahAnak(string judul, int tahun, string edisi) : base(judul, tahun, edisi) { }
        public void KategoriAnak() => Console.WriteLine("Kategori: Anak-anak");
    }

    public class MajalahTeknologi : Majalah
    {
        public MajalahTeknologi(string judul, int tahun, string edisi) : base(judul, tahun, edisi) { }
        public void TopikTeknologi() => Console.WriteLine("Topik: Teknologi Terbaru");
    }
    public class Perpustakaan
    {
        private List<Item> koleksiItem = new List<Item>();

        public void TambahItem(Item itemBaru)
        {
            koleksiItem.Add(itemBaru);
        }

        public void DaftarItem()
        {
            Console.WriteLine("=== DAFTAR KOLEKSI PERPUSTAKAAN ===");
            foreach (var i in koleksiItem)
            {
                i.Deskripsi();
            }
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Perpustakaan perpus = new Perpustakaan();
            Novel n1 = new Novel("Laskar Pelangi", 2005, "Andrea Hirata");
            Komik k1 = new Komik("Naruto", 1999, "Masashi Kishimoto");
            MajalahTeknologi m1 = new MajalahTeknologi("Wired", 2024, "Januari");
            MajalahAnak ma1 = new MajalahAnak("Bobo", 2023, "Edisi Spesial");

            perpus.TambahItem(n1);
            perpus.TambahItem(k1);
            perpus.TambahItem(m1);
            perpus.TambahItem(ma1);

            perpus.DaftarItem();

            Console.WriteLine("\n=== MEMANGGIL METHOD KHUSUS ===");
            n1.BacaSinopsis();
            k1.TampilkanIlustrasi();
            m1.TopikTeknologi();
            ma1.KategoriAnak();

            Console.WriteLine("\nTekan tombol apapun untuk keluar...");
            Console.ReadKey();
        }
    }
}