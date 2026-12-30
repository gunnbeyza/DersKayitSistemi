namespace DersKayitSistemi.Models;

public abstract class Kullanici
{
    public string KullaniciAdi { get; set; } = string.Empty;
    public string Sifre { get; set; } = string.Empty;
    public string AdSoyad { get; set; } = string.Empty;

    public virtual string RolBilgisiGetir() => $"Kullanıcı: {AdSoyad}";
}

public class Ogrenci : Kullanici
{
    public string TcKimlikNo { get; set; } = string.Empty;
    public string OgrenciNo => TcKimlikNo;
    public string DanismanAdi { get; set; } = "Dr. Öğr. Üyesi Ahmet Yılmaz";
    public List<string> TamamlananDersKodlari { get; set; } = [];

    public override string RolBilgisiGetir() => $"Öğrenci: {AdSoyad} (No: {OgrenciNo})";
}

public class Danisman : Kullanici
{
    public string Unvan { get; set; } = string.Empty;
    public string Bolum { get; set; } = "Yönetim Bilişim Sistemleri";
    public string Eposta { get; set; } = string.Empty;
    public string SosyalMedya { get; set; } = string.Empty;
    public string Ofis { get; set; } = string.Empty;

    public override string RolBilgisiGetir() => $"Danışman: {Unvan} {AdSoyad} ({Bolum})";
}