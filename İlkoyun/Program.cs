using İlkoyun.İlkoyun.İlkoyun;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace İlkoyun
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Oyuncu adını girin: ");
            string isim = Console.ReadLine();

            Console.WriteLine("Sınıfını seç (Savaşçı / Büyücü / Okçu): ");
            string sinif = Console.ReadLine();

            Oyuncu oyuncu = new Oyuncu(isim, sinif);
            Oyun oyun = new Oyun(oyuncu);
            oyun.Baslat();

        }
    }
}
