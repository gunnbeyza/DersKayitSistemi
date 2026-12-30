using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using DersKayitSistemi.Models;
using DersKayitSistemi.Servisler;

namespace DersKayitSistemi;

public partial class DanismanPaneli : Window
{
    private readonly List<DersKayitTalebi> _bekleyenSilmeler = [];
    private readonly HashSet<DersKayitTalebi> _degisenTalepler = [];
    private readonly HashSet<Ders> _degisenDersler = [];
    private Ogrenci? _seciliOgrenci;

    public DanismanPaneli()
    {
        InitializeComponent();
        DurumFiltreCombo.SelectedIndex = 0;
        DanismanBilgisiniYukle();
        OgrencileriListele();
        TalepleriListele();
        KontenjanlariListele();
        SeciliOgrenciDersleriniListele();
        SayfaGoster("panel");
    }

    private void SayfaGoster(string sayfa)
    {
        AnaPanelGrid.IsVisible = sayfa == "panel";
        OgrenciEkleSayfasi.IsVisible = sayfa == "ogrenci";
        YeniDersEkleSayfasi.IsVisible = sayfa == "ders";

        SekmeButonStiliAyarla(AnaPanelBtn, sayfa == "panel");
        SekmeButonStiliAyarla(OgrenciEkleSayfaBtn, sayfa == "ogrenci");
        SekmeButonStiliAyarla(YeniDersEkleSayfaBtn, sayfa == "ders");
    }

    private static void SekmeButonStiliAyarla(Button buton, bool aktif)
    {
        buton.Background = new SolidColorBrush(aktif ? Color.Parse("#DBEAFE") : Color.Parse("#F3F4F6"));
        buton.Foreground = new SolidColorBrush(aktif ? Color.Parse("#1D4ED8") : Color.Parse("#111827"));
        buton.FontWeight = aktif ? FontWeight.SemiBold : FontWeight.Normal;
    }

    private void AnaPanelBtn_Click(object? sender, RoutedEventArgs e) => SayfaGoster("panel");
    private void OgrenciEkleSayfaBtn_Click(object? sender, RoutedEventArgs e) => SayfaGoster("ogrenci");
    private void YeniDersEkleSayfaBtn_Click(object? sender, RoutedEventArgs e) => SayfaGoster("ders");

    private void DanismanBilgisiniYukle()
    {
        Danisman? danisman = VeriDeposu.AktifDanisman;
        if (danisman is not null)
        {
            DanismanBaslikText.Text = $"Danışman Paneli — {danisman.AdSoyad}";
            DanismanAltBilgiText.Text = $"{danisman.Bolum}  |  {danisman.Ofis}";
        }
    }

    private void DurumYaz(string mesaj, bool basarili)
    {
        DanismanDurumText.Text = mesaj;
        DanismanDurumText.Foreground = basarili
            ? new SolidColorBrush(Color.Parse("#047857"))
            : new SolidColorBrush(Color.Parse("#B91C1C"));
    }

