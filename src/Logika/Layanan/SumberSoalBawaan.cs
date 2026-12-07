using PecahanApp.Logika.Model;

namespace Logika.Layanan;

public class SumberSoalBawaan : ISumberSoal
{
    public IReadOnlyList<LevelBelajar> Muat()
    {
        var level1 = new LevelBelajar(1, "Penyederhanaan", new SoalPecahan[]
        {
            new SoalPenyederhanaan("L1-01", "Sederhanakan pecahan 6/8 hingga menjadi bentuk paling sederhana!", 6, 8, 1),
            new SoalPenyederhanaan("L1-02", "Sederhanakan pecahan 4/6 hingga menjadi bentuk paling sederhana!", 4, 6, 1),
            new SoalPenyederhanaan("L1-03", "Sederhanakan pecahan 6/9 hingga menjadi bentuk paling sederhana!", 6, 9, 1),
        });

        var level2 = new LevelBelajar(2, "Penjumlahan", new SoalPecahan[]
        {
            new SoalPenjumlahan("L2-01", "Samakan potongan 1/2 dan 1/3, lalu tekan Gabungkan (+)!",
                new BatangPecahan(1, 2), new BatangPecahan(1, 3), 2),
            new SoalPenjumlahan("L2-02", "Samakan potongan 1/2 dan 1/4, lalu tekan Gabungkan (+)!",
                new BatangPecahan(1, 2), new BatangPecahan(1, 4), 1),
            new SoalPenjumlahan("L2-03", "Samakan potongan 1/3 dan 1/4, lalu tekan Gabungkan (+)!",
                new BatangPecahan(1, 3), new BatangPecahan(1, 4), 2),
        });

        var level3 = new LevelBelajar(3, "Pengurangan", new SoalPecahan[]
        {
            new SoalPengurangan("L3-01", "Samakan potongan 1/2 dan 1/3, lalu tekan Kurangkan (-)!",
                new BatangPecahan(1, 2), new BatangPecahan(1, 3), 2),
            new SoalPengurangan("L3-02", "Samakan potongan 3/4 dan 1/2, lalu tekan Kurangkan (-)!",
                new BatangPecahan(3, 4), new BatangPecahan(1, 2), 1),
            new SoalPengurangan("L3-03", "Samakan potongan 2/3 dan 1/4, lalu tekan Kurangkan (-)!",
                new BatangPecahan(2, 3), new BatangPecahan(1, 4), 2),
        });

        return new List<LevelBelajar> { level1, level2, level3 }.AsReadOnly();
    }
}