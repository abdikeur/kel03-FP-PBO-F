using System;

namespace PecahanApp.Logika.Model
{
    public abstract class SoalPecahan
    {
        public string Id { get; private set; }
        public int Level { get; private set; }
        public string Petunjuk { get; private set; }
        public int LangkahMinimal { get; private set; }
        public BatangPecahan BatangA { get; private set; }
        public BatangPecahan? BatangB { get; private set; }

        protected SoalPecahan(
            string id,
            int level,
            string petunjuk,
            BatangPecahan batangA,
            BatangPecahan? batangB,
            int langkahMinimal)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("ID soal tidak boleh kosong.", nameof(id));
            }

            if (level < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(level), "Level minimal 1.");
            }

            if (string.IsNullOrWhiteSpace(petunjuk))
            {
                throw new ArgumentException("Petunjuk soal tidak boleh kosong.", nameof(petunjuk));
            }

            if (langkahMinimal < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(langkahMinimal), "Langkah minimal tidak boleh negatif.");
            }

            BatangA = batangA ?? throw new ArgumentNullException(nameof(batangA));
            BatangB = batangB;
            Id = id;
            Level = level;
            Petunjuk = petunjuk;
            LangkahMinimal = langkahMinimal;
        }

        public abstract HasilEvaluasi Evaluasi(BatangPecahan batangA, BatangPecahan? batangB = null);

        public override string ToString()
        {
            return $"[{Id}] {Petunjuk}";
        }
    }
}