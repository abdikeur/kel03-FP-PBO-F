namespace PecahanApp.Logika.Model;

public class SoalPenjumlahan : SoalPecahan
{
    public SoalPenjumlahan(
        string id,
        string petunjuk,
        BatangPecahan batangA,
        BatangPecahan batangB,
        int langkahMinimal)
        : base(id, 2, petunjuk, batangA, batangB ?? throw new ArgumentNullException(nameof(batangB)), langkahMinimal)
    {
    }

    public override HasilEvaluasi Evaluasi(BatangPecahan a, BatangPecahan? b)
    {
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);

        if (a.Penyebut != b.Penyebut)
            throw new PotonganBelumSamaException(a.Penyebut, b.Penyebut);

        var hasil = new BatangPecahan(a.Pembilang + b.Pembilang, a.Penyebut);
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
            return "Samakan dulu ukuran potongan (penyebut) Batang A dan Batang B sebelum menjumlahkan.";

        BatangPecahan sederhana = hasil.Sederhanakan();
        string infoSederhana = hasil.Penyebut != sederhana.Penyebut ? $" (bentuk sederhana: {sederhana})" : "";
        return $"Penyebut sudah sama ({a.Penyebut}), maka {a.Pembilang} + {b.Pembilang} = {hasil.Pembilang}. Hasilnya {hasil}{infoSederhana}.";
    }
}