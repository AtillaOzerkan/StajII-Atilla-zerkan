using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace İlkoyun
{
    
    public abstract class Zirh
    {
        public string Isim { get; set; }
        public int ZirhDegeri { get; set; }
        public int SeviyeGereksinimi { get; set; }

        public Zirh(string isim, int zirhDegeri, int seviyeGereksinimi = 1)
        {
            Isim = isim;
            ZirhDegeri = zirhDegeri;
            SeviyeGereksinimi = seviyeGereksinimi;
        }

        public override string ToString()
        {
            return $"{Isim} (Zırh: {ZirhDegeri}, Seviye Gereksinimi: {SeviyeGereksinimi})";
        }
    }

}
