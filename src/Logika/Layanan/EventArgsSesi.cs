namespace Logika.Layanan;

public enum JenisUmpanBalik
{
    Info,
    Benar,
    Salah,
    Peringatan
}

public sealed class SkorBerubahEventArgs : EventArgs
{
    public int Skor { get; }
    public int Langkah { get; }

    public SkorBerubahEventArgs(int skor, int langkah)
    {
        if (skor < 0) {
            throw new ArgumentOutOfRangeException(nameof(skor));
        }
        if (langkah < 0) {
            throw new ArgumentOutOfRangeException(nameof(langkah));
        }
        Skor = skor;
        Langkah = langkah;
    }
}

public sealed class UmpanBalikEventArgs : EventArgs
{
    public string Pesan { get; }
    public JenisUmpanBalik Jenis { get; }

    public UmpanBalikEventArgs(string pesan, JenisUmpanBalik jenis)
    {
        if (string.IsNullOrWhiteSpace(pesan))
            throw new ArgumentException("Pesan tidak boleh kosong.", nameof(pesan));
        Pesan = pesan;
        Jenis = jenis;
    }
}

public sealed class LevelSelesaiEventArgs : EventArgs
{
    public int Level { get; }
    public int Skor { get; }
    public int SkorMaksimal { get; }
    public int Bintang { get; }
    public string Ringkasan { get; }

    public LevelSelesaiEventArgs(int level, int skor, int skorMaksimal, int bintang, string ringkasan)
    {
        Level = level;
        Skor = skor;
        SkorMaksimal = skorMaksimal;
        Bintang = bintang;
        Ringkasan = ringkasan;
    }
}