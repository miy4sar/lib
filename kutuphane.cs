using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lib
{
    internal class Kutuphane
    {
        public List<Kitap> Kitaplar = new List<Kitap>();
        public List<Uye> Uyeler = new List<Uye>();

        
        public void KitapEkle()
        {
            Console.Write("ISBN: ");
            string isbn = Console.ReadLine();
            Console.Write("Kitap Adı: ");
            string ad = Console.ReadLine();
            Console.Write("Yazar: ");
            string yazar = Console.ReadLine();

            Kitap yeni = new Kitap(isbn, ad, yazar);
            Kitaplar.Add(yeni);

            Console.WriteLine("Kitap eklendi.\n");
        }

        
        public void KitapListele()
        {
            if (Kitaplar.Count == 0)
            {
                Console.WriteLine("Kütüphanede kitap yok.\n");
                return;
            }

            foreach (var k in Kitaplar)
            {
                Console.WriteLine($"{k.Ad} - {k.Yazar} | ISBN: {k.ISBN} | Durum: {(k.OduncteMi ? "Ödünçte" : "Müsait")}");
            }
            Console.WriteLine();
        }

        
        public void KitapAra()
        {
            Console.Write("Aranacak kitap adı: ");
            string aranacak = Console.ReadLine();

            var bulunan = Kitaplar.Where(k => k.Ad.ToLower().Contains(aranacak.ToLower())).ToList();

            if (bulunan.Count == 0)
            {
                Console.WriteLine("Kitap bulunamadı.\n");
                return;
            }

            foreach (var k in bulunan)
            {
                Console.WriteLine($"{k.Ad} - {k.Yazar} | ISBN: {k.ISBN}");
            }
            Console.WriteLine();
        }

        
        public void KitapSil()
        {
            Console.Write("Silinecek kitabın ISBN'i: ");
            string isbn = Console.ReadLine();

            Kitap sil = Kitaplar.FirstOrDefault(k => k.ISBN == isbn);

            if (sil == null)
            {
                Console.WriteLine("Kitap bulunamadı.\n");
                return;
            }

            Kitaplar.Remove(sil);
            Console.WriteLine("Kitap silindi.\n");
        }

        
        public void UyeEkle()
        {
            Console.Write("Üye No: ");
            int no = int.Parse(Console.ReadLine());

            Console.Write("Ad Soyad: ");
            string ad = Console.ReadLine();

            Uyeler.Add(new Uye(no, ad));
            Console.WriteLine("Üye eklendi.\n");
        }

        
        public void UyeListele()
        {
            if (Uyeler.Count == 0)
            {
                Console.WriteLine("Hiç üye yok.\n");
                return;
            }

            foreach (var u in Uyeler)
            {
                Console.WriteLine($"{u.UyeNo} - {u.AdSoyad} | Aldığı kitap sayısı: {u.AldigiKitaplar.Count}");
            }
            Console.WriteLine();
        }

        
        public void OduncVer()
        {
            Console.Write("Üye No: ");
            int uyeNo = int.Parse(Console.ReadLine());

            var uye = Uyeler.FirstOrDefault(u => u.UyeNo == uyeNo);
            if (uye == null)
            {
                Console.WriteLine("Üye bulunamadı.\n");
                return;
            }

            Console.Write("Kitap ISBN: ");
            string isbn = Console.ReadLine();

            var kitap = Kitaplar.FirstOrDefault(k => k.ISBN == isbn);
            if (kitap == null)
            {
                Console.WriteLine("Kitap bulunamadı.\n");
                return;
            }

            if (kitap.OduncteMi)
            {
                Console.WriteLine("Kitap zaten ödünçte!\n");
                return;
            }

            kitap.OduncteMi = true;
            uye.AldigiKitaplar.Add(kitap);

            Console.WriteLine("Kitap ödünç verildi.\n");
        }

       
        public void OduncListe()
        {
            var odunc = Kitaplar.Where(k => k.OduncteMi).ToList();

            if (odunc.Count == 0)
            {
                Console.WriteLine("Ödünç alınmış kitap yok.\n");
                return;
            }

            foreach (var k in odunc)
            {
                Console.WriteLine($"{k.Ad} - {k.Yazar} | ISBN: {k.ISBN}");
            }
            Console.WriteLine();
        }
    }

}
