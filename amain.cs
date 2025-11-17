using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lib
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Kutuphane k = new Kutuphane();
            int secim = -1;

            while (secim != 0)
            {
                Console.WriteLine("===== KÜTÜPHANE SİSTEMİ =====");
                Console.WriteLine("1. Yeni Kitap Ekle");
                Console.WriteLine("2. Tüm Kitapları Listele");
                Console.WriteLine("3. Kitap Ara (Ada göre)");
                Console.WriteLine("4. Kitap Sil");
                Console.WriteLine("5. Üye Ekle");
                Console.WriteLine("6. Üyeleri Listele");
                Console.WriteLine("7. Kitap Ödünç Ver");
                Console.WriteLine("8. Ödünç Alınan Kitapları Listele");
                Console.WriteLine("0. Çıkış");
                Console.WriteLine("=============================");
                Console.Write("Seçiminiz: ");

                secim = int.Parse(Console.ReadLine());
                Console.WriteLine();

                if (secim == 1) k.KitapEkle();
                else if (secim == 2) k.KitapListele();
                else if (secim == 3) k.KitapAra();
                else if (secim == 4) k.KitapSil();
                else if (secim == 5) k.UyeEkle();
                else if (secim == 6) k.UyeListele();
                else if (secim == 7) k.OduncVer();
                else if (secim == 8) k.OduncListe();
                else if (secim == 0) Console.WriteLine("Çıkılıyor...");
                else Console.WriteLine("Geçersiz seçim!\n");
            }
        }
    }

}
