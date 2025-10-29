using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace İlkoyun
{
    public abstract class Kilic
    {

        public string Isim { get; set; }
        public int TemelHasar { get; set; }
        public int SeviyeGereksinimi { get; set; }

        public Kilic(string isim, int temelHasar, int seviyeGereksinimi = 1)
        {
            Isim = isim;
            TemelHasar = temelHasar;
            SeviyeGereksinimi = seviyeGereksinimi;
        }

        
        public virtual int HasarVer()
        {
            return TemelHasar;
        }

        
        public virtual int VurusEtki(int verilenHasar)
        {
            return 0; // Varsayılan olarak ek etki yok
        }

        // Düşman öldürülünce çağrılır (örn: kana susamış)
        public virtual void DusmanOlduruldu() { }

        public override string ToString()
        {
            return $"{Isim} (Hasar: {TemelHasar}, Seviye Gereksinimi: {SeviyeGereksinimi})";
        }
    }
}
