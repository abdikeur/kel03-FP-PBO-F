using PecahanApp.Logika.Model;

namespace Logika.Layanan;

public class SumberSoalBawaan : ISumberSoal
{
    public IReadOnlyList<LevelBelajar> Muat()
    {
        var level1 = new LevelBelajar(1, "Penyederhanaan", new SoalPecahan[]
        {
            new SoalPenyederhanaan("L1-01", "Sederhanakan pecahan 2/4 hingga menjadi bentuk paling sederhana!", 2, 4, 1),
            new SoalPenyederhanaan("L1-02", "Sederhanakan pecahan 3/6 hingga menjadi bentuk paling sederhana!", 3, 6, 1),
            new SoalPenyederhanaan("L1-03", "Sederhanakan pecahan 4/8 hingga menjadi bentuk paling sederhana!", 4, 8, 1),
            new SoalPenyederhanaan("L1-04", "Sederhanakan pecahan 6/8 hingga menjadi bentuk paling sederhana!", 6, 8, 1),
            new SoalPenyederhanaan("L1-05", "Sederhanakan pecahan 4/6 hingga menjadi bentuk paling sederhana!", 4, 6, 1),
            new SoalPenyederhanaan("L1-06", "Sederhanakan pecahan 6/9 hingga menjadi bentuk paling sederhana!", 6, 9, 1),
            new SoalPenyederhanaan("L1-07", "Sederhanakan pecahan 5/10 hingga menjadi bentuk paling sederhana!", 5, 10, 1),
            new SoalPenyederhanaan("L1-08", "Sederhanakan pecahan 8/12 hingga menjadi bentuk paling sederhana!", 8, 12, 1),
            new SoalPenyederhanaan("L1-09", "Sederhanakan pecahan 10/15 hingga menjadi bentuk paling sederhana!", 10, 15, 1),
            new SoalPenyederhanaan("L1-10", "Sederhanakan pecahan 12/18 hingga menjadi bentuk paling sederhana!", 12, 18, 2),
        });

        var level2 = new LevelBelajar(2, "Penjumlahan", new SoalPecahan[]
        {
            new SoalPenjumlahan("L2-01", "Samakan potongan 1/2 dan 1/4, lalu tekan Gabungkan (+)!", new BatangPecahan(1, 2), new BatangPecahan(1, 4), 1),
            new SoalPenjumlahan("L2-02", "Samakan potongan 1/3 dan 1/6, lalu tekan Gabungkan (+)!", new BatangPecahan(1, 3), new BatangPecahan(1, 6), 1),
            new SoalPenjumlahan("L2-03", "Samakan potongan 1/2 dan 1/6, lalu tekan Gabungkan (+)!", new BatangPecahan(1, 2), new BatangPecahan(1, 6), 1),
            new SoalPenjumlahan("L2-04", "Samakan potongan 1/4 dan 3/8, lalu tekan Gabungkan (+)!", new BatangPecahan(1, 4), new BatangPecahan(3, 8), 1),
            new SoalPenjumlahan("L2-05", "Samakan potongan 1/2 dan 1/3, lalu tekan Gabungkan (+)!", new BatangPecahan(1, 2), new BatangPecahan(1, 3), 2),
            new SoalPenjumlahan("L2-06", "Samakan potongan 1/3 dan 1/4, lalu tekan Gabungkan (+)!", new BatangPecahan(1, 3), new BatangPecahan(1, 4), 2),
            new SoalPenjumlahan("L2-07", "Samakan potongan 1/2 dan 1/5, lalu tekan Gabungkan (+)!", new BatangPecahan(1, 2), new BatangPecahan(1, 5), 2),
            new SoalPenjumlahan("L2-08", "Samakan potongan 2/5 dan 1/2, lalu tekan Gabungkan (+)!", new BatangPecahan(2, 5), new BatangPecahan(1, 2), 2),
            new SoalPenjumlahan("L2-09", "Samakan potongan 1/3 dan 2/5, lalu tekan Gabungkan (+)!", new BatangPecahan(1, 3), new BatangPecahan(2, 5), 2),
            new SoalPenjumlahan("L2-10", "Samakan potongan 1/4 dan 2/5, lalu tekan Gabungkan (+)!", new BatangPecahan(1, 4), new BatangPecahan(2, 5), 2),
        });

        var level3 = new LevelBelajar(3, "Pengurangan", new SoalPecahan[]
        {
            new SoalPengurangan("L3-01", "Samakan potongan 3/4 dan 1/2, lalu tekan Kurangkan (-)!", new BatangPecahan(3, 4), new BatangPecahan(1, 2), 1),
            new SoalPengurangan("L3-02", "Samakan potongan 5/6 dan 1/3, lalu tekan Kurangkan (-)!", new BatangPecahan(5, 6), new BatangPecahan(1, 3), 1),
            new SoalPengurangan("L3-03", "Samakan potongan 5/6 dan 1/2, lalu tekan Kurangkan (-)!", new BatangPecahan(5, 6), new BatangPecahan(1, 2), 1),
            new SoalPengurangan("L3-04", "Samakan potongan 7/8 dan 1/4, lalu tekan Kurangkan (-)!", new BatangPecahan(7, 8), new BatangPecahan(1, 4), 1),
            new SoalPengurangan("L3-05", "Samakan potongan 1/2 dan 1/3, lalu tekan Kurangkan (-)!", new BatangPecahan(1, 2), new BatangPecahan(1, 3), 2),
            new SoalPengurangan("L3-06", "Samakan potongan 2/3 dan 1/4, lalu tekan Kurangkan (-)!", new BatangPecahan(2, 3), new BatangPecahan(1, 4), 2),
            new SoalPengurangan("L3-07", "Samakan potongan 3/4 dan 1/3, lalu tekan Kurangkan (-)!", new BatangPecahan(3, 4), new BatangPecahan(1, 3), 2),
            new SoalPengurangan("L3-08", "Samakan potongan 4/5 dan 1/2, lalu tekan Kurangkan (-)!", new BatangPecahan(4, 5), new BatangPecahan(1, 2), 2),
            new SoalPengurangan("L3-09", "Samakan potongan 2/3 dan 2/5, lalu tekan Kurangkan (-)!", new BatangPecahan(2, 3), new BatangPecahan(2, 5), 2),
            new SoalPengurangan("L3-10", "Samakan potongan 3/4 dan 2/5, lalu tekan Kurangkan (-)!", new BatangPecahan(3, 4), new BatangPecahan(2, 5), 2),
        });

        return new List<LevelBelajar> { level1, level2, level3 }.AsReadOnly();
    }
}