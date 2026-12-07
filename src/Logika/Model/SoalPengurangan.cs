namespace PecahanApp.Logika.Model;

public class SoalPengurangan : SoalPecahan
{
    public SoalPengurangan(
        string id,
        string petunjuk,
        BatangPecahan batangA,
        BatangPecahan batangB,
        int langkahMinimal)
        : base(id, 3, petunjuk, batangA, batangB ?? throw new ArgumentNullException(nameof(batangB)), langkahMinimal)
    {
        if ((long)batangA.Pembilang * batangB.Penyebut < (long)batangB.Pembilang * batangA.Penyebut)
            throw new ArgumentException("Nilai Batang A tidak boleh lebih kecil daripada Batang B pada pengurangan.");
    }

    public override HasilEvaluasi Evaluasi(BatangPecahan a, BatangPecahan? b)
    {
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);

        if (a.Penyebut != b.Penyebut)
            throw new PotonganBelumSamaException(a.Penyebut, b.Penyebut);

        int selisih = a.Pembilang - b.Pembilang;
        if (selisih < 0)
            return new HasilEvaluasi(false, BuatPenjelasan(a, b, null, benar: false), null);

        var hasil = new BatangPecahan(selisih, a.Penyebut);
        string pesan = BuatPenjelasan(a, b, hasil, benar: true);
        return new HasilEvaluasi(true, pesan, hasil);
    }

    public override string BuatPenjelasan(
        BatangPecahan a,
        BatangPecahan? b,
        BatangPecahan? hasil,
        bool benar)
    {
        if (!benar || b is null || hasil is null)
            return "Hasil pengurangan tidak boleh negatif. Pastikan Batang A lebih besar atau sama dengan Batang B.";

        BatangPecahan sederhana = hasil.Sederhanakan();
        string infoSederhana = hasil.Penyebut != sederhana.Penyebut ? $" (bentuk sederhana: {sederhana})" : "";
        return $"Penyebut sudah sama ({a.Penyebut}), maka {a.Pembilang} - {b.Pembilang} = {hasil.Pembilang}. Hasilnya {hasil}{infoSederhana}.";
    }
}