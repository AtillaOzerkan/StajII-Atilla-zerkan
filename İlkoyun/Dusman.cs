using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace İlkoyun
{
    public class Dusman
    {
        public string Isim { get; set; }
        public int Can { get; set; }
        public int MaxCan { get; set; }
        public int Saldiri { get; set; }
        public int ExpOdul { get; set; }

        public Dusman(string isim, int can, int saldiri, int expOdul)
        {
            Isim = isim;
            MaxCan = can;
            Can = can;
            Saldiri = saldiri;
            ExpOdul = expOdul;
        }

        public override string ToString()
        {
            return $"{Isim} - Can: {Can}/{MaxCan}, Saldırı: {Saldiri}";
        }
    }

}
