using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AkıllıMarketYonetimSistemi
{
    class Urun
    {
        public string isim;
        public string kategori;
        private double fiyat; 
        public double Fiyat
        {
            get { return fiyat; }
            set 
            { 
                if(value < 0)
                {
                    throw new Exception("Fiyat negatif sayı olamaz!");
                }
                fiyat = value; 
            }
        }
        private int stok;
        public int Stok
        {
            get { return stok; }
            set 
            {
                if(value < 0)
                {
                    throw new Exception("Sıfır sayıda stok eklenemez!");
                }
                stok = value; 
            }
        }

        public Urun(string urunIsim, string kategoriBilgi, double birimFiyat, int stokMiktar)
        {
            isim = urunIsim;
            kategori = kategoriBilgi;
            Fiyat = birimFiyat;
            Stok = stokMiktar;
        }

        public override string ToString()
        {
            return $"{isim} - {kategori} | Fiyat: {fiyat} | Stok: {stok}";
        }
    }

    class Market
    {
        private List<Urun> urunler = new List<Urun>();
        private double toplamCiro = 0;

        public void UrunEkle(Urun yeniUrun)
        {
            urunler.Add(yeniUrun);
            Console.WriteLine($"{yeniUrun.isim} markete eklendi");
        }

        public void UrunSat(ref Urun urun,int adet)
        {
            if(adet <= 0)
            {
                Console.WriteLine("Urun adeti sıfırdan büyük olmalıdır!");
            }
            else if(urun.Stok >= adet)
            {
                urun.Stok -= adet;
                double tutar = adet * urun.Fiyat;
                toplamCiro += tutar;
                Console.WriteLine($"{adet} adet {urun.isim} satıldı. Toplam fiyat: {tutar}");
            }
            else
            {
                Console.WriteLine("Yeterli stok yok!");
            }
        }

        public void ToplamCiroHesapla(out double ciro)
        {
            ciro = toplamCiro;
        }

        public void UrunleriListele()
        {
            for(int i = 0;i < urunler.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {urunler[i]}");
            }
        }

        public Urun UrunGetir(int index)
        {
            if (index >= 0 && index < urunler.Count)
                return urunler[index];
            else
                return null;
        }

    }

    class Program
    {
        static void Main(string[] args)
        {
            Market market = new Market();

            market.UrunEkle(new Urun("Ejder meyvesi", "Meyve", 39.90, 100));
            market.UrunEkle(new Urun("RedBull", "İçecek", 49, 50));
            market.UrunEkle(new Urun("Peynir", "Süt Ürünü", 90, 30));

            while (true)
            {
                Console.WriteLine("\n|~~~MARKET YÖNETİM SİSTEMİ~~~|");
                Console.WriteLine("1. Ürünleri Listele");
                Console.WriteLine("2. Ürün Sat");
                Console.WriteLine("3. Toplam Ciroyu Görüntüle");
                Console.WriteLine("4. Çıkış");
                Console.Write("\nSeçiminiz: ");

                string secim = Console.ReadLine();
                Console.Clear();

                switch (secim)
                {
                    case "1":
                        market.UrunleriListele();
                        break;
                    case "2":;
                        market.UrunleriListele();
                        Console.WriteLine();
                        Console.WriteLine("Satmak istediğiniz ürün numarasını giriniz: ");
                        int index = Convert.ToInt32(Console.ReadLine()) - 1;
                        Urun secilen = market.UrunGetir(index);
                        if (secilen != null)
                        {
                            Console.WriteLine();
                            Console.Write("Kaç adet satmak istiyorsunuz? ");
                            int adet = Convert.ToInt32(Console.ReadLine());
                            market.UrunSat(ref secilen, adet);
                        }
                        else
                        {
                            Console.WriteLine("Geçersiz ürün numarası!");
                        }
                        break;
                    case "3":
                        market.ToplamCiroHesapla(out double ciro);
                        Console.WriteLine($"Toplam cironuz: {ciro}");
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine("Geçersiz seçim!");
                        break;
                }
            }
        }
    }
}