    private void DurumFiltreCombo_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (TaleplerListesiPanel is null) return;
        TalepleriListele();
    }

    private void OgrencileriListele()
    {
        OgrenciListesiPanel.Children.Clear();

        foreach (Ogrenci ogrenci in VeriDeposu.Ogrenciler)
        {
            bool secili = _seciliOgrenci?.TcKimlikNo == ogrenci.TcKimlikNo;
            Button btn = new()
            {
                HorizontalContentAlignment = Avalonia.Layout.HorizontalAlignment.Left,
                Padding = new Avalonia.Thickness(10, 8),
                CornerRadius = new Avalonia.CornerRadius(6),
                Background = new SolidColorBrush(secili ? Color.Parse("#DBEAFE") : Color.Parse("#F9FAFB")),
                Content = $"{ogrenci.AdSoyad} ({ogrenci.OgrenciNo})"
            };

            btn.Click += (_, _) =>
            {
                _seciliOgrenci = ogrenci;
                OgrencileriListele();
                SeciliOgrenciDersleriniListele();
            };

            OgrenciListesiPanel.Children.Add(btn);
        }
    }

    private void SeciliOgrenciDersleriniListele()
    {
        SeciliOgrenciDersPanel.Children.Clear();

        if (_seciliOgrenci is null)
        {
            SeciliOgrenciBaslikText.Text = "Öğrenci Dersleri — Bir öğrenci seçin";
            return;
        }

        SeciliOgrenciBaslikText.Text = $"{_seciliOgrenci.AdSoyad} — Seçtiği Dersler";

        List<DersKayitTalebi> dersler = VeriDeposu.KayitTalepleri
            .Where(t => t.Ogrenci.TcKimlikNo == _seciliOgrenci.TcKimlikNo && !_bekleyenSilmeler.Contains(t))
            .ToList();

        if (dersler.Count == 0)
        {
            SeciliOgrenciDersPanel.Children.Add(new TextBlock
            {
                Text = "Bu öğrenciye ait kayıtlı/bekleyen ders bulunmuyor.",
                Foreground = new SolidColorBrush(Color.Parse("#6B7280"))
            });
            return;
        }

        foreach (DersKayitTalebi talep in dersler)
        {
            DockPanel satir = new() { Margin = new Avalonia.Thickness(0, 2) };

            Button silBtn = new()
            {
                Content = "Sil",
                Background = new SolidColorBrush(Color.Parse("#DC2626")),
                Foreground = Brushes.White,
                Padding = new Avalonia.Thickness(10, 4),
                CornerRadius = new Avalonia.CornerRadius(6)
            };
            DockPanel.SetDock(silBtn, Dock.Right);
            silBtn.Click += (_, _) => TaslakDersSil(talep);

            TextBlock bilgi = new()
            {
                Text = $"{talep.SecilenDers.DersKodu} — {talep.SecilenDers.DersAdi} ({talep.Durum})",
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
                TextWrapping = TextWrapping.Wrap
            };

            satir.Children.Add(silBtn);
            satir.Children.Add(bilgi);
            SeciliOgrenciDersPanel.Children.Add(satir);
        }
    }

    private void TaslakDersSil(DersKayitTalebi talep)
    {
        if (_bekleyenSilmeler.Contains(talep)) return;

        _bekleyenSilmeler.Add(talep);
        _degisenTalepler.Remove(talep);

        if (talep.Durum == "Onaylandı" && talep.SecilenDers.KayitliOgrenciSayisi > 0)
        {
            talep.SecilenDers.KayitliOgrenciSayisi -= 1;
            _degisenDersler.Add(talep.SecilenDers);
        }

        VeriDeposu.KayitTalepleri.Remove(talep);
        DurumYaz($"{talep.SecilenDers.DersKodu} silinmek üzere işaretlendi. Kalıcı olması için alttaki Kaydet butonuna basın.", true);

        SeciliOgrenciDersleriniListele();
        TalepleriListele();
        KontenjanlariListele();
    }

    private void TalepleriListele()
    {
        TaleplerListesiPanel.Children.Clear();

        string seciliFiltre = (DurumFiltreCombo.SelectedItem as ComboBoxItem)?.Content?.ToString()?.Trim() ?? "Tümü";
        if (string.IsNullOrEmpty(seciliFiltre))
            seciliFiltre = "Tümü";

        List<DersKayitTalebi> liste = seciliFiltre == "Tümü"
            ? VeriDeposu.KayitTalepleri.ToList()
            : VeriDeposu.KayitTalepleri
                .Where(t => string.Equals(t.Durum?.Trim(), seciliFiltre, StringComparison.OrdinalIgnoreCase))
                .ToList();

        if (liste.Count == 0)
        {
            TaleplerListesiPanel.Children.Add(new TextBlock
            {
                Text = "Gösterilecek talep bulunmuyor.",
                Foreground = new SolidColorBrush(Color.Parse("#6B7280"))
            });
            return;
        }

        foreach (DersKayitTalebi talep in liste)
        {
            Border kart = new()
            {
                Background = new SolidColorBrush(Color.Parse("#F9FAFB")),
                CornerRadius = new Avalonia.CornerRadius(8),
                Padding = new Avalonia.Thickness(12),
                BorderBrush = new SolidColorBrush(Color.Parse("#E5E7EB")),
                BorderThickness = new Avalonia.Thickness(1)
            };

            DockPanel satir = new();
            StackPanel butonGrubu = new() { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 8 };
            DockPanel.SetDock(butonGrubu, Dock.Right);

            Button onaylaBtn = new()
            {
                Content = "Onayla",
                Background = new SolidColorBrush(Color.Parse("#16A34A")),
                Foreground = Brushes.White,
                IsEnabled = talep.Durum == "Onay Bekliyor"
            };
            onaylaBtn.Click += (_, _) => TalepOnayla(talep);

            Button reddetBtn = new()
            {
                Content = "Reddet",
                Background = new SolidColorBrush(Color.Parse("#DC2626")),
                Foreground = Brushes.White,
                IsEnabled = talep.Durum == "Onay Bekliyor"
            };
            reddetBtn.Click += (_, _) => TalepReddet(talep);

            butonGrubu.Children.Add(onaylaBtn);
            butonGrubu.Children.Add(reddetBtn);

            TextBlock bilgi = new()
            {
                Text = $"{talep.Ogrenci.AdSoyad} — {talep.SecilenDers.DersKodu} {talep.SecilenDers.DersAdi} | Durum: {talep.Durum}",
                TextWrapping = TextWrapping.Wrap
            };

            satir.Children.Add(butonGrubu);
            satir.Children.Add(bilgi);
            kart.Child = satir;
            TaleplerListesiPanel.Children.Add(kart);
        }
    }

    private void TalepOnayla(DersKayitTalebi talep)
    {
        if (talep.Durum != "Onay Bekliyor") return;
        if (talep.SecilenDers.KalanKontenjan <= 0)
        {
            DurumYaz($"{talep.SecilenDers.DersKodu} dersinin kontenjanı dolu!", false);
            return;
        }

        talep.SecilenDers.KayitliOgrenciSayisi += 1;
        talep.Durum = "Onaylandı";
        _degisenTalepler.Add(talep);
        _degisenDersler.Add(talep.SecilenDers);

        DurumYaz($"{talep.SecilenDers.DersKodu} onaylandı (Kaydet ile veritabanına yazın).", true);
        TalepleriListele();
        KontenjanlariListele();
        SeciliOgrenciDersleriniListele();
    }

    private void TalepReddet(DersKayitTalebi talep)
    {
        if (talep.Durum != "Onay Bekliyor") return;

        talep.Durum = "Reddedildi";
        _degisenTalepler.Add(talep);

        DurumYaz($"{talep.SecilenDers.DersKodu} reddedildi (Kaydet ile veritabanına yazın).", true);
        TalepleriListele();
        SeciliOgrenciDersleriniListele();
    }

    private void KontenjanlariListele()
    {
        KontenjanListesiPanel.Children.Clear();

        foreach (Ders ders in VeriDeposu.Dersler)
        {
            DockPanel satir = new() { Margin = new Avalonia.Thickness(0, 2) };
            Button artirBtn = new()
            {
                Content = "+1 Artır",
                IsEnabled = ders.DanismanArtisMiktari < KayitServisi.MaksimumDanismanArtisHakki
            };
            DockPanel.SetDock(artirBtn, Dock.Right);
            artirBtn.Click += (_, _) =>
            {
                if (ders.DanismanArtisMiktari >= KayitServisi.MaksimumDanismanArtisHakki) return;
                ders.MaksimumKontenjan += 1;
                ders.DanismanArtisMiktari += 1;
                _degisenDersler.Add(ders);
                KontenjanlariListele();
                DurumYaz($"{ders.DersKodu} kontenjanı taslakta artırıldı. Kaydet ile işleyin.", true);
            };

            satir.Children.Add(artirBtn);
            satir.Children.Add(new TextBlock
            {
                Text = $"{ders.DersKodu} — {ders.DersAdi} ({ders.KontenjanMetni})",
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
                TextWrapping = TextWrapping.Wrap
            });
            KontenjanListesiPanel.Children.Add(satir);
        }
    }

    private void OgrenciEkleBtn_Click(object? sender, RoutedEventArgs e)
    {
        Ogrenci yeni = new()
        {
            AdSoyad = YeniOgrenciAdBox.Text?.Trim() ?? "",
            TcKimlikNo = YeniOgrenciTcBox.Text?.Trim() ?? "",
            KullaniciAdi = YeniOgrenciKullaniciBox.Text?.Trim() ?? "",
            Sifre = YeniOgrenciSifreBox.Text?.Trim() ?? "",
            DanismanAdi = VeriDeposu.AktifDanisman?.AdSoyad ?? "Danışman"
        };

        var sonuc = KayitServisi.OgrenciEkle(yeni);
        DurumYaz(sonuc.Mesaj, sonuc.Basarili);

        if (sonuc.Basarili)
        {
            YeniOgrenciAdBox.Text = YeniOgrenciTcBox.Text = YeniOgrenciKullaniciBox.Text = YeniOgrenciSifreBox.Text = "";
            OgrencileriListele();
            SayfaGoster("panel");
        }
    }

    private void DersEkleBtn_Click(object? sender, RoutedEventArgs e)
    {
        if (!int.TryParse(YeniDersKrediBox.Text, out int kredi) ||
            !int.TryParse(YeniDersKontenjanBox.Text, out int kontenjan))
        {
            DurumYaz("Kredi ve kontenjan sayısal olmalıdır.", false);
            return;
        }

        Ders yeniDers = new()
        {
            DersKodu = YeniDersKodBox.Text?.Trim().ToUpperInvariant() ?? "",
            DersAdi = YeniDersAdBox.Text?.Trim() ?? "",
            Kredi = kredi,
            Gun = YeniDersGunBox.Text?.Trim() ?? "Pazartesi",
            Saat = YeniDersSaatBox.Text?.Trim() ?? "09:00 - 11:00",
            OnKosulKodu = YeniDersOnKosulBox.Text?.Trim().ToUpperInvariant() ?? "",
            HocaAdi = YeniDersHocaBox.Text?.Trim() ?? "",
            MaksimumKontenjan = kontenjan
        };

        var sonuc = KayitServisi.DersEkle(yeniDers);
        DurumYaz(sonuc.Mesaj, sonuc.Basarili);

        if (sonuc.Basarili)
        {
            YeniDersKodBox.Text = YeniDersAdBox.Text = YeniDersKrediBox.Text =
                YeniDersGunBox.Text = YeniDersSaatBox.Text = YeniDersOnKosulBox.Text =
                YeniDersHocaBox.Text = YeniDersKontenjanBox.Text = "";
            KontenjanlariListele();
            SayfaGoster("panel");
        }
    }

    private void TumDegisiklikleriKaydetBtn_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            SqlDepo.DanismanDegisiklikleriniKaydet(_bekleyenSilmeler, _degisenTalepler, _degisenDersler);
            _bekleyenSilmeler.Clear();
            _degisenTalepler.Clear();
            _degisenDersler.Clear();

            SqlDepo.VerileriYukleVeSenkronizeEt();
            OgrencileriListele();
            TalepleriListele();
            KontenjanlariListele();
            SeciliOgrenciDersleriniListele();
            DurumYaz("Tüm değişiklikler veritabanına başarıyla kaydedildi.", true);
        }
        catch (Exception ex)
        {
            DurumYaz($"Kaydetme başarısız (işlem geri alındı): {ex.Message}", false);
        }
    }

    private void CikisYapBtn_Click(object? sender, RoutedEventArgs e)
    {
        VeriDeposu.AktifDanisman = null;
        new MainWindow().Show();
        Close();
    }
}