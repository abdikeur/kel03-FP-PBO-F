namespace Logika.Layanan;

public interface IPenyimpananProgres
{
    void Simpan(ProgresPemain progres);
    ProgresPemain Muat();
}