using System.Text.Json;

namespace Logika.Layanan;

public class PenyimpananJson : IPenyimpananProgres
{
    private readonly string _jalurBerkas;

    public PenyimpananJson(string jalurBerkas)
    {
        if (string.IsNullOrWhiteSpace(jalurBerkas))
        {
            throw new ArgumentException("Jalur berkas tidak boleh kosong.", nameof(jalurBerkas));
        }
        _jalurBerkas = jalurBerkas;
    }

    public void Simpan(ProgresPemain progres)
    {
        ArgumentNullException.ThrowIfNull(progres);

        var data = new DataProgres(new Dictionary<int, int>(progres.BintangPerLevel), progres.SkorTertinggi);

        string? folder = Path.GetDirectoryName(_jalurBerkas);
        if (!string.IsNullOrEmpty(folder))
        {
            Directory.CreateDirectory(folder);
        }
        File.WriteAllText(_jalurBerkas, JsonSerializer.Serialize(data));
    }

    public ProgresPemain Muat()
    {
        if (!File.Exists(_jalurBerkas))
        {
            return new ProgresPemain();
        }
        StreamReader? pembaca = null;
        try
        {
            pembaca = new StreamReader(_jalurBerkas);
            string isi = pembaca.ReadToEnd();
            var data = JsonSerializer.Deserialize<DataProgres>(isi);
            if (data is null)
            {
                return new ProgresPemain();
            }

            return new ProgresPemain(data.Bintang, data.SkorTertinggi);
        }
        catch (JsonException)
        {
            return new ProgresPemain(); 
        }
        catch (ArgumentException)
        {
            return new ProgresPemain(); 
        }
        finally
        {
            pembaca?.Dispose();
        }
    }
}


internal record DataProgres(Dictionary<int, int> Bintang, int SkorTertinggi);