using System;

namespace AracKiralamaSistemi
{
    internal class Program
    {
        // Verileri bellekte tutmak için diziler (veritabanı zorunlu değil)
        static string[] plakalar = new string[50];
        static string[] musteriler = new string[50];
        static string[] siniflar = new string[50];
        static int[] gunSayilari = new int[50];
        static double[] sozlesmeTutarlari = new double[50];
        static int kayitSayisi = 0;

        static void Main(string[] args)
        {
            bool devam = true;
            while (devam)
            {
                Console.Clear();
                Console.WriteLine("==========================================");
                Console.WriteLine("   ARAÇ KİRALAMA VE FİLO TAKİP SİSTEMİ    ");
                Console.WriteLine("==========================================");
                Console.WriteLine("1 - Yeni Araç Kiralama Kaydı Ekle");
                Console.WriteLine("2 - Tüm Kiralamaları Listele");
                Console.WriteLine("3 - Plaka veya Müşteri Adına Göre Ara");
                Console.WriteLine("4 - Tutara Göre Sırala ve Listele");
                Console.WriteLine("5 - Toplam Filo Gelirini Hesapla (Recursive)");
                Console.WriteLine("0 - Çıkış");
                Console.Write("Seçiminiz: ");

                string secim = Console.ReadLine();

                switch (secim)
                {
                    case "1":
                        KiralamaEkle();
                        break;
                    case "2":
                        Listele();
                        break;
                    case "3":
                        Ara();
                        break;
                    case "4":
                        SiralaVeListele();
                        break;
                    case "5":
                        double toplamGelir = ToplamGelirRecursive(kayitSayisi - 1);
                        Console.WriteLine($"\nToplam Kayıtlı Sözleşme Sayısı: {kayitSayisi}");
                        Console.WriteLine($"Toplam Filo Geliri (Özyinelemeli): {toplamGelir:N2} TL");
                        break;
                    case "0":
                        devam = false;
                        Console.WriteLine("Sistemden çıkılıyor...");
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim! Lütfen 0-5 arası bir değer girin.");
                        break;
                }

                if (devam)
                {
                    Console.WriteLine("\nAna menüye dönmek için bir tuşa basın...");
                    Console.ReadKey();
                }
            }
        }

        // 1. Yeni Araç Kiralama Ekleme (switch-case, TryParse, indirim hesabı)
        static void KiralamaEkle()
        {
            if (kayitSayisi >= plakalar.Length)
            {
                Console.WriteLine("Maksimum kayıt kapasitesine ulaşıldı!");
                return;
            }

            Console.Write("\nAraç Plakası: ");
            string plaka = Console.ReadLine().Trim().ToUpper();

            Console.Write("Müşteri Adı Soyadı: ");
            string musteri = Console.ReadLine().Trim();

            Console.WriteLine("Araç Sınıfı Seçin: [1] Ekonomik (1000 TL/gün)  [2] Sedan (1500 TL/gün)  [3] SUV (2500 TL/gün)");
            Console.Write("Sınıf (1-3): ");
            string sinifSecim = Console.ReadLine();

            string sinifAdi = "";
            double gunlukUcret = 0;

            switch (sinifSecim)
            {
                case "1":
                    sinifAdi = "Ekonomik";
                    gunlukUcret = 1000;
                    break;
                case "2":
                    sinifAdi = "Sedan";
                    gunlukUcret = 1500;
                    break;
                case "3":
                    sinifAdi = "SUV";
                    gunlukUcret = 2500;
                    break;
                default:
                    Console.WriteLine("Geçersiz sınıf seçimi! İşlem iptal edildi.");
                    return;
            }

            int gun = 0;
            while (true)
            {
                Console.Write("Kiralama Gün Sayısı: ");
                if (int.TryParse(Console.ReadLine(), out gun) && gun > 0)
                    break;
                Console.WriteLine("Hata: Lütfen sıfırdan büyük geçerli bir gün sayısı girin!");
            }

            Console.Write("Kasko / Ek Sigorta İsteniyor mu? (E/H, +300 TL/gün): ");
            string sigortaCevap = Console.ReadLine().Trim().ToUpper();
            bool sigortaVar = (sigortaCevap == "E");

            double hamTutar = gunlukUcret * gun;
            double sigortaTutari = sigortaVar ? (300 * gun) : 0;
            double araToplam = hamTutar + sigortaTutari;
            double indirimTutari = 0;

            // 10 gün ve üzeri kiralamalarda %10 uzun süreli kiralama indirimi
            if (gun >= 10)
            {
                indirimTutari = araToplam * 0.10;
            }

            double netTutar = araToplam - indirimTutari;

            // Dizilere kaydet
            plakalar[kayitSayisi] = plaka;
            musteriler[kayitSayisi] = musteri;
            siniflar[kayitSayisi] = sinifAdi;
            gunSayilari[kayitSayisi] = gun;
            sozlesmeTutarlari[kayitSayisi] = netTutar;
            kayitSayisi++;

            Console.WriteLine("\n--- SÖZLEŞME ÖZETİ ---");
            Console.WriteLine($"Plaka / Müşteri     : {plaka} - {musteri}");
            Console.WriteLine($"Araç Sınıfı / Gün   : {sinifAdi} ({gun} gün x {gunlukUcret:N2} TL)");
            Console.WriteLine($"Araç Kira Tutarı    : {hamTutar:N2} TL");
            Console.WriteLine($"Sigorta Farkı       : {sigortaTutari:N2} TL");
            Console.WriteLine($"Uzun Süre İndirimi  : -{indirimTutari:N2} TL");
            Console.WriteLine($"NET ÖDENECEK TUTAR  : {netTutar:N2} TL");
        }

