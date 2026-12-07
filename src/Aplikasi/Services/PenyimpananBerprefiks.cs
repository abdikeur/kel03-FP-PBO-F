using Logika;

namespace Aplikasi.Services;

/// <summary>
/// Pembungkus IPenyimpanan untuk memisahkan kunci progres per mode (mudah/sulit)
/// tanpa mengubah logika penyimpanan di ManajerSesi.
/// </summary>
public class PenyimpananBerprefiks : IPenyimpanan
{
    private readonly IPenyimpanan _dasar;
    private readonly string _prefiks;

    public PenyimpananBerprefiks(IPenyimpanan dasar, string prefiks)
    {
        ArgumentNullException.ThrowIfNull(dasar);
        if (string.IsNullOrWhiteSpace(prefiks))
            throw new ArgumentException("Prefiks tidak boleh kosong.", nameof(prefiks));

        _dasar = dasar;
        _prefiks = prefiks;
    }

    public string? Muat(string kunci) => _dasar.Muat($"{_prefiks}_{kunci}");

    public void Simpan(string kunci, string nilai) => _dasar.Simpan($"{_prefiks}_{kunci}", nilai);
}