namespace Logika.Layanan;

public class PenyimpananMemori : IPenyimpananProgres
{
    private ProgresPemain? _tersimpan;

    public void Simpan(ProgresPemain progres)
    {
        ArgumentNullException.ThrowIfNull(progres);
        _tersimpan = progres;
    }

    public ProgresPemain Muat() => _tersimpan ?? new ProgresPemain();
}