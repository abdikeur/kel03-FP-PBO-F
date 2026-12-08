using PecahanApp.Logika.Model;

namespace Logika.Layanan;

public class LevelBelajar
{
    public const int PoinMaksimalPerSoal = 10;
    private readonly List<SoalPecahan> _soal;

    public int Nomor { get; }
    public string Nama { get; }
    public IReadOnlyList<SoalPecahan> DaftarSoal => _soal.AsReadOnly(); 
    public int JumlahSoal => _soal.Count;
    public int SkorMaksimal => JumlahSoal * PoinMaksimalPerSoal;

    public LevelBelajar(int nomor, string nama, IEnumerable<SoalPecahan> soal)
    {
        if (nomor < 1){
            throw new ArgumentOutOfRangeException(nameof(nomor), "Nomor level mulai dari 1.");
        }
        if (string.IsNullOrWhiteSpace(nama))
            throw new ArgumentException("Nama level tidak boleh kosong.", nameof(nama));
        ArgumentNullException.ThrowIfNull(soal);

        var salinan = new List<SoalPecahan>(soal);
        if (salinan.Count == 0)
            throw new ArgumentException("Level harus punya minimal satu soal.", nameof(soal));
        if (salinan.Exists(s => s is null || s.Level != nomor))
            throw new ArgumentException($"Semua soal harus tidak kosong dan berlevel {nomor}.", nameof(soal));

        Nomor = nomor;
        Nama = nama;
        _soal = salinan;
    }
}