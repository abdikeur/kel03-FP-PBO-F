namespace PecahanApp.Logika.Model;

public abstract class SoalPecahan
{
    public string Id { get; }
    public int Level { get; }
    public string Petunjuk { get; }
    public BatangPecahan BatangA { get; }
    public BatangPecahan? BatangB { get; }
    public int LangkahMinimal { get; }

    protected SoalPecahan(
        string id,
        int level,
        string petunjuk,
        BatangPecahan batangA,
        BatangPecahan? batangB,
        int langkahMinimal)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Id soal tidak boleh kosong.", nameof(id));
        if (level < 1)
            throw new ArgumentOutOfRangeException(nameof(level), "Level minimal 1.");
        if (string.IsNullOrWhiteSpace(petunjuk))
            throw new ArgumentException("Petunjuk soal tidak boleh kosong.", nameof(petunjuk));
        ArgumentNullException.ThrowIfNull(batangA);
        if (langkahMinimal < 1)
            throw new ArgumentOutOfRangeException(nameof(langkahMinimal), "Langkah minimal harus lebih dari 0.");

        Id = id;
        Level = level;
        Petunjuk = petunjuk;
        BatangA = batangA;
        BatangB = batangB;
        LangkahMinimal = langkahMinimal;
    }

    public abstract HasilEvaluasi Evaluasi(BatangPecahan a, BatangPecahan? b);

    public abstract string BuatPenjelasan(
        BatangPecahan a,
        BatangPecahan? b,
        BatangPecahan? hasil,
        bool benar);

    public override string ToString()
        => BatangB is null ? $"[{Id}] {BatangA}" : $"[{Id}] {BatangA} & {BatangB}";
}