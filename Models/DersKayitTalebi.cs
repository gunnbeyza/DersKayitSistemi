namespace DersKayitSistemi.Models;

public class DersKayitTalebi
{
    public int TalepId { get; set; }
    public Ogrenci Ogrenci { get; set; } = new();
    public Ders SecilenDers { get; set; } = new();
    public string Durum { get; set; } = "Onay Bekliyor";

    public string TalepOzeti =>
        $"{Ogrenci.AdSoyad} (No: {Ogrenci.OgrenciNo}) -> {SecilenDers.DersKodu} {SecilenDers.DersAdi} [{SecilenDers.ProgramMetni}]";
}
