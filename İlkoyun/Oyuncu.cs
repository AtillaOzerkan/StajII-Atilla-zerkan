using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace İlkoyun
{
    using System;
    using System.Collections.Generic;

    namespace İlkoyun
    {

        using System;
        using System.Collections.Generic;

        namespace İlkoyun
        {
            public class Oyuncu
            {
                public string Isim { get; set; }
                public string Sinif { get; set; }
                public int Altin { get; private set; } = 50; 


                public int Seviye { get; private set; } = 1;
                public int Tecrube { get; private set; } = 0;
                public int TecrubeGereksinimi { get; private set; } = 100;

                public int MaxCan { get; private set; }
                public int Can { get; private set; }

                public int MaxMana { get; private set; }
                public int Mana { get; private set; }

                public int Saldiri { get; private set; }

                public Kilic KullandigiKilic { get; set; }
                public List<Kilic> KilicEnvanteri { get; private set; } = new List<Kilic>();

                public Zirh KullandigiZirh { get; set; }
                public List<Zirh> ZirhEnvanteri { get; set; } = new List<Zirh>();

                public int ToplamZirh
                {
                    get
                    {
                        return KullandigiZirh != null ? KullandigiZirh.ZirhDegeri : 0;
                    }
                }

                private int manaDolumSayaci = 0;

                public Oyuncu(string isim, string sinif)
                {
                    Isim = isim;
                    Sinif = sinif;
                    KilicEnvanteri.Add(new KanaSusamisKilic());
                    KullandigiKilic = KilicEnvanteri[0];

                    ZirhEnvanteri.Add(new HafifZirh());
                    KullandigiZirh = ZirhEnvanteri[0];


                    switch (sinif.ToLower())
                    {
                        case "savaşçı":
                            MaxCan = 120;
                            MaxMana = 30;
                            Saldiri = 15;
                            break;
                        case "büyücü":
                            MaxCan = 80;
                            MaxMana = 100;
                            Saldiri = 10;
                            break;
                        case "okçu":
                            MaxCan = 100;
                            MaxMana = 60;
                            Saldiri = 12;
                            break;
                        default:
                            MaxCan = 100;
                            MaxMana = 50;
                            Saldiri = 10;
                            break;
                    }

                    Can = MaxCan;
                    Mana = MaxMana / 2;
                }


                    public void AltinEkle(int miktar)
                {
                    Altin += miktar;
                }

                public bool AltinHarca(int miktar)
                {
                    if (Altin >= miktar)
                    {
                        Altin -= miktar;
                        return true;
                    }
                    else
                    {
                        Console.WriteLine("Yeterli altının yok!");
                        return false;
                    }
                }


                public void Goster()
                {
                    Console.WriteLine($"\n{Isim} - {Sinif} | Seviye: {Seviye} | EXP: {Tecrube}/{TecrubeGereksinimi}");
                    Console.WriteLine($"Can: {Can}/{MaxCan} | Mana: {Mana}/{MaxMana}");
                    Console.WriteLine($"Saldırı: {Saldiri} | Zırh: {ToplamZirh}");
                    Console.WriteLine($"Kılıç: {(KullandigiKilic != null ? KullandigiKilic.ToString() : "Yok")}");
                    Console.WriteLine($"Zırh: {(KullandigiZirh != null ? KullandigiZirh.ToString() : "Yok")}");
                }
                public void CanVeManaGosterBar()
                {
                    Console.Write("Can  : ");
                    BarGoster(Can, MaxCan, ConsoleColor.Red);

                    Console.Write("Mana : ");
                    BarGoster(Mana, MaxMana, ConsoleColor.Blue);
                }

                private void BarGoster(int mevcut, int maksimum, ConsoleColor renk)
                {
                    int barUzunlugu = 20;
                    int doluKarakter = (int)((double)mevcut / maksimum * barUzunlugu);

                    Console.ForegroundColor = renk;
                    Console.Write("[");
                    for (int i = 0; i < barUzunlugu; i++)
                    {
                        if (i < doluKarakter)
                            Console.Write("█");
                        else
                            Console.Write("-");
                    }
                    Console.WriteLine("]");
                    Console.ResetColor();
                }

                public void TecrubeKazan(int miktar)
                {
                    Tecrube += miktar;
                    while (Tecrube >= TecrubeGereksinimi)
                    {
                        SeviyeAtla();
                    }
                }

                private void SeviyeAtla()
                {
                    Seviye++;
                    Tecrube -= TecrubeGereksinimi;
                    TecrubeGereksinimi = (int)(TecrubeGereksinimi * 1.5);

                    MaxCan += 10;
                    MaxMana += 5;
                    Saldiri += 2;

                    Can = MaxCan;
                    Mana = MaxMana;

                    Console.WriteLine($"\nTEBRİKLER! {Isim} seviye atladı! Yeni Seviye: {Seviye}");
                }

                public void CanArtir(int miktar)
                {
                    Can += miktar;
                    if (Can > MaxCan) Can = MaxCan;
                }

                public void ManaArtir(int miktar)
                {
                    Mana += miktar;
                    if (Mana > MaxMana) Mana = MaxMana;
                }

                public void ManaYavasDol()
                {
                    manaDolumSayaci++;
                    if (manaDolumSayaci >= 3)
                    {
                        ManaArtir(1);
                        manaDolumSayaci = 0;
                    }
                }

                public bool OzelYetenekKullan(int manaMaliyeti)
                {
                    if (Mana >= manaMaliyeti)
                    {
                        Mana -= manaMaliyeti;
                        Console.WriteLine($"{manaMaliyeti} mana harcandı. Özel yetenek kullanıldı!");
                        return true;
                    }
                    else
                    {
                        Console.WriteLine("Yetersiz mana!");
                        return false;
                    }
                }
            }
        }

    }
}