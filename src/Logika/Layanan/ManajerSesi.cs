using PecahanApp.Logika.Model;

namespace Logika.Layanan;

public class ManajerSesi
{
    public const int PenyebutMaksimal = 24;
    private readonly ISumberSoal _sumber;
    private readonly IPenilaiLangkah _penilai;
    private readonly IPenyimpanan _penyimpanan;
    private readonly PerekamRiwayatLatihan? _perekam;
    private LevelBelajar? _levelAktif;
    private int _indeksSoal;
    private BatangPecahan? _batangA;
    private BatangPecahan? _batangB;
    public event EventHandler<SkorBerubahEventArgs>? SkorBerubah;
    public event EventHandler<LevelSelesaiEventArgs>? LevelSelesai;
    public event EventHandler<UmpanBalikEventArgs>? UmpanBalikDiberikan;


    public ManajerSesi(ISumberSoal sumber, IPenilaiLangkah penilai, IPenyimpanan penyimpanan, PerekamRiwayatLatihan? perekam = null)
    {
        ArgumentNullException.ThrowIfNull(sumber);
        ArgumentNullException.ThrowIfNull(penilai);
        ArgumentNullException.ThrowIfNull(penyimpanan);
        _sumber = sumber;
        _penilai = penilai;
        _penyimpanan = penyimpanan;
        _perekam = perekam;
    }

    public int Skor { get; private set; }
    public int Langkah { get; private set; }
    public bool SoalSudahBenar { get; private set; }
    public BatangPecahan? BatangA => _batangA;
    public BatangPecahan? BatangB => _batangB;
    public BatangPecahan? BatangHasil { get; private set; }
    public int NomorLevel => _levelAktif?.Nomor ?? 0;
    public string NamaLevel => _levelAktif?.Nama ?? "";
    public int NomorSoal => _indeksSoal + 1;
    public int JumlahSoal => _levelAktif?.JumlahSoal ?? 0;
    public bool SoalTerakhir => JumlahSoal > 0 && _indeksSoal == JumlahSoal - 1;
    public SoalPecahan SoalAktif => LevelWajib().DaftarSoal[_indeksSoal];

    public void MulaiLevel(int nomor)
    {
        LevelBelajar? level = _sumber.Muat().FirstOrDefault(l => l.Nomor == nomor);
        if (level is null){
            throw new ArgumentOutOfRangeException(nameof(nomor), $"Level {nomor} tidak ditemukan.");
        }
        _levelAktif = level;
        _indeksSoal = 0;
        Skor = 0;
        MuatSoalAktif(resetLangkah: true);
        Catat($"Mulai level {nomor}");
        SkorBerubah?.Invoke(this, new SkorBerubahEventArgs(Skor, Langkah));
    }

    public void IrisBatang(PilihanBatang pilihan, int faktor)
    {
        if (SoalSudahBenar) {
            return;
        }
        BatangPecahan target = AmbilBatang(pilihan);

        if (target.Penyebut * faktor > PenyebutMaksimal)
        {
            Umpan(JenisUmpanBalik.Peringatan,
                $"Potongan batang {pilihan} akan menjadi terlalu kecil ({target.Penyebut * faktor} kotak). Coba tombol Gabung atau Reset Soal.");
            return;
        }

        try
        {
            string sebelum = target.ToString();
            target.Iris(faktor);
            Langkah++;
            SkorBerubah?.Invoke(this, new SkorBerubahEventArgs(Skor, Langkah));
            Umpan(JenisUmpanBalik.Info, $"Batang {pilihan} diiris x{faktor}: {sebelum} menjadi {target}. Perhatikan bahwa panjang bagian berwarna tetap sama!");
        }
        catch (PecahanTidakValidException ex)
        {
            Umpan(JenisUmpanBalik.Salah, ex.Message);
        }
    }

    public void GabungBatang(PilihanBatang pilihan, int pembagi)
    {
        if (SoalSudahBenar) return;
        BatangPecahan target = AmbilBatang(pilihan);

        try
        {
            string sebelum = target.ToString();
            target.Gabung(pembagi);
            Langkah++;
            SkorBerubah?.Invoke(this, new SkorBerubahEventArgs(Skor, Langkah));
            Umpan(JenisUmpanBalik.Info, $"Batang {pilihan} digabung :{pembagi}: {sebelum} menjadi {target}. Potongannya lebih besar, tetapi nilainya tetap sama!");
        }
        catch (PecahanTidakValidException)
        {
            Umpan(JenisUmpanBalik.Salah, $"Tidak bisa digabung tiap {pembagi} kotak! Baik pembilang ({target.Pembilang}) maupun penyebut ({target.Penyebut}) harus sama-sama habis dibagi {pembagi}.");
        }
    }

