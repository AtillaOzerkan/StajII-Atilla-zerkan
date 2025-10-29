using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace İlkoyun
{
    

    public class RuhEmiciKilic : Kilic
    {
        public RuhEmiciKilic() : base("Ruh Emici Kılıç", 10, 1) { }

        public override int VurusEtki(int verilenHasar)
        {
            return verilenHasar / 5; 
        }
    }

}
