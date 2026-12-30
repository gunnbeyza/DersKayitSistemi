using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Interactivity;
using DersKayitSistemi.Models;
using DersKayitSistemi.Servisler;

namespace DersKayitSistemi;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void DurumYaz(string mesaj, bool basarili)
    {
        Debug.WriteLine($"[{(basarili ? "OK" : "HATA")}] {mesaj}");
    }

    // Öğrenci Giriş
    private void OgrenciGirisBtn_Click(object? sender, RoutedEventArgs e)
    {
        string kullaniciAdi = OgrenciKullaniciAdiBox.Text?.Trim() ?? string.Empty;
        string sifre = OgrenciSifreBox.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
        {
            DurumYaz("Lütfen öğrenci kullanıcı adı ve şifresini girin.", false);
            return;
        }

        Ogrenci? ogrenci = VeriDeposu.Ogrenciler.FirstOrDefault(o =>
            string.Equals(o.KullaniciAdi, kullaniciAdi, StringComparison.OrdinalIgnoreCase) &&
            o.Sifre == sifre);

        if (ogrenci is null)
        {
            DurumYaz("Öğrenci kullanıcı adı veya şifre hatalı.", false);
            return;
        }

        VeriDeposu.AktifOgrenci = ogrenci;
        DurumYaz($"Hoş geldiniz, {ogrenci.AdSoyad} (Öğrenci No: {ogrenci.OgrenciNo}).", true);

        new OgrenciPaneli().Show();
        Close();
    }

    // Kayıt Ol Panelini Aç
    private void KayitOlEkraniniAcBtn_Click(object? sender, RoutedEventArgs e)
    {
        OgrenciGirisPanel.IsVisible = false;
        OgrenciKayitPanel.IsVisible = true;
        DurumYaz("Yeni öğrenci kaydı için TC Kimlik No ve diğer bilgileri doldurun.", true);
    }

    // Giriş Ekranına Geri Dön
    private void GiriseDonBtn_Click(object? sender, RoutedEventArgs e)
    {
        OgrenciKayitPanel.IsVisible = false;
        OgrenciGirisPanel.IsVisible = true;
        DurumYaz("Öğrenci giriş ekranına dönüldü.", true);
    }

    // Yeni Öğrenci Kaydını Tamamla
    private void KayitOlTamamlaBtn_Click(object? sender, RoutedEventArgs e)
    {
        string tc = KayitTcBox.Text?.Trim() ?? string.Empty;
        string adSoyad = KayitAdSoyadBox.Text?.Trim() ?? string.Empty;
        string kullaniciAdi = KayitKullaniciAdiBox.Text?.Trim() ?? string.Empty;
        string sifre = KayitSifreBox.Text ?? string.Empty;
        string sifreTekrar = KayitSifreTekrarBox.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(tc) ||
            string.IsNullOrWhiteSpace(adSoyad) ||
            string.IsNullOrWhiteSpace(kullaniciAdi) ||
            string.IsNullOrWhiteSpace(sifre) ||
            string.IsNullOrWhiteSpace(sifreTekrar))
        {
            DurumYaz("Lütfen tüm kayıt alanlarını eksiksiz doldurun.", false);
            return;
        }

        if (tc.Length != 11 || !tc.All(char.IsDigit))
        {
            DurumYaz("TC Kimlik No (Öğrenci No) 11 haneli rakamlardan oluşmalıdır.", false);
            return;
        }

        if (sifre != sifreTekrar)
        {
            DurumYaz("Girdiğiniz şifreler birbiriyle uyuşmuyor.", false);
            return;
        }

        bool tcVarMi = VeriDeposu.Ogrenciler.Any(o => o.TcKimlikNo == tc);
        if (tcVarMi)
        {
            DurumYaz("Bu TC Kimlik Numarası ile zaten bir öğrenci kaydı bulunuyor.", false);
            return;
        }

        bool kullaniciAdiVarMi = VeriDeposu.Ogrenciler.Any(o =>
            string.Equals(o.KullaniciAdi, kullaniciAdi, StringComparison.OrdinalIgnoreCase));
        if (kullaniciAdiVarMi)
        {
            DurumYaz("Bu kullanıcı adı zaten alınmış, başka bir kullanıcı adı seçin.", false);
            return;
        }

        string varsayilanDanisman = VeriDeposu.Danismanlar.FirstOrDefault()?.AdSoyad
            ?? "Dr. Öğr. Üyesi Yusuf ";

        Ogrenci yeniOgrenci = new()
        {
            TcKimlikNo = tc,
            AdSoyad = adSoyad,
            KullaniciAdi = kullaniciAdi,
            Sifre = sifre,
            DanismanAdi = varsayilanDanisman,
            TamamlananDersKodlari = ["YBS101"]
        };

        VeriDeposu.Ogrenciler.Add(yeniOgrenci);
        SqlDepo.OgrenciKaydet(yeniOgrenci);

        KayitTcBox.Text = string.Empty;
        KayitAdSoyadBox.Text = string.Empty;
        KayitKullaniciAdiBox.Text = string.Empty;
        KayitSifreBox.Text = string.Empty;
        KayitSifreTekrarBox.Text = string.Empty;

        OgrenciKayitPanel.IsVisible = false;
        OgrenciGirisPanel.IsVisible = true;
        OgrenciKullaniciAdiBox.Text = kullaniciAdi;

        DurumYaz($"Kayıt başarılı! {adSoyad} — Öğrenci Numaranız: {yeniOgrenci.OgrenciNo}. Şimdi giriş yapabilirsiniz.", true);
    }

    // Danışman Giriş
    private void DanismanGirisBtn_Click(object? sender, RoutedEventArgs e)
    {
        string kullaniciAdi = DanismanKullaniciAdiBox.Text?.Trim() ?? string.Empty;
        string sifre = DanismanSifreBox.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
        {
            DurumYaz("Lütfen danışman kullanıcı adı ve şifresini girin.", false);
            return;
        }

        Danisman? danisman = VeriDeposu.Danismanlar.FirstOrDefault(d =>
            string.Equals(d.KullaniciAdi, kullaniciAdi, StringComparison.OrdinalIgnoreCase) &&
            d.Sifre == sifre);

        if (danisman is null)
        {
            DurumYaz("Danışman kullanıcı adı veya şifre hatalı.", false);
            return;
        }

        VeriDeposu.AktifDanisman = danisman;
        DurumYaz($"Danışman girişi başarılı: {danisman.AdSoyad}.", true);

        new DanismanPaneli().Show();
        Close();
    }
}