using DersKayitSistemi.Models;
using Microsoft.Data.SqlClient;

namespace DersKayitSistemi.Servisler;

public static class SqlDepo
{
    public const string ConnectionString =
        "Server=localhost,1433;Database=DersKayitDB;User Id=sa;Password=Parolan123!;TrustServerCertificate=True;Encrypt=False;";

    public static (bool Basarili, string Mesaj) VerileriYukleVeSenkronizeEt()
    {
        try
        {
            DersleriSenkronizeEtVeYukle();
            OgrencileriSenkronizeEtVeYukle();
            TalepleriYukle();
            return (true, "Veriler veritabanından yüklendi.");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"SQL yükleme hatası: {ex.Message}");
            return (false, $"Veritabanı bağlantı/yükleme hatası: {ex.Message}");
        }
    }

    private static void DersleriSenkronizeEtVeYukle()
    {
        using SqlConnection conn = new(ConnectionString);
        conn.Open();

        foreach (Ders varsayilanDers in VeriDeposu.Dersler)
        {
            const string mergeSql = """
                IF NOT EXISTS (SELECT 1 FROM Dersler WHERE DersKodu = @DersKodu)
                BEGIN
                    INSERT INTO Dersler
                        (DersKodu, DersAdi, Kredi, Gun, Saat, OnKosulKodu, ToplamKontenjan, KayitliOgrenciSayisi, DanismanArtisMiktari, HocaAdi, Konular)
                    VALUES
                        (@DersKodu, @DersAdi, @Kredi, @Gun, @Saat, @OnKosulKodu, @ToplamKontenjan, @KayitliOgrenciSayisi, @DanismanArtisMiktari, @HocaAdi, @Konular);
                END
                ELSE
                BEGIN
                    UPDATE Dersler
                    SET HocaAdi = CASE WHEN HocaAdi IS NULL OR LTRIM(RTRIM(HocaAdi)) = '' THEN @HocaAdi ELSE HocaAdi END,
                        Konular = CASE WHEN Konular IS NULL OR LTRIM(RTRIM(Konular)) = '' THEN @Konular ELSE Konular END,
                        OnKosulKodu = @OnKosulKodu
                    WHERE DersKodu = @DersKodu;
                END
                """;

            using SqlCommand cmd = new(mergeSql, conn);
            cmd.Parameters.AddWithValue("@DersKodu", varsayilanDers.DersKodu);
            cmd.Parameters.AddWithValue("@DersAdi", varsayilanDers.DersAdi);
            cmd.Parameters.AddWithValue("@Kredi", varsayilanDers.Kredi);
            cmd.Parameters.AddWithValue("@Gun", varsayilanDers.Gun);
            cmd.Parameters.AddWithValue("@Saat", varsayilanDers.Saat);
            cmd.Parameters.AddWithValue("@OnKosulKodu", (object?)varsayilanDers.OnKosulKodu ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ToplamKontenjan", varsayilanDers.MaksimumKontenjan);
            cmd.Parameters.AddWithValue("@KayitliOgrenciSayisi", varsayilanDers.KayitliOgrenciSayisi);
            cmd.Parameters.AddWithValue("@DanismanArtisMiktari", varsayilanDers.DanismanArtisMiktari);
            cmd.Parameters.AddWithValue("@HocaAdi", varsayilanDers.HocaAdi ?? string.Empty);
            cmd.Parameters.AddWithValue("@Konular", string.Join("|", varsayilanDers.Konular));
            cmd.ExecuteNonQuery();
        }

        const string selectSql = """
            SELECT DersKodu, DersAdi, Kredi, Gun, Saat, OnKosulKodu, ToplamKontenjan, KayitliOgrenciSayisi, DanismanArtisMiktari, HocaAdi, Konular
            FROM Dersler
            ORDER BY DersKodu;
            """;

        using SqlCommand selectCmd = new(selectSql, conn);
        using SqlDataReader reader = selectCmd.ExecuteReader();

        VeriDeposu.Dersler.Clear();
        while (reader.Read())
        {
            string hocaAdi = reader.FieldCount > 9 && !reader.IsDBNull(9) ? reader.GetString(9) : string.Empty;
            string konularRaw = reader.FieldCount > 10 && !reader.IsDBNull(10) ? reader.GetString(10) : string.Empty;
            List<string> konular = konularRaw
                .Split(['|', ','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();

            VeriDeposu.Dersler.Add(new Ders
            {
                DersKodu = reader.GetString(0),
                DersAdi = reader.GetString(1),
                Kredi = reader.GetInt32(2),
                Gun = reader.GetString(3),
                Saat = reader.GetString(4),
                OnKosulKodu = reader.IsDBNull(5) ? "" : reader.GetString(5),
                MaksimumKontenjan = reader.GetInt32(6),
                KayitliOgrenciSayisi = reader.GetInt32(7),
                DanismanArtisMiktari = reader.GetInt32(8),
                HocaAdi = hocaAdi,
                Konular = konular
            });
        }
    }

    private static void OgrencileriSenkronizeEtVeYukle()
    {
        using SqlConnection conn = new(ConnectionString);
        conn.Open();

        foreach (Ogrenci varsayilanOgrenci in VeriDeposu.Ogrenciler)
        {
            OgrenciKaydetInternal(conn, null, varsayilanOgrenci);
        }

        const string selectSql = """
            SELECT KullaniciAdi, Sifre, AdSoyad, TcKimlikNo, DanismanAdi, TamamlananDersler
            FROM Ogrenciler
            ORDER BY Id;
            """;

        using SqlCommand selectCmd = new(selectSql, conn);
        using SqlDataReader reader = selectCmd.ExecuteReader();

        VeriDeposu.Ogrenciler.Clear();
        while (reader.Read())
        {
            string tamamlananRaw = reader.IsDBNull(5) ? "" : reader.GetString(5);
            List<string> tamamlananListe = tamamlananRaw
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();

            VeriDeposu.Ogrenciler.Add(new Ogrenci
            {
                KullaniciAdi = reader.GetString(0),
                Sifre = reader.GetString(1),
                AdSoyad = reader.GetString(2),
                TcKimlikNo = reader.GetString(3),
                DanismanAdi = reader.GetString(4),
                TamamlananDersKodlari = tamamlananListe
            });
        }
    }

    private static void TalepleriYukle()
    {
        using SqlConnection conn = new(ConnectionString);
        conn.Open();

        const string selectSql = """
            SELECT Id, OgrenciTc, DersKodu, Durum
            FROM KayitTalepleri
            ORDER BY Id;
            """;

        using SqlCommand cmd = new(selectSql, conn);
        using SqlDataReader reader = cmd.ExecuteReader();

        VeriDeposu.KayitTalepleri.Clear();
        while (reader.Read())
        {
            int id = reader.GetInt32(0);
            string tc = reader.GetString(1);
            string dersKodu = reader.GetString(2);
            string durum = reader.GetString(3);

            Ogrenci? ogrenci = VeriDeposu.Ogrenciler.FirstOrDefault(o => o.TcKimlikNo == tc);
            Ders? ders = VeriDeposu.Dersler.FirstOrDefault(d => d.DersKodu == dersKodu);

            if (ogrenci is not null && ders is not null)
            {
                VeriDeposu.KayitTalepleri.Add(new DersKayitTalebi
                {
                    TalepId = id,
                    Ogrenci = ogrenci,
                    SecilenDers = ders,
                    Durum = durum
                });
            }
        }
    }

    private static void OgrenciKaydetInternal(SqlConnection conn, SqlTransaction? tx, Ogrenci ogrenci)
    {
        const string sql = """
            IF NOT EXISTS (SELECT 1 FROM Ogrenciler WHERE KullaniciAdi = @KullaniciAdi OR TcKimlikNo = @TcKimlikNo)
            BEGIN
                INSERT INTO Ogrenciler
                    (KullaniciAdi, Sifre, AdSoyad, TcKimlikNo, DanismanAdi, TamamlananDersler)
                VALUES
                    (@KullaniciAdi, @Sifre, @AdSoyad, @TcKimlikNo, @DanismanAdi, @TamamlananDersler);
            END
            """;

        using SqlCommand cmd = new(sql, conn, tx);
        cmd.Parameters.AddWithValue("@KullaniciAdi", ogrenci.KullaniciAdi);
        cmd.Parameters.AddWithValue("@Sifre", ogrenci.Sifre);
        cmd.Parameters.AddWithValue("@AdSoyad", ogrenci.AdSoyad);
        cmd.Parameters.AddWithValue("@TcKimlikNo", ogrenci.TcKimlikNo);
        cmd.Parameters.AddWithValue("@DanismanAdi", ogrenci.DanismanAdi);
        cmd.Parameters.AddWithValue("@TamamlananDersler", string.Join(",", ogrenci.TamamlananDersKodlari));
        cmd.ExecuteNonQuery();
    }

    public static bool OgrenciKaydet(Ogrenci ogrenci)
    {
        using SqlConnection conn = new(ConnectionString);
        conn.Open();

        const string checkSql = "SELECT COUNT(1) FROM Ogrenciler WHERE KullaniciAdi = @KullaniciAdi OR TcKimlikNo = @TcKimlikNo;";
        using SqlCommand checkCmd = new(checkSql, conn);
        checkCmd.Parameters.AddWithValue("@KullaniciAdi", ogrenci.KullaniciAdi);
        checkCmd.Parameters.AddWithValue("@TcKimlikNo", ogrenci.TcKimlikNo);
        if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
            return false;

        OgrenciKaydetInternal(conn, null, ogrenci);
        return true;
    }

    public static bool DersEkle(Ders ders)
    {
        using SqlConnection conn = new(ConnectionString);
        conn.Open();

        const string checkSql = "SELECT COUNT(1) FROM Dersler WHERE DersKodu = @DersKodu;";
        using SqlCommand checkCmd = new(checkSql, conn);
        checkCmd.Parameters.AddWithValue("@DersKodu", ders.DersKodu);
        if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
            return false;

        const string sql = """
            INSERT INTO Dersler
                (DersKodu, DersAdi, Kredi, Gun, Saat, OnKosulKodu, ToplamKontenjan, KayitliOgrenciSayisi, DanismanArtisMiktari, HocaAdi, Konular)
            VALUES
                (@DersKodu, @DersAdi, @Kredi, @Gun, @Saat, @OnKosulKodu, @ToplamKontenjan, @KayitliOgrenciSayisi, @DanismanArtisMiktari, @HocaAdi, @Konular);
            """;

        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@DersKodu", ders.DersKodu);
        cmd.Parameters.AddWithValue("@DersAdi", ders.DersAdi);
        cmd.Parameters.AddWithValue("@Kredi", ders.Kredi);
        cmd.Parameters.AddWithValue("@Gun", ders.Gun);
        cmd.Parameters.AddWithValue("@Saat", ders.Saat);
        cmd.Parameters.AddWithValue("@OnKosulKodu", string.IsNullOrWhiteSpace(ders.OnKosulKodu) ? DBNull.Value : ders.OnKosulKodu);
        cmd.Parameters.AddWithValue("@ToplamKontenjan", ders.MaksimumKontenjan);
        cmd.Parameters.AddWithValue("@KayitliOgrenciSayisi", ders.KayitliOgrenciSayisi);
        cmd.Parameters.AddWithValue("@DanismanArtisMiktari", ders.DanismanArtisMiktari);
        cmd.Parameters.AddWithValue("@HocaAdi", ders.HocaAdi ?? string.Empty);
        cmd.Parameters.AddWithValue("@Konular", string.Join("|", ders.Konular));
        cmd.ExecuteNonQuery();
        return true;
    }

    public static void TalepKaydet(DersKayitTalebi talep)
    {
        using SqlConnection conn = new(ConnectionString);
        conn.Open();

        const string sql = """
            IF NOT EXISTS (SELECT 1 FROM KayitTalepleri WHERE OgrenciTc = @OgrenciTc AND DersKodu = @DersKodu)
            BEGIN
                INSERT INTO KayitTalepleri (OgrenciTc, DersKodu, Durum)
                VALUES (@OgrenciTc, @DersKodu, @Durum);
            END
            """;

        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@OgrenciTc", talep.Ogrenci.TcKimlikNo);
        cmd.Parameters.AddWithValue("@DersKodu", talep.SecilenDers.DersKodu);
        cmd.Parameters.AddWithValue("@Durum", talep.Durum);
        cmd.ExecuteNonQuery();
    }

    public static void TalepDurumuGuncelle(DersKayitTalebi talep)
    {
        using SqlConnection conn = new(ConnectionString);
        conn.Open();

        const string sql = """
            UPDATE KayitTalepleri
            SET Durum = @Durum
            WHERE OgrenciTc = @OgrenciTc AND DersKodu = @DersKodu;
            """;

        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@Durum", talep.Durum);
        cmd.Parameters.AddWithValue("@OgrenciTc", talep.Ogrenci.TcKimlikNo);
        cmd.Parameters.AddWithValue("@DersKodu", talep.SecilenDers.DersKodu);
        cmd.ExecuteNonQuery();
    }

    public static void DersGuncelle(Ders ders)
    {
        using SqlConnection conn = new(ConnectionString);
        conn.Open();

        const string sql = """
            UPDATE Dersler
            SET ToplamKontenjan = @ToplamKontenjan,
                KayitliOgrenciSayisi = @KayitliOgrenciSayisi,
                DanismanArtisMiktari = @DanismanArtisMiktari
            WHERE DersKodu = @DersKodu;
            """;

        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@ToplamKontenjan", ders.MaksimumKontenjan);
        cmd.Parameters.AddWithValue("@KayitliOgrenciSayisi", ders.KayitliOgrenciSayisi);
        cmd.Parameters.AddWithValue("@DanismanArtisMiktari", ders.DanismanArtisMiktari);
        cmd.Parameters.AddWithValue("@DersKodu", ders.DersKodu);
        cmd.ExecuteNonQuery();
    }

    public static void DanismanDegisiklikleriniKaydet(
        IEnumerable<DersKayitTalebi> silinecekTalepler,
        IEnumerable<DersKayitTalebi> guncellenecekTalepler,
        IEnumerable<Ders> guncellenecekDersler)
    {
        using SqlConnection conn = new(ConnectionString);
        conn.Open();
        using SqlTransaction tx = conn.BeginTransaction();

        try
        {
            foreach (DersKayitTalebi talep in silinecekTalepler)
            {
                const string deleteSql = """
                    DELETE FROM KayitTalepleri
                    WHERE OgrenciTc = @OgrenciTc AND DersKodu = @DersKodu;
                    """;

                using SqlCommand delCmd = new(deleteSql, conn, tx);
                delCmd.Parameters.AddWithValue("@OgrenciTc", talep.Ogrenci.TcKimlikNo);
                delCmd.Parameters.AddWithValue("@DersKodu", talep.SecilenDers.DersKodu);
                delCmd.ExecuteNonQuery();
            }

            foreach (DersKayitTalebi talep in guncellenecekTalepler)
            {
                const string updSql = """
                    UPDATE KayitTalepleri
                    SET Durum = @Durum
                    WHERE OgrenciTc = @OgrenciTc AND DersKodu = @DersKodu;
                    """;

                using SqlCommand updCmd = new(updSql, conn, tx);
                updCmd.Parameters.AddWithValue("@Durum", talep.Durum);
                updCmd.Parameters.AddWithValue("@OgrenciTc", talep.Ogrenci.TcKimlikNo);
                updCmd.Parameters.AddWithValue("@DersKodu", talep.SecilenDers.DersKodu);
                updCmd.ExecuteNonQuery();
            }

            foreach (Ders ders in guncellenecekDersler)
            {
                const string dersSql = """
                    UPDATE Dersler
                    SET ToplamKontenjan = @ToplamKontenjan,
                        KayitliOgrenciSayisi = @KayitliOgrenciSayisi,
                        DanismanArtisMiktari = @DanismanArtisMiktari
                    WHERE DersKodu = @DersKodu;
                    """;

                using SqlCommand dersCmd = new(dersSql, conn, tx);
                dersCmd.Parameters.AddWithValue("@ToplamKontenjan", ders.MaksimumKontenjan);
                dersCmd.Parameters.AddWithValue("@KayitliOgrenciSayisi", ders.KayitliOgrenciSayisi);
                dersCmd.Parameters.AddWithValue("@DanismanArtisMiktari", ders.DanismanArtisMiktari);
                dersCmd.Parameters.AddWithValue("@DersKodu", ders.DersKodu);
                dersCmd.ExecuteNonQuery();
            }

            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }
}