        // 2. Listeleme
        static void Listele()
        {
            if (kayitSayisi == 0)
            {
                Console.WriteLine("\nHenüz kayıtlı kiralama bulunmuyor.");
                return;
            }

            Console.WriteLine("\n--- KAYITLI KİRALAMALAR ---");
            for (int i = 0; i < kayitSayisi; i++)
            {
                Console.WriteLine($"{i + 1}. Plaka: {plakalar[i]} | Müşteri: {musteriler[i]} | Sınıf: {siniflar[i]} | Gün: {gunSayilari[i]} | Tutar: {sozlesmeTutarlari[i]:N2} TL");
            }
        }

        // 3. String Metotları ile Arama
        static void Ara()
        {
            if (kayitSayisi == 0)
            {
                Console.WriteLine("\nArama yapılacak kayıt bulunmuyor.");
                return;
            }

            Console.Write("\nAranacak Plaka veya Müşteri Adı: ");
            string aranan = Console.ReadLine().Trim().ToLower();
            bool bulundu = false;

            Console.WriteLine("\n--- ARAMA SONUÇLARI ---");
            for (int i = 0; i < kayitSayisi; i++)
            {
                if (plakalar[i].ToLower().Contains(aranan) || musteriler[i].ToLower().Contains(aranan))
                {
                    Console.WriteLine($"Plaka: {plakalar[i]} | Müşteri: {musteriler[i]} | Sınıf: {siniflar[i]} | Tutar: {sozlesmeTutarlari[i]:N2} TL");
                    bulundu = true;
                }
            }

            if (!bulundu)
                Console.WriteLine("Eşleşen kayıt bulunamadı.");
        }

        // 4. Array.Sort ile Tutara Göre Sıralama
        static void SiralaVeListele()
        {
            if (kayitSayisi == 0)
            {
                Console.WriteLine("\nSıralanacak kayıt bulunmuyor.");
                return;
            }

            double[] kopyaTutarlar = new double[kayitSayisi];
            Array.Copy(sozlesmeTutarlari, kopyaTutarlar, kayitSayisi);
            Array.Sort(kopyaTutarlar);

            Console.WriteLine("\n--- TUTARA GÖRE KÜÇÜKTEN BÜYÜĞE SIRALAMA ---");
            for (int i = 0; i < kayitSayisi; i++)
            {
                Console.WriteLine($"{i + 1}. Sözleşme Tutarı: {kopyaTutarlar[i]:N2} TL");
            }
        }

        // 5. Özyinelemeli (Recursive) Metot - Toplam Filo Geliri
        static double ToplamGelirRecursive(int index)
        {
            if (index < 0)
                return 0;

            return sozlesmeTutarlari[index] + ToplamGelirRecursive(index - 1);
        }
    }
}
