using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using DersKayitSistemi.Models;
using DersKayitSistemi.Servisler;

namespace DersKayitSistemi;

public partial class OgrenciPaneli : Window
{
    private readonly List<(CheckBox Kutusu, Ders DersBilgisi)> _secimKutulari = [];

    public OgrenciPaneli()
    {
        InitializeComponent();
        BilgileriYukle();
        DersSecimListesiniOlustur();
        MufredatListesiniOlustur();
        ProgramListesiniOlustur();
        DanismanBilgileriniDoldur();
    }

    private void BilgileriYukle()
    {
        Ogrenci? ogrenci = VeriDeposu.AktifOgrenci;
        if (ogrenci is null) return;

        OgrenciBaslikText.Text = $"Hoş geldiniz, {ogrenci.AdSoyad}";
        OgrenciAltBilgiText.Text = $"Öğrenci No (TC): {ogrenci.OgrenciNo}  |  Kullanıcı: {ogrenci.KullaniciAdi}";
    }

    private void DurumGoster(string mesaj, bool basarili)
    {
        OgrenciDurumText.Text = mesaj;
        OgrenciDurumText.Foreground = basarili
            ? new SolidColorBrush(Color.Parse("#047857"))
            : new SolidColorBrush(Color.Parse("#B91C1C"));
    }

    private void SekmeTemizle()
    {
        DersSecimPanel.IsVisible = false;
        MufredatPanel.IsVisible = false;
        ProgramPanel.IsVisible = false;
        DanismanBilgiPanel.IsVisible = false;

        SekmeDersSecimBtn.Background = Brushes.Transparent;
        SekmeDersSecimBtn.Foreground = new SolidColorBrush(Color.Parse("#374151"));

        SekmeMufredatBtn.Background = Brushes.Transparent;
        SekmeMufredatBtn.Foreground = new SolidColorBrush(Color.Parse("#374151"));

        SekmeProgramBtn.Background = Brushes.Transparent;
        SekmeProgramBtn.Foreground = new SolidColorBrush(Color.Parse("#374151"));

        SekmeDanismanBtn.Background = Brushes.Transparent;
        SekmeDanismanBtn.Foreground = new SolidColorBrush(Color.Parse("#374151"));
    }

    private void AktifSekmeYap(Button aktifButon)
    {
        aktifButon.Background = new SolidColorBrush(Color.Parse("#EFF6FF"));
        aktifButon.Foreground = new SolidColorBrush(Color.Parse("#1D4ED8"));
    }

    private void SekmeDersSecimBtn_Click(object? sender, RoutedEventArgs e)
    {
        SekmeTemizle();
        DersSecimPanel.IsVisible = true;
        AktifSekmeYap(SekmeDersSecimBtn);
    }

    private void SekmeMufredatBtn_Click(object? sender, RoutedEventArgs e)
    {
        SekmeTemizle();
        MufredatListesiniOlustur();
        MufredatPanel.IsVisible = true;
        AktifSekmeYap(SekmeMufredatBtn);
    }

    private void SekmeProgramBtn_Click(object? sender, RoutedEventArgs e)
    {
        SekmeTemizle();
        ProgramListesiniOlustur();
        ProgramPanel.IsVisible = true;
        AktifSekmeYap(SekmeProgramBtn);
    }

    private void SekmeDanismanBtn_Click(object? sender, RoutedEventArgs e)
    {
        SekmeTemizle();
        DanismanBilgileriniDoldur();
        DanismanBilgiPanel.IsVisible = true;
        AktifSekmeYap(SekmeDanismanBtn);
    }

    private void DersSecimListesiniOlustur()
    {
        DersSecimListesiPanel.Children.Clear();
        _secimKutulari.Clear();

        foreach (Ders ders in VeriDeposu.Dersler)
        {
            Border kart = new()
            {
                Background = new SolidColorBrush(Color.Parse("#F9FAFB")),
                CornerRadius = new Avalonia.CornerRadius(8),
                Padding = new Avalonia.Thickness(12),
                BorderBrush = new SolidColorBrush(Color.Parse("#E5E7EB")),
                BorderThickness = new Avalonia.Thickness(1)
            };

            CheckBox cb = new()
            {
                Content = $"{ders.DersKodu} — {ders.DersAdi} ({ders.Kredi} Kredi) | {ders.ProgramMetni} | Ön Koşul: {ders.OnKosulMetni} | Kontenjan: {ders.KontenjanMetni}",
                Foreground = new SolidColorBrush(Color.Parse("#111827")),
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
            };

            kart.Child = cb;
            DersSecimListesiPanel.Children.Add(kart);
            _secimKutulari.Add((cb, ders));
        }
    }

    private void DersleriKaydetBtn_Click(object? sender, RoutedEventArgs e)
    {
        Ogrenci? ogrenci = VeriDeposu.AktifOgrenci;
        if (ogrenci is null) return;

        List<Ders> secilenler = _secimKutulari
            .Where(x => x.Kutusu.IsChecked == true)
            .Select(x => x.DersBilgisi)
            .ToList();

        var sonuc = KayitServisi.DersSecimleriniKaydet(ogrenci, secilenler);
        DurumGoster(sonuc.Mesaj, sonuc.Basarili);

        if (sonuc.Basarili)
        {
            ProgramListesiniOlustur();
            MufredatListesiniOlustur();
        }
    }

 private void MufredatListesiniOlustur()
{
    MufredatListesiPanel.Children.Clear();

    foreach (Ders ders in VeriDeposu.Dersler)
    {
        Border kart = new()
        {
            Background = new SolidColorBrush(Color.Parse("#F9FAFB")),
            CornerRadius = new Avalonia.CornerRadius(8),
            Padding = new Avalonia.Thickness(12),
            BorderBrush = new SolidColorBrush(Color.Parse("#E5E7EB")),
            BorderThickness = new Avalonia.Thickness(1)
        };

        string konularMetni = ders.Konular is { Count: > 0 }
            ? string.Join(", ", ders.Konular)
            : "Genel ders konuları";

        string hocaMetni = string.IsNullOrWhiteSpace(ders.HocaAdi)
            ? "Belirtilmemiş"
            : ders.HocaAdi;

        string onKosulMetni = string.IsNullOrWhiteSpace(ders.OnKosulKodu)
            ? "Yok"
            : ders.OnKosulKodu;

        kart.Child = new TextBlock
        {
            Text = $"{ders.DersKodu} — {ders.DersAdi} | Kredi: {ders.Kredi} | Ön Koşul: {onKosulMetni} | Hoca: {hocaMetni} | Konular: {konularMetni}",
            Foreground = new SolidColorBrush(Color.Parse("#111827")),
            TextWrapping = TextWrapping.Wrap
        };

        MufredatListesiPanel.Children.Add(kart);
    }

    }

    private void ProgramListesiniOlustur()
    {
        ProgramListesiPanel.Children.Clear();
        Ogrenci? ogrenci = VeriDeposu.AktifOgrenci;
        if (ogrenci is null) return;

        string[] gunSirasi = ["Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma", "Cumartesi", "Pazar"];

        List<DersKayitTalebi> talepler = VeriDeposu.KayitTalepleri
            .Where(t => t.Ogrenci.TcKimlikNo == ogrenci.TcKimlikNo)
            .OrderBy(t =>
            {
                int index = Array.IndexOf(gunSirasi, t.SecilenDers.Gun);
                return index < 0 ? 99 : index;
            })
            .ThenBy(t => t.SecilenDers.Saat)
            .ToList();

        if (talepler.Count == 0)
        {
            ProgramListesiPanel.Children.Add(new TextBlock
            {
                Text = "Henüz kayıtlı veya onay bekleyen dersiniz bulunmuyor.",
                Foreground = new SolidColorBrush(Color.Parse("#6B7280"))
            });
            return;
        }

        foreach (DersKayitTalebi talep in talepler)
        {
            Border kart = new()
            {
                Background = new SolidColorBrush(Color.Parse("#F9FAFB")),
                CornerRadius = new Avalonia.CornerRadius(8),
                Padding = new Avalonia.Thickness(12),
                BorderBrush = new SolidColorBrush(Color.Parse("#E5E7EB")),
                BorderThickness = new Avalonia.Thickness(1)
            };

            kart.Child = new TextBlock
            {
                Text = $"[{talep.SecilenDers.Gun} | {talep.SecilenDers.Saat}]  {talep.SecilenDers.DersKodu} — {talep.SecilenDers.DersAdi} ({talep.SecilenDers.Kredi} Kredi)  •  Durum: {talep.Durum}",
                FontWeight = FontWeight.SemiBold,
                Foreground = new SolidColorBrush(Color.Parse("#111827")),
                TextWrapping = TextWrapping.Wrap
            };

            ProgramListesiPanel.Children.Add(kart);
        }
    }

    private void DanismanBilgileriniDoldur()
    {
        Danisman? danisman = VeriDeposu.Danismanlar.FirstOrDefault();
        if (danisman is null) return;

        DanismanAdText.Text = $"Danışman = {danisman.AdSoyad}";
        DanismanBolumText.Text = $"Bölüm ={danisman.Bolum}";
        DanismanEpostaText.Text = $"E-posta = {danisman.Eposta}";
        DanismanOfisText.Text = $"Ofis = {danisman.Ofis}";

        if (DanismanOfisText.Parent is Panel kapsayiciPanel)
        {
            const string etiketAdi = "DanismanSosyalMedyaText";
            TextBlock? mevcutSosyalBlock = kapsayiciPanel.Children
                .OfType<TextBlock>()
                .FirstOrDefault(tb => tb.Name == etiketAdi);

            if (!string.IsNullOrWhiteSpace(danisman.SosyalMedya))
            {
                if (mevcutSosyalBlock is null)
                {
                    mevcutSosyalBlock = new TextBlock
                    {
                        Name = etiketAdi,
                        Foreground = DanismanOfisText.Foreground,
                        FontSize = DanismanOfisText.FontSize,
                        TextWrapping = TextWrapping.Wrap
                    };

                    int ofisIndex = kapsayiciPanel.Children.IndexOf(DanismanOfisText);
                    if (ofisIndex >= 0 && ofisIndex + 1 <= kapsayiciPanel.Children.Count)
                    {
                        kapsayiciPanel.Children.Insert(ofisIndex + 1, mevcutSosyalBlock);
                    }
                    else
                    {
                        kapsayiciPanel.Children.Add(mevcutSosyalBlock);
                    }
                }

                mevcutSosyalBlock.Text = $"Sosyal Medya = {danisman.SosyalMedya}";
            }
            else if (mevcutSosyalBlock is not null)
            {
                kapsayiciPanel.Children.Remove(mevcutSosyalBlock);
            }
        }
    }

    private void CikisYapBtn_Click(object? sender, RoutedEventArgs e)
    {
        VeriDeposu.AktifOgrenci = null;
        new MainWindow().Show();
        Close();
    }
}