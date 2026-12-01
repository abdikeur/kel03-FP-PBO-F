namespace Logika.Layanan;

public class ProgresPemain
{
    private readonly Dictionary<int, int> _bintang = new();

    public IReadOnlyDictionary<int,int> BintangPerLevel => _bintang;
    public int SkorTertinggi { get; private set;}

    public ProgresPemain() : this(new Dictionary<int, int>(),0){ }


    public ProgresPemain(IDictionary<int,int> bintang, int skorTertinggi)
    {
        ArgumentNullException.ThrowIfNull(bintang);
        if(skorTertinggi < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(skorTertinggi),"Skor tidak boleh negatif");
        }
        foreach(var pasangan in bintang)
        {
            PeriksaLevelDanBintang(pasangan.Key, pasangan.Value);
            _bintang[pasangan.Key]=pasangan.Value;
        }
        SkorTertinggi=skorTertinggi;
    }
    public int BintangUntuk(int level) => _bintang.TryGetValue(level, out int b)? b : 0;

    public void CatatHasil(int level, int bintang, int skor)
    {
        PeriksaLevelDanBintang(level, bintang);
        if (skor < 0)
        {
          throw new ArgumentOutOfRangeException(nameof(skor), "Skor tidak boleh negatif.");  
        }

        if(bintang > BintangUntuk(level))
        {
            _bintang[level]=bintang;
        }
        if (skor > SkorTertinggi)
        {
            SkorTertinggi=skor;
        }
    }
    private static void PeriksaLevelDanBintang(int level, int bintang)
    {
        if(level < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(level),"level mulai dari negatfif");
        }
        if(bintang < 0 || bintang > 3)
        {
            throw new ArgumentOutOfRangeException(nameof(bintang),"bintang harus 0 sampai 3");
        }
    }
}