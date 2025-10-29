using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace İlkoyun
{
    //KanaSusamisKilic.cs dosyasına yazılmalı

    public class KanaSusamisKilic : Kilic
    {
        private int ekstraHasar = 0;

        public KanaSusamisKilic() : base("Kana Susamış Kılıç", 12, 2) { }

        public override void DusmanOlduruldu()
        {
            ekstraHasar += 1;
        }

        public override int HasarVer()
        {
            return TemelHasar + ekstraHasar;
        }
    }
}

