namespace Logika.layanan;

public class PenilaiBebas : IPenilaiLangkah
{
    public const int PoinPenuh=10;

    public int Nilai(int langkahDipakai, int langkahMinimal)
    {
        if(langkahDipakai < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(langkahDipakai),"Langkah tidak boleh negatif.");

        }
        if (langkahMinimal < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(langkahMinimal),"Langkah minimal tidak boleh negatif");
        }
        return PoinPenuh;
    }
}