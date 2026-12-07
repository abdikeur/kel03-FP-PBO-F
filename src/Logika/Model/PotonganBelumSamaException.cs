namespace PecahanApp.Logika.Model;

public class PotonganBelumSamaException : Exception
{
    public PotonganBelumSamaException()
        : base("Ukuran potongan Batang A dan Batang B belum sama. Iris batang sampai penyebutnya sama dulu.")
    {
    }

    public PotonganBelumSamaException(string message)
        : base(message)
    {
    }

    public PotonganBelumSamaException(int penyebutA, int penyebutB)
        : this($"Belum bisa dihitung! Ukuran potongan Batang A ({penyebutA} bagian) dan Batang B ({penyebutB} bagian) belum sama. Iris batang sampai penyebutnya sama dulu.")
    {
    }

    public PotonganBelumSamaException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}