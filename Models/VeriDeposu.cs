using DersKayitSistemi.Servisler;

namespace DersKayitSistemi.Models;

public static class VeriDeposu
{
    public static List<Ogrenci> Ogrenciler { get; } = [];
    public static List<Danisman> Danismanlar { get; } = [];
    public static List<Ders> Dersler { get; } = [];
    public static List<DersKayitTalebi> KayitTalepleri { get; } = [];

    public static Ogrenci? AktifOgrenci { get; set; }
    public static Danisman? AktifDanisman { get; set; }

    static VeriDeposu()
    {
        Danismanlar.Add(new Danisman
        {
            KullaniciAdi = "danisman",
            Sifre = "1234",
            AdSoyad = "Dr. Öğr. Üyesi Yusuf Özgenç",
            Unvan = "Dr. Öğr. Üyesi",
            Bolum = "Yönetim Bilişim Sistemleri",
            Eposta = "yusuf.ozgenc@universite.edu.tr",
            SosyalMedya = "Instagram & TikTok: @yusufozgencs",
            Ofis = "Düzce Üniversitesi, İşletme Fakültesi, Ankadorm 3. Kat, Oda 26"
        });
        Dersler.AddRange(
        [
            new Ders
            {
                DersKodu = "YBS201",
                DersAdi = "Nesne Tabanlı Programlama",
                Kredi = 4,
                Gun = "Pazartesi",
                Saat = "10:00 - 12:00",
                OnKosulKodu = "YBS101",
                HocaAdi = "Dr. Öğr. Üyesi Sultan Seven",
                Konular = ["Sınıf ve nesne yapısı", "Kalıtım ve çok biçimlilik", "Arayüz ve koleksiyonlar"],
                MaksimumKontenjan = 30,
                KayitliOgrenciSayisi = 25
            },
            new Ders
            {
                DersKodu = "YBS203",
                DersAdi = "Veritabanı Yönetim Sistemleri",
                Kredi = 4,
                Gun = "Pazartesi",
                Saat = "10:00 - 12:00",
                OnKosulKodu = "",
                HocaAdi = "Dr. Öğr. Üyesi Beyza Gün",
                Konular = ["İlişkisel veritabanı modeli", "Normalizasyon", "SQL sorgu ve işlem mantığı"],
                MaksimumKontenjan = 30,
                KayitliOgrenciSayisi = 18
            },
            new Ders
            {
                DersKodu = "YBS205",
                DersAdi = "Algoritmalar ve Veri Yapıları",
                Kredi = 3,
                Gun = "Salı",
                Saat = "13:00 - 15:00",
                OnKosulKodu = "YBS203",
                HocaAdi = "Doç. Dr. Zeynep Çarıkçı",
                Konular = ["Temel algoritma tasarımı", "Doğrusal ve ağaç veri yapıları", "Zaman ve bellek analizi"],
                MaksimumKontenjan = 25,
                KayitliOgrenciSayisi = 12
            },
            new Ders
            {
                DersKodu = "YBS207",
                DersAdi = "Sistem Analizi ve Tasarımı",
                Kredi = 3,
                Gun = "Çarşamba",
                Saat = "09:00 - 11:00",
                OnKosulKodu = "",
                HocaAdi = "Dr. Öğr. Üyesi Serra Koç",
                Konular = ["Gereksinim analizi", "İş süreç modelleme", "Sistem mimarisi ve diyagramlar"],
                MaksimumKontenjan = 20,
                KayitliOgrenciSayisi = 20
            },
            new Ders
            {
                DersKodu = "YBS209",
                DersAdi = "Web Programlama",
                Kredi = 4,
                Gun = "Perşembe",
                Saat = "14:00 - 16:00",
                OnKosulKodu = "YBS201",
                HocaAdi = "Öğr. Gör. Neva Özaltun",
                Konular = ["Sayfa yapısı ve stil düzeni", "İstemci-sunucu akışı", "Dinamik web sayfaları"],
                MaksimumKontenjan = 30,
                KayitliOgrenciSayisi = 28
            },
            new Ders
            {
                DersKodu = "YBS211",
                DersAdi = "Mobil Uygulama Geliştirme",
                Kredi = 3,
                Gun = "Cuma",
                Saat = "10:00 - 12:00",
                OnKosulKodu = "YBS209",
                HocaAdi = "Dr. Öğr. Üyesi Muhammed Talha",
                Konular = ["Mobil ekran yerleşimi", "Sayfa geçişleri ve durum yönetimi", "Yerel veri saklama"],
                MaksimumKontenjan = 25,
                KayitliOgrenciSayisi = 15
            },
            new Ders
            {
                DersKodu = "YBS213",
                DersAdi = "Yapay Zeka ve Makine Öğrenmesi",
                Kredi = 4,
                Gun = "Cuma",
                Saat = "13:00 - 15:00",
                OnKosulKodu = "YBS205",
                HocaAdi = "Dr. Öğr. Üyesi Barış Elmalı",
                Konular = ["Denetimli ve denetimsiz öğrenme", "Temel modeller", "Eğitim ve değerlendirme"],
                MaksimumKontenjan = 20,
                KayitliOgrenciSayisi = 10
            },
            new Ders
            {
                DersKodu = "YBS215",
                DersAdi = "Siber Güvenlik Temelleri",
                Kredi = 3,
                Gun = "Perşembe",
                Saat = "09:00 - 11:00",
                OnKosulKodu = "",
                HocaAdi = "Öğr. Gör. Emirhan Alper Yılmaz",
                Konular = ["Temel güvenlik ilkeleri", "Yaygın saldırı türleri", "Kimlik doğrulama ve savunma"],
                MaksimumKontenjan = 30,
                KayitliOgrenciSayisi = 22
            }
        ]);

        SqlDepo.VerileriYukleVeSenkronizeEt();
    }
}