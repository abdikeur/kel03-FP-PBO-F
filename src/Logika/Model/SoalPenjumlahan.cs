using System;

namespace PecahanApp.Logika.Model
{
    public class SoalPenjumlahan : SoalPecahan
    {
        public SoalPenjumlahan(string id, string petunjuk, BatangPecahan batangA, BatangPecahan batangB, int langkahMinimal)
            : base(id, 2, petunjuk, batangA, batangB ?? throw new ArgumentNullException(nameof(batangB)), langkahMinimal)
        {
        }

        public override HasilEvaluasi Evaluasi(BatangPecahan batangA, BatangPecahan? batangB = null)
        {
            ArgumentNullException.ThrowIfNull(batangA);
            ArgumentNullException.ThrowIfNull(batangB);

            if (batangA.Penyebut != batangB.Penyebut)
            {
                throw new PotonganBelumSamaException(
                    $"Belum bisa dihitung! Ukuran potongan Batang A ({batangA.Penyebut} bagian) dan Batang B ({batangB.Penyebut} bagian) belum sama. Iris batang sampai penyebutnya sama dulu.");
            }

            var hasil = new BatangPecahan(batangA.Pembilang + batangB.Pembilang, batangA.Penyebut);
            BatangPecahan sederhana = hasil.Sederhanakan();
            string infoSederhana = hasil.Penyebut != sederhana.Penyebut ? $" (bentuk sederhana: {sederhana})" : "";

            return new HasilEvaluasi(
                true,
                $"Karena penyebut sudah sama ({batangA.Penyebut}), kita hitung pembilangnya: {batangA.Pembilang} + {batangB.Pembilang} = {hasil.Pembilang}. Hasilnya {hasil}{infoSederhana}.",
                hasil);
        }
    }
}