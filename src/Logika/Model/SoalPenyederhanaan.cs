namespace PecahanApp.Logika.Model;

public class SoalPenyederhanaan : SoalPecahan
{
    public SoalPenyederhanaan(
        string id,
        string petunjuk,
        int pembilang,
        int penyebut,
        int langkahMinimal)
        : base(id, 1, petunjuk, new BatangPecahan(pembilang, penyebut), null, langkahMinimal)
    {
    }

    public override HasilEvaluasi Evaluasi(BatangPecahan a, BatangPecahan? b)
    {
        ArgumentNullException.ThrowIfNull(a);

        BatangPecahan bentukSederhana = a.Sederhanakan();
        if (!a.SamaNilaiDengan(BatangA) || a.Penyebut != bentukSederhana.Penyebut)
        {
            string pesanSalah = BuatPenjelasan(a, null, bentukSederhana, benar: false);
            return new HasilEvaluasi(false, pesanSalah, null);
        }

        var hasil = new BatangPecahan(a.Pembilang, a.Penyebut);
        string pesanBenar = BuatPenjelasan(a, null, hasil, benar: true);
        return new HasilEvaluasi(true, pesanBenar, hasil);
    }

    public override string BuatPenjelasan(
        BatangPecahan a,
        BatangPecahan? b,
        BatangPecahan? hasil,
        bool benar)
    {
        if (!benar)
        {
            return $"Pecahan {a} belum paling sederhana! Coba gabungkan lagi kotak pada Batang A supaya pembilang dan penyebut tidak bisa dibagi bersama lagi.";
        }

        return $"{BatangA} paling sederhana adalah {hasil}. Panjang bagian berwarna tetap sama persis karena nilainya tidak berubah.";
    }
}