    public void ResetSoal()
    {
        if (SoalSudahBenar) return;
        MuatSoalAktif(resetLangkah: false);
        Umpan(JenisUmpanBalik.Info, "Batang dikembalikan seperti awal. Coba lagi!");
    }


public HasilEvaluasi JawabSoal()
    {
        SoalPecahan soal = SoalAktif;
        BatangPecahan a = _batangA ?? throw new InvalidOperationException("Belum ada soal aktif.");
        if (SoalSudahBenar)
            throw new InvalidOperationException("Soal ini sudah dijawab benar.");

        HasilEvaluasi hasil;
        try
        {
            hasil = soal.Evaluasi(a, _batangB); // polimorfisme: tipe aslinya baru diketahui saat program jalan (K3)
        }
        catch (PotonganBelumSamaException ex)
        {
            hasil = new HasilEvaluasi(false, ex.Message, null);
        }
        if (!hasil.Benar)
        {
            Umpan(JenisUmpanBalik.Salah, hasil.PesanUmpanBalik);
            Catat($"Soal {soal.Id}: jawaban belum tepat");
            return hasil;
        }

        int poin = _penilai.Nilai(Langkah, soal.LangkahMinimal); // Strategy: cara menilai bisa ditukar
        Skor += poin;
        SoalSudahBenar = true;
        BatangHasil = hasil.JawabanBenar;

        SkorBerubah?.Invoke(this, new SkorBerubahEventArgs(Skor, Langkah));
        Umpan(JenisUmpanBalik.Benar, $"Benar! (+{poin} poin) {hasil.PesanUmpanBalik}");
        Catat($"Soal {soal.Id}: benar, langkah {Langkah}, +{poin} poin");
        return hasil;
    }

    public void SoalBerikutnya()
    {
        if (!SoalSudahBenar)
            throw new InvalidOperationException("Jawab soal ini dengan benar dulu.");

        if (!SoalTerakhir)
        {
            _indeksSoal++;
            MuatSoalAktif(resetLangkah: true);
            SkorBerubah?.Invoke(this, new SkorBerubahEventArgs(Skor, Langkah));
            return;
        }

        SelesaikanLevel();
    }

    private LevelBelajar LevelWajib() => _levelAktif ?? throw new InvalidOperationException("Belum ada level yang dimulai.");

        private BatangPecahan AmbilBatang(PilihanBatang pilihan)
    {
        BatangPecahan? batang = pilihan == PilihanBatang.A ? _batangA : _batangB;
        return batang ?? throw new InvalidOperationException($"Soal ini tidak memiliki batang {pilihan}.");
    }

   
    private void MuatSoalAktif(bool resetLangkah)
    {
        SoalPecahan soal = SoalAktif;
        _batangA = Salin(soal.BatangA);
        _batangB = soal.BatangB is null ? null : Salin(soal.BatangB);
        BatangHasil = null;

        if (resetLangkah)
        {
            Langkah = 0;
            SoalSudahBenar = false;
        }
    }

private static BatangPecahan Salin(BatangPecahan asli) => new(asli.Pembilang, asli.Penyebut);

    private void SelesaikanLevel()
    {
        LevelBelajar level = LevelWajib();
        int bintang = HitungBintang(Skor, level.SkorMaksimal);
        SimpanProgresTerbaik(level.Nomor, Skor, bintang);
        LevelSelesai?.Invoke(this,
            new LevelSelesaiEventArgs(level.Nomor, Skor, level.SkorMaksimal, bintang, BuatRingkasan(bintang)));
    }

    public static int HitungBintang(int skor, int skorMaksimal)
    {
        if (skorMaksimal <= 0) return 0;
        double rasio = (double)skor / skorMaksimal;
        if (rasio >= 0.85) return 3;
        return rasio >= 0.6 ? 2 : 1;
    }

    private static string BuatRingkasan(int bintang) => bintang == 3
        ? "Hebat! Kamu memahami cara menyamakan ukuran potongan dengan sangat efisien."
        : "Bagus! Terus berlatih agar langkah menyamakan potongan makin cepat dan tepat.";

        private void SimpanProgresTerbaik(int level, int skorBaru, int bintangBaru)
    {
        string kunciSkor = $"level_{level}_skor";
        string kunciBintang = $"level_{level}_bintang";
        bool tersimpan = false;

        try
        {
            int skorLama = int.TryParse(_penyimpanan.Muat(kunciSkor), out int s) ? s : 0;
            int bintangLama = int.TryParse(_penyimpanan.Muat(kunciBintang), out int b) ? b : 0;
            if (skorBaru > skorLama) _penyimpanan.Simpan(kunciSkor, skorBaru.ToString());
            if (bintangBaru > bintangLama) _penyimpanan.Simpan(kunciBintang, bintangBaru.ToString());
            tersimpan = true;
        }
        catch (IOException)
        {
            Umpan(JenisUmpanBalik.Peringatan,
                "Progres belum bisa disimpan (berkas sedang dipakai atau disk penuh). Permainan tetap bisa dilanjutkan.");
        }
        catch (UnauthorizedAccessException)
        {
            Umpan(JenisUmpanBalik.Peringatan,
                "Progres belum bisa disimpan karena folder tidak boleh ditulis. Permainan tetap bisa dilanjutkan.");
        }
        finally
        {
            Catat($"Level {level} selesai: skor {skorBaru}, bintang {bintangBaru}, tersimpan: {(tersimpan ? "ya" : "tidak")}");
        }
    }

    private void Umpan(JenisUmpanBalik jenis, string pesan)
        => UmpanBalikDiberikan?.Invoke(this, new UmpanBalikEventArgs(pesan, jenis));

    private void Catat(string baris) => _perekam?.Catat(baris);
}