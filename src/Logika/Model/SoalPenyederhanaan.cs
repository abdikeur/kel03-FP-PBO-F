using System;

namespace PecahanApp.Logika.Model
{
    public class SoalPenyederhanaan : SoalPecahan
    {
        public SoalPenyederhanaan(string id, string petunjuk, int pembilang, int penyebut, int langkahMinimal)
            : this(id, petunjuk, new BatangPecahan(pembilang, penyebut), langkahMinimal)
        {
        }

        public SoalPenyederhanaan(string id, string petunjuk, BatangPecahan batangA, int langkahMinimal)
            : base(id, 1, petunjuk, batangA, null, langkahMinimal)
        {
        }

        public override HasilEvaluasi Evaluasi(BatangPecahan batangA, BatangPecahan? batangB = null)
        {
            ArgumentNullException.ThrowIfNull(batangA);

            BatangPecahan bentukSederhana = batangA.Sederhanakan();
            if (batangA.Penyebut != bentukSederhana.Penyebut)
            {
                return new HasilEvaluasi(
                    false,
                    $"Pecahan {batangA} belum paling sederhana! Coba gabungkan lagi kotak pada Batang A supaya tidak bisa dibagi bersama lagi.",
                    bentukSederhana);
            }

            if (!batangA.SamaNilaiDengan(BatangA))
            {
                return new HasilEvaluasi(
                    false,
                    $"Nilai pecahan {batangA} tidak sama dengan soal awal {BatangA}.",
                    BatangA.Sederhanakan());
            }

            var hasil = new BatangPecahan(batangA.Pembilang, batangA.Penyebut);
            return new HasilEvaluasi(
                true,
                $"{BatangA} paling sederhana adalah {hasil}. Panjang arsirannya sama persis karena nilainya tidak berubah.",
                hasil);
        }
    }
}