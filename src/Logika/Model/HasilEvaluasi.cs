namespace PecahanApp.Logika.Model
{
    public class HasilEvaluasi
    {
        public bool Benar { get; private set; }
        public string PesanUmpanBalik { get; private set; }
        public BatangPecahan? JawabanBenar { get; private set; }

        public HasilEvaluasi(bool benar, string pesanUmpanBalik, BatangPecahan? jawabanBenar)
        {
            Benar = benar;
            PesanUmpanBalik = pesanUmpanBalik;
            JawabanBenar = jawabanBenar;
        }
    }
}