namespace DersKayitSistemi.Models;

public class Ders
{
    public string DersKodu { get; set; } = string.Empty;
    public string DersAdi { get; set; } = string.Empty;
    public int Kredi { get; set; }
    public string Gun { get; set; } = string.Empty;
    public string Saat { get; set; } = string.Empty;
    public string OnKosulKodu { get; set; } = string.Empty;
    public string HocaAdi { get; set; } = string.Empty;
    public List<string> Konular { get; set; } = [];

    public int MaksimumKontenjan { get; set; }
    public int KayitliOgrenciSayisi { get; set; }
    public int DanismanArtisMiktari { get; set; }

    public int KalanKontenjan => MaksimumKontenjan - KayitliOgrenciSayisi;
    public string KontenjanMetni => $"{KayitliOgrenciSayisi} / {MaksimumKontenjan}";
    public string OnKosulMetni => string.IsNullOrWhiteSpace(OnKosulKodu) ? "Yok" : OnKosulKodu;
    public string ProgramMetni => $"{Gun} - {Saat}";
}
