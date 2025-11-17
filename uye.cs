using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lib
{
    internal class Uye
    {
        public int UyeNo { get; set; }
        public string AdSoyad { get; set; }
        public List<Kitap> AldigiKitaplar { get; set; }

        public Uye(int uyeNo, string adSoyad)
        {
            UyeNo = uyeNo;
            AdSoyad = adSoyad;
            AldigiKitaplar = new List<Kitap>();
        }
    }

}
