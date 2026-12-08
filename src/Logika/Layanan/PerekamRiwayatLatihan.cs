namespace Logika.Layanan;

public sealed class PerekamRiwayatLatihan : IDisposable
{
    private readonly TextWriter _tulis;
    private bool _sudahDitutup;


    public PerekamRiwayatLatihan(TextWriter penulis)
    {
        ArgumentNullException.ThrowIfNull(penulis);
        _tulis = penulis;
    }

    public void Catat(string baris)
    {
        ObjectDisposedException.ThrowIf(_sudahDitutup, this);
        if (string.IsNullOrWhiteSpace(baris))
            throw new ArgumentException("Baris log tidak boleh kosong.", nameof(baris));

        _tulis.WriteLine(baris);
        _tulis.Flush();
    }

    public void Dispose()
    {
        if (_sudahDitutup) return;
        _tulis.Dispose();
        _sudahDitutup = true;
    }
}