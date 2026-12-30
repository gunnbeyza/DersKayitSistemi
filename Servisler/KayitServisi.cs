using DersKayitSistemi.Models;

namespace DersKayitSistemi.Servisler;

public static class KayitServisi
{
    public const int MaksimumDanismanArtisHakki = 10;

    public static (bool Basarili, string Mesaj) DersSecimleriniKaydet(Ogrenci ogrenci, IEnumerable<Ders> secilenDersler)
    {
        List<Ders> dersListesi = secilenDersler.ToList();

        if (dersListesi.Count == 0)
            return (false, "Lütfen en az bir ders seçin.");

        for (int i = 0; i < dersListesi.Count; i++)
        {
            for (int j = i + 1; j < dersListesi.Count; j++)
            {
                if (string.Equals(dersListesi[i].Gun, dersListesi[j].Gun, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(dersListesi[i].Saat, dersListesi[j].Saat, StringComparison.OrdinalIgnoreCase))
                {
                    return (false, $"Ders çakışması tespit edilmiştir: {dersListesi[i].DersKodu} ve {dersListesi[j].DersKodu} ({dersListesi[i].Gun} {dersListesi[i].Saat}).");
                }
            }
        }

        foreach (Ders ders in dersListesi)
        {
            if (!string.IsNullOrWhiteSpace(ders.OnKosulKodu) &&
                !ogrenci.TamamlananDersKodlari.Contains(ders.OnKosulKodu, StringComparer.OrdinalIgnoreCase))
            {
                return (false, $"{ders.DersKodu} ({ders.DersAdi}) dersi için ön koşul olan {ders.OnKosulKodu} dersi tamamlanmamış.");
            }

            bool zatenTalepVar = VeriDeposu.KayitTalepleri.Any(t =>
                t.Ogrenci.TcKimlikNo == ogrenci.TcKimlikNo &&
                t.SecilenDers.DersKodu == ders.DersKodu &&
                t.Durum != "Reddedildi");

            if (!zatenTalepVar && ders.KalanKontenjan <= 0)
                return (false, $"{ders.DersKodu} ({ders.DersAdi}) dersinin kontenjanı dolu.");
        }

        try
        {
            int sonrakiId = VeriDeposu.KayitTalepleri.Count == 0
                ? 1
                : VeriDeposu.KayitTalepleri.Max(t => t.TalepId) + 1;

            foreach (Ders ders in dersListesi)
            {
                DersKayitTalebi? mevcutTalep = VeriDeposu.KayitTalepleri.FirstOrDefault(t =>
                    t.Ogrenci.TcKimlikNo == ogrenci.TcKimlikNo &&
                    t.SecilenDers.DersKodu == ders.DersKodu);

                if (mevcutTalep is null)
                {
                    DersKayitTalebi yeniTalep = new()
                    {
                        TalepId = sonrakiId++,
                        Ogrenci = ogrenci,
                        SecilenDers = ders,
                        Durum = "Onay Bekliyor"
                    };

                    VeriDeposu.KayitTalepleri.Add(yeniTalep);
                    SqlDepo.TalepKaydet(yeniTalep);
                }
                else if (mevcutTalep.Durum == "Reddedildi")
                {
                    mevcutTalep.Durum = "Onay Bekliyor";
                    SqlDepo.TalepDurumuGuncelle(mevcutTalep);
                }
            }

            return (true, "Ders seçimleriniz kaydedildi ve danışman onayına gönderildi.");
        }
        catch (Exception ex)
        {
            return (false, $"Kayıt sırasında hata oluştu: {ex.Message}");
        }
    }

    public static (bool Basarili, string Mesaj) KontenjanArtir(Ders ders)
    {
        if (ders.DanismanArtisMiktari >= MaksimumDanismanArtisHakki)
            return (false, $"{ders.DersKodu} dersi için en fazla {MaksimumDanismanArtisHakki} kişilik kontenjan artışı yapılabilir.");

        try
        {
            ders.MaksimumKontenjan += 1;
            ders.DanismanArtisMiktari += 1;
            SqlDepo.DersGuncelle(ders);
            return (true, $"{ders.DersKodu} dersinin kontenjanı 1 artırıldı ({ders.DanismanArtisMiktari}/{MaksimumDanismanArtisHakki}).");
        }
        catch (Exception ex)
        {
            ders.MaksimumKontenjan -= 1;
            ders.DanismanArtisMiktari -= 1;
            return (false, $"Kontenjan güncellenemedi: {ex.Message}");
        }
    }

    public static (bool Basarili, string Mesaj) OgrenciEkle(Ogrenci ogrenci)
    {
        if (string.IsNullOrWhiteSpace(ogrenci.AdSoyad) ||
            string.IsNullOrWhiteSpace(ogrenci.TcKimlikNo) ||
            string.IsNullOrWhiteSpace(ogrenci.KullaniciAdi) ||
            string.IsNullOrWhiteSpace(ogrenci.Sifre))
            return (false, "Ad Soyad, TC/No, kullanıcı adı ve şifre zorunludur.");

        try
        {
            if (!SqlDepo.OgrenciKaydet(ogrenci))
                return (false, "Bu TC/No veya kullanıcı adı ile kayıtlı öğrenci zaten var.");

            VeriDeposu.Ogrenciler.Add(ogrenci);
            return (true, $"{ogrenci.AdSoyad} veritabanına eklendi.");
        }
        catch (Exception ex)
        {
            return (false, $"Öğrenci eklenemedi: {ex.Message}");
        }
    }

    public static (bool Basarili, string Mesaj) DersEkle(Ders ders)
    {
        if (string.IsNullOrWhiteSpace(ders.DersKodu) ||
            string.IsNullOrWhiteSpace(ders.DersAdi) ||
            ders.Kredi <= 0 ||
            ders.MaksimumKontenjan <= 0)
            return (false, "Ders kodu, ders adı, kredi ve kontenjan geçerli olmalıdır.");

        try
        {
            if (!SqlDepo.DersEkle(ders))
                return (false, $"{ders.DersKodu} kodlu ders zaten veritabanında mevcut.");

            VeriDeposu.Dersler.Add(ders);
            return (true, $"{ders.DersKodu} — {ders.DersAdi} veritabanına eklendi.");
        }
        catch (Exception ex)
        {
            return (false, $"Ders eklenemedi: {ex.Message}");
        }
    }
}