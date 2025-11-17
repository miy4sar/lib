using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

internal class Kitap
{
    public string ISBN { get; set; }
    public string Ad { get; set; }
    public string Yazar { get; set; }
    public bool OduncteMi { get; set; }

    public Kitap(string isbn, string ad, string yazar)
    {
        ISBN = isbn;
        Ad = ad;
        Yazar = yazar;
        OduncteMi = false;
    }
}
