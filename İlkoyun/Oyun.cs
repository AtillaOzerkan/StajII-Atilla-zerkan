using İlkoyun;
using İlkoyun.İlkoyun.İlkoyun;
using System;
using System.Collections.Generic;

namespace İlkoyun
{
    public class Oyun
    {
        private Oyuncu oyuncu;
        private bool bekleKullanildi = false;

        public Oyun(Oyuncu oyuncu)
        {
            this.oyuncu = oyuncu;
        }

        public void Baslat()
        {
            bool oyunDevam = true;

            while (oyunDevam)
            {
                Console.Clear();
                oyuncu.Goster();
                oyuncu.CanVeManaGosterBar();

                bool turBitti = false;
                List<string> buTurKullanilanSecimler = new List<string>();

                while (!turBitti)
                {
                    Console.WriteLine("\n----- Menü -----");
                    Console.WriteLine("1 - Bekle (can yeniler, sadece 1 kez kullanılabilir)");
                    Console.WriteLine("2 - Özel Yetenek Kullan (20 mana)");
                    Console.WriteLine("3 - İlerle (Düşman ya da olay)");
                    Console.WriteLine("4 - Sandık Aç");
                    Console.WriteLine("5 - Envanteri Gör");
                    Console.WriteLine("6 - Çıkış");

                    Console.Write("Seçimin: ");
                    string secim = Console.ReadLine();

                    if (buTurKullanilanSecimler.Contains(secim))
                    {
                        Console.WriteLine("Bu seçeneği bu tur tekrar kullanamazsın!");
                        continue;
                    }

                    switch (secim)
                    {
                        case "1":
                            if (!bekleKullanildi)
                            {
                                Console.WriteLine("Dinlendin, canın yenilendi!");
                                oyuncu.CanArtir(20);
                                bekleKullanildi = true;
                                turBitti = true;
                            }
                            else
                            {
                                Console.WriteLine("Bekle seçeneği sadece 1 kez kullanılabilir!");
                            }
                            break;

                        case "2":
                            if (oyuncu.OzelYetenekKullan(20))
                            {
                                Console.WriteLine("Özel yetenek başarıyla kullanıldı.");
                                turBitti = true;
                            }
                            else
                            {
                                Console.WriteLine("Yetersiz mana, başka bir seçenek seç.");
                                buTurKullanilanSecimler.Add("2");
                            }
                            break;

                        case "3":
                            Console.WriteLine("İlerliyorsun...");
                            RasgeleOlay();
                            turBitti = true;
                            break;

                        case "4":
                            Console.WriteLine("Bir sandık buldun...");
                            SandikAc();
                            turBitti = true;
                            break;

                        case "5":
                            EnvanteriYonet();
                            break;

                        case "6":
                            Console.WriteLine("Oyundan çıkılıyor...");
                            oyunDevam = false;
                            turBitti = true;
                            break;

                        default:
                            Console.WriteLine("Geçersiz seçim.");
                            break;
                    }
                }

                oyuncu.ManaYavasDol();
                Console.WriteLine("\nDevam etmek için bir tuşa bas...");
                Console.ReadKey();
            }
        }

        private void RasgeleOlay()
        {
            Random rnd = new Random();
            int secim = rnd.Next(0, 100);

            if (secim < 50)
            {
                Console.WriteLine("Bir düşmanla karşılaştın!");
                Dusman dusman = DusmanOlustur();
                Savas(dusman);
            }
            else if (secim < 80)
            {
                int bonus = rnd.Next(10, 21);
                oyuncu.CanArtir(bonus);
                oyuncu.ManaArtir(5);
                Console.WriteLine($"Dinlenme alanı buldun. +{bonus} can, +5 mana kazandın!");
            }
            else
            {
                int zarar = rnd.Next(5, 16);
                oyuncu.CanArtir(-zarar);
                Console.WriteLine($"Bir tuzağa düştün! -{zarar} can kaybettin.");
            }
        }

        private void EnvanteriYonet()
        {
            Console.WriteLine("\n--- Envanter ---");
            Console.WriteLine($"Altın: {oyuncu.Altin}");
            Console.WriteLine("1 - Kılıçları gör ve değiştir");
            Console.WriteLine("2 - Zırhları gör ve değiştir");
            Console.WriteLine("0 - Geri dön");

            string secim = Console.ReadLine();

            switch (secim)
            {
                case "1":
                    // kılıç değiştirme kodu
                    break;
                case "2":
                    // zırh değiştirme kodu
                    break;
                default:
                    return;
            }
        }

        private Dusman DusmanOlustur()
        {
            Random rnd = new Random();
            int secim = rnd.Next(0, 3);

            switch (secim)
            {
                case 0: return new Dusman("Kurt", 30, 8, 40);
                case 1: return new Dusman("Haydut", 50, 10, 60);
                case 2: return new Dusman("İskelet", 40, 12, 50);
                default: return new Dusman("Gizemli Yaratık", 60, 14, 70);
            }
        }

