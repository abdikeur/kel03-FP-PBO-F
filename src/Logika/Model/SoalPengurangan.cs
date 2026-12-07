using System;

namespace PecahanApp.Logika.Model
{
    public class SoalPengurangan : SoalPecahan
    {
        public SoalPengurangan(string id, string petunjuk, BatangPecahan batangA, BatangPecahan batangB, int langkahMinimal)
            : base(id, 3, petunjuk, batangA, batangB ?? throw new ArgumentNullException(nameof(batangB)), langkahMinimal)
        {
            int selisih = (batangA.Pembilang * batangB.Penyebut) - (batangB.Pembilang * batangA.Penyebut);
            if (selisih < 0)
            {
                throw new PecahanTidakValidException("Hasil pengurangan tidak boleh bernilai negatif.");
            }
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

            int pembilangHasil = batangA.Pembilang - batangB.Pembilang;
            if (pembilangHasil < 0)
            {
                throw new PecahanTidakValidException("Hasil pengurangan tidak boleh bernilai negatif.");
            }

            var hasil = new BatangPecahan(pembilangHasil, batangA.Penyebut);
            BatangPecahan sederhana = hasil.Sederhanakan();
            string infoSederhana = hasil.Penyebut != sederhana.Penyebut ? $" (bentuk sederhana: {sederhana})" : "";

            return new HasilEvaluasi(
                true,
                $"Karena penyebut sudah sama ({batangA.Penyebut}), kita hitung pembilangnya: {batangA.Pembilang} - {batangB.Pembilang} = {hasil.Pembilang}. Hasilnya {hasil}{infoSederhana}.",
                hasil);
        }
    }
}