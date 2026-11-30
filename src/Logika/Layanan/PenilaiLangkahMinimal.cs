using Logika.layanan;

namespace Logika.Layanan;

public class PenilaiLangkahMinimal : IPenilaiLangkah
{
    public const int PoinPenuh = 10;
    public const int PenaltiPerLangkah = 2;
    public const int PoinTerendah =2;

    public int Nilai(int langkahDipakai,int langkahMinimal)
    {
         if(langkahDipakai < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(langkahDipakai),"Langkah tidak boleh negatif.");

        }
        if (langkahMinimal < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(langkahMinimal),"Langkah minimal tidak boleh negatif");
        }

        int kelebihan=Math.Max(0, langkahDipakai-langkahMinimal);
        return Math.Max(PoinTerendah, PoinPenuh-kelebihan*PenaltiPerLangkah);
    }
}
