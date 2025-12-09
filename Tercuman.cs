using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasitCeviriUygulamasi
{
    internal class Tercuman
    {
        // Kelimeleri hafızada tutmak için bir "Sözlük" (Dictionary) yapısı kullanıyoruz.
        // Bu yapı "Anahtar (Türkçe)" ve "Değer (Yabancı Dil)" mantığıyla çalışır.
        private Dictionary<string, string> ingilizceSozluk;
        private Dictionary<string, string> almancaSozluk;

        // Kurucu Metot (Constructor): Sınıf oluşturulduğunda ilk burası çalışır.
        public Tercuman()
        {
            ingilizceSozluk = new Dictionary<string, string>();
            almancaSozluk = new Dictionary<string, string>();

            // Sözlüğümüze ödev için örnek kelimeler ekleyelim (Veritabanı yerine)
            VeriYukle();
        }

        private void VeriYukle()
        {
            // İngilizce Veriler
            ingilizceSozluk.Add("merhaba", "hello");
            ingilizceSozluk.Add("kitap", "book");
            ingilizceSozluk.Add("bilgisayar", "computer");
            ingilizceSozluk.Add("okul", "school");
            ingilizceSozluk.Add("öğrenci", "student");

            // Almanca Veriler
            almancaSozluk.Add("merhaba", "hallo");
            almancaSozluk.Add("kitap", "buch");
            almancaSozluk.Add("bilgisayar", "computer");
            almancaSozluk.Add("okul", "schule");
            almancaSozluk.Add("öğrenci", "student");
        }

        // Çeviri işlemini yapan ana metot
        public string Cevir(string kelime, string hedefDil)
        {
            // Kullanıcı büyük-küçük harf karıştırabilir, hepsini küçültelim.
            string arananKelime = kelime.ToLower();
            string sonuc = "Bulunamadı";

            if (hedefDil == "Ingilizce")
            {
                // Dictionary içinde bu kelime var mı diye kontrol ediyoruz (ContainsKey)
                if (ingilizceSozluk.ContainsKey(arananKelime))
                {
                    sonuc = ingilizceSozluk[arananKelime];
                }
            }
            else if (hedefDil == "Almanca")
            {
                if (almancaSozluk.ContainsKey(arananKelime))
                {
                    sonuc = almancaSozluk[arananKelime];
                }
            }

            return sonuc;
        }
    }
}
    