        private void Savas(Dusman dusman)
        {
            Console.WriteLine($"\n{dusman.Isim} ile savaşa girdin!");

            while (dusman.Can > 0 && oyuncu.Can > 0)
            {
                Console.WriteLine($"\n{oyuncu.Isim}: {oyuncu.Can}/{oyuncu.MaxCan} HP | Mana: {oyuncu.Mana}/{oyuncu.MaxMana}");
                Console.WriteLine($"{dusman.Isim}: {dusman.Can}/{dusman.MaxCan} HP");

                Console.WriteLine("\nNe yapmak istiyorsun?");
                Console.WriteLine("1 - Saldır");
                Console.WriteLine("2 - Özel Yetenek (20 mana)");
                Console.Write("Seçimin: ");
                string secim = Console.ReadLine();

                int verilenHasar = 0;

                if (secim == "1")
                {
                    verilenHasar = oyuncu.Saldiri;
                    if (oyuncu.KullandigiKilic != null)
                        verilenHasar += oyuncu.KullandigiKilic.HasarVer();

                    dusman.Can -= verilenHasar;
                    Console.WriteLine($"{oyuncu.Isim}, {verilenHasar} hasar verdi!");
                }
                else if (secim == "2")
                {
                    if (oyuncu.OzelYetenekKullan(20))
                    {
                        verilenHasar = oyuncu.Saldiri + 10;
                        dusman.Can -= verilenHasar;
                        Console.WriteLine($"{oyuncu.Isim} özel yetenek kullandı ve {verilenHasar} hasar verdi!");
                    }
                    else
                    {
                        continue;
                    }
                }
                else
                {
                    Console.WriteLine("Geçersiz seçim.");
                    continue;
                }

                if (oyuncu.KullandigiKilic != null)
                {
                    int ekstraCan = oyuncu.KullandigiKilic.VurusEtki(verilenHasar);
                    oyuncu.CanArtir(ekstraCan);
                }

                if (dusman.Can <= 0) break;

                int dusmanHasar = dusman.Saldiri - oyuncu.ToplamZirh;
                if (dusmanHasar < 0) dusmanHasar = 0;

                oyuncu.CanArtir(-dusmanHasar);
                Console.WriteLine($"{dusman.Isim}, {dusmanHasar} hasar verdi!");
            }

            if (oyuncu.Can > 0)
            {
                Console.WriteLine($"\n{dusman.Isim} yenildi!");
                oyuncu.TecrubeKazan(dusman.ExpOdul);

                if (oyuncu.KullandigiKilic != null)
                    oyuncu.KullandigiKilic.DusmanOlduruldu();

                Random rng = new Random();
                int sans = rng.Next(0, 100);

                if (sans < 30)
                {
                    Console.WriteLine("Bir sağlık iksiri buldun! Canın yenilendi.");
                    oyuncu.CanArtir(20);
                }
                else if (sans < 50)
                {
                    Console.WriteLine("Bir mana iksiri buldun! Manan arttı.");
                    oyuncu.ManaArtir(15);
                }
                else if (sans < 65)
                {
                    Kilic yeniKilic = RastgeleKilicUret();
                    oyuncu.KilicEnvanteri.Add(yeniKilic);
                    Console.WriteLine($"Yeni bir kılıç buldun: {yeniKilic.Isim} → envantere eklendi!");
                }
                else
                {
                    Console.WriteLine("Hiçbir ganimet bulamadın.");
                }
            }
            else
            {
                Console.WriteLine("\nYenildin... Oyun bitiyor.");
                Environment.Exit(0);
            }
        }

        private Kilic RastgeleKilicUret()
        {
            Random rnd = new Random();
            int secim = rnd.Next(0, 2);

            if (secim == 0) return new KanaSusamisKilic();
            else return new RuhEmiciKilic();
        }

        private void SandikAc()
        {
            Console.WriteLine("\nBir sandık buldun... Açılıyor...");

            Random rnd = new Random();
            int sans = rnd.Next(0, 100);

            if (sans < 60)
            {
                Kilic yeniKilic = RastgeleKilicUret();
                oyuncu.KilicEnvanteri.Add(yeniKilic);
                Console.WriteLine($"Sandığın içinden {yeniKilic.Isim} çıktı! Envantere eklendi.");
            }
            else if (sans < 90)
            {
                Console.WriteLine("Sandığın içinden sağlam bir zırh çıktı! (zırh sistemi ileride buraya entegre edilecek)");
            }
            else
            {
                Console.WriteLine("Sandık boş çıktı.");
            }
        }
    }
}
