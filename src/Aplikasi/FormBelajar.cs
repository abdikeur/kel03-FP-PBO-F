using System.Drawing;
using System.Windows.Forms;
using Logika;
using Logika.layanan;
using PecahanApp.Logika.Model;

namespace Aplikasi;

public class FormBelajar : Form
{
    private sealed record SoalSementara(
        string Petunjuk,
        int PembilangA,
        int PenyebutA,
        int PembilangB,
        int PenyebutB,
        int LangkahMinimal);

    private readonly int _level;
    private readonly IPenilaiLangkah _penilai;
    private readonly IPenyimpanan _penyimpanan;
    private readonly List<SoalSementara> _daftarSoal;

    private int _indeksSoal;
    private int _skor;
    private int _langkahSoalIni;
    private bool _soalSudahBenar;

    private BatangPecahan _batangA = new(1, 2);
    private BatangPecahan? _batangB;

    private readonly Label _lblHeader;
    private readonly Label _lblSkor;
    private readonly Label _lblPetunjuk;
    private readonly PanelBatangPecahan _panelA;
    private readonly PanelBatangPecahan _panelB;
    private readonly PanelBatangPecahan _panelHasil;
    private readonly Label _lblOperator;
    private readonly Panel _panelKontrolB;
    private readonly Button _btnAksiUtama;
    private readonly Button _btnLanjut;
    private readonly Label _lblUmpanBalik;

    public FormBelajar(int level, IPenilaiLangkah penilai, IPenyimpanan penyimpanan)
    {
        _level = level;
        _penilai = penilai;
        _penyimpanan = penyimpanan;
        _daftarSoal = BuatDaftarSoalSementara(level);

        Text = $"Fractional Calculation - Level {level}";
        ClientSize = new Size(1180, 690);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.FromArgb(255, 248, 235);

        // Baris atas (Header, Skor, Kembali)
        _lblHeader = new Label
        {
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            ForeColor = Color.FromArgb(196, 77, 35),
            AutoSize = true,
            Location = new Point(24, 18)
        };

        _lblSkor = new Label
        {
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            ForeColor = Color.FromArgb(50, 50, 50),
            AutoSize = true,
            Location = new Point(780, 20)
        };

        var btnKembali = new Button
        {
            Text = "Menu Utama",
            Font = new Font("Segoe UI", 14),
            BackColor = Color.White,
            Size = new Size(150, 42),
            Location = new Point(1006, 14)
        };
        btnKembali.Click += (_, _) => Close();

        // Petunjuk soal
        _lblPetunjuk = new Label
        {
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            ForeColor = Color.FromArgb(40, 40, 40),
            AutoSize = false,
            Location = new Point(24, 62),
            Size = new Size(1132, 36)
        };

        // Area visual batang (kiri)
        _panelA = new PanelBatangPecahan
        {
            Judul = "Batang A",
            WarnaArsir = Color.FromArgb(66, 133, 244),
            Location = new Point(24, 108),
            Size = new Size(710, 120)
        };

        _lblOperator = new Label
        {
            Text = _level == 2 ? "+" : "-",
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            ForeColor = Color.FromArgb(196, 77, 35),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(24, 230),
            Size = new Size(710, 34),
            Visible = _level > 1
        };

        _panelB = new PanelBatangPecahan
        {
            Judul = "Batang B",
            WarnaArsir = Color.FromArgb(242, 153, 74),
            Location = new Point(24, 268),
            Size = new Size(710, 120),
            Visible = _level > 1
        };

        _panelHasil = new PanelBatangPecahan
        {
            Judul = "Batang Hasil",
            WarnaArsir = Color.FromArgb(46, 160, 67),
            Location = new Point(24, _level > 1 ? 404 : 254),
            Size = new Size(710, 120)
        };

        // Panel tombol manipulasi (kanan)
        var panelKontrolA = BuatPanelKontrol("Atur Batang A", new Point(756, 108), true);
        _panelKontrolB = BuatPanelKontrol("Atur Batang B", new Point(756, 268), false);
        _panelKontrolB.Visible = _level > 1;

        _btnAksiUtama = new Button
        {
            Text = _level == 1 ? "Cek Penyederhanaan" : (_level == 2 ? "Gabungkan (+)" : "Kurangkan (-)"),
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            BackColor = Color.FromArgb(230, 88, 46),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Location = new Point(756, 434),
            Size = new Size(250, 52)
        };
        _btnAksiUtama.FlatAppearance.BorderSize = 0;
        _btnAksiUtama.Click += (_, _) => EvaluasiJawaban();

        var btnReset = new Button
        {
            Text = "Reset Soal",
            Font = new Font("Segoe UI", 14),
            BackColor = Color.White,
            Location = new Point(1018, 434),
            Size = new Size(138, 52)
        };
        btnReset.Click += (_, _) => MuatSoalSekarang(resetLangkah: false);

        _btnLanjut = new Button
        {
            Text = "Soal Berikutnya >>",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            BackColor = Color.FromArgb(46, 160, 67),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Location = new Point(756, 496),
            Size = new Size(400, 48),
            Enabled = false
        };
        _btnLanjut.FlatAppearance.BorderSize = 0;
        _btnLanjut.Click += (_, _) => LanjutKeSoalBerikutnya();

        // Panel penjelasan edukatif (bawah)
        _lblUmpanBalik = new Label
        {
            Font = new Font("Segoe UI", 14),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(45, 45, 45),
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(12),
            Location = new Point(24, 558),
            Size = new Size(1132, 110)
        };

        Controls.Add(_lblHeader);
        Controls.Add(_lblSkor);
        Controls.Add(btnKembali);
        Controls.Add(_lblPetunjuk);
        Controls.Add(_panelA);
        Controls.Add(_lblOperator);
        Controls.Add(_panelB);
        Controls.Add(_panelHasil);
        Controls.Add(panelKontrolA);
        Controls.Add(_panelKontrolB);
        Controls.Add(_btnAksiUtama);
        Controls.Add(btnReset);
        Controls.Add(_btnLanjut);
        Controls.Add(_lblUmpanBalik);

        MuatSoalSekarang(resetLangkah: true);
    }

    private Panel BuatPanelKontrol(string judul, Point lokasi, bool untukBatangA)
    {
        var panel = new Panel
        {
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Location = lokasi,
            Size = new Size(400, 148)
        };

        var lbl = new Label
        {
            Text = judul,
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(12, 8)
        };
        panel.Controls.Add(lbl);

        int[] faktorIris = { 2, 3, 4 };
        for (int i = 0; i < faktorIris.Length; i++)
        {
            int faktor = faktorIris[i];
            var btn = new Button
            {
                Text = $"Iris x{faktor}",
                Font = new Font("Segoe UI", 14),
                BackColor = Color.FromArgb(232, 240, 254),
                Size = new Size(116, 44),
                Location = new Point(12 + (i * 126), 44)
            };
            btn.Click += (_, _) => LakukanIris(untukBatangA, faktor);
            panel.Controls.Add(btn);
        }

        int[] faktorGabung = { 2, 3, 5 };
        for (int i = 0; i < faktorGabung.Length; i++)
        {
            int faktor = faktorGabung[i];
            var btn = new Button
            {
                Text = $"Gabung :{faktor}",
                Font = new Font("Segoe UI", 14),
                BackColor = Color.FromArgb(254, 243, 224),
                Size = new Size(116, 44),
                Location = new Point(12 + (i * 126), 94)
            };
            btn.Click += (_, _) => LakukanGabung(untukBatangA, faktor);
            panel.Controls.Add(btn);
        }

        return panel;
    }

    private void MuatSoalSekarang(bool resetLangkah)
    {
        SoalSementara soal = _daftarSoal[_indeksSoal];
        _batangA = new BatangPecahan(soal.PembilangA, soal.PenyebutA);
        _batangB = _level > 1 ? new BatangPecahan(soal.PembilangB, soal.PenyebutB) : null;

        if (resetLangkah)
        {
            _langkahSoalIni = 0;
            _soalSudahBenar = false;
        }

        _panelA.AturBatang(_batangA);
        _panelB.AturBatang(_batangB);
        _panelHasil.AturBatang(null);

        _btnAksiUtama.Enabled = !_soalSudahBenar;
        _btnLanjut.Enabled = _soalSudahBenar;

        string namaTopik = _level == 1 ? "Penyederhanaan" : (_level == 2 ? "Penjumlahan" : "Pengurangan");
        _lblHeader.Text = $"Level {_level}: {namaTopik} (Soal {_indeksSoal + 1}/{_daftarSoal.Count})";
        _lblSkor.Text = $"Skor: {_skor} | Langkah: {_langkahSoalIni}";
        _lblPetunjuk.Text = soal.Petunjuk;

        TampilkanPesan(
            "Gunakan tombol Iris atau Gabung di sebelah kanan, lalu tekan tombol aksi untuk memeriksa jawabanmu.",
            Color.White,
            Color.FromArgb(45, 45, 45));
    }

    private void LakukanIris(bool untukBatangA, int faktor)
    {
        if (_soalSudahBenar) return;

        BatangPecahan? target = untukBatangA ? _batangA : _batangB;
        if (target == null) return;

        if (target.Penyebut * faktor > 24)
        {
            TampilkanPesan(
                $"Potongan batang {(untukBatangA ? "A" : "B")} akan menjadi terlalu kecil ({target.Penyebut * faktor} kotak). Coba tombol Gabung atau Reset Soal.",
                Color.FromArgb(255, 243, 205),
                Color.FromArgb(133, 100, 4));
            return;
        }

        try
        {
            string sebelum = target.ToString();
            target.Iris(faktor);
            _langkahSoalIni++;
            PerbaruiTampilanBatang();

            TampilkanPesan(
                $"Batang {(untukBatangA ? "A" : "B")} diiris x{faktor}: {sebelum} menjadi {target}. Perhatikan bahwa panjang bagian berwarna tetap sama!",
                Color.FromArgb(232, 244, 253),
                Color.FromArgb(12, 84, 150));
        }
        catch (PecahanTidakValidException ex)
        {
            TampilkanPesan(ex.Message, Color.FromArgb(253, 232, 232), Color.FromArgb(155, 28, 28));
        }
    }

    private void LakukanGabung(bool untukBatangA, int pembagi)
    {
        if (_soalSudahBenar) return;

        BatangPecahan? target = untukBatangA ? _batangA : _batangB;
        if (target == null) return;

        try
        {
            string sebelum = target.ToString();
            target.Gabung(pembagi);
            _langkahSoalIni++;
            PerbaruiTampilanBatang();

            TampilkanPesan(
                $"Batang {(untukBatangA ? "A" : "B")} digabung :{pembagi}: {sebelum} menjadi {target}. Potongannya lebih besar, tetapi nilainya tetap sama!",
                Color.FromArgb(232, 244, 253),
                Color.FromArgb(12, 84, 150));
        }
        catch (PecahanTidakValidException)
        {
            TampilkanPesan(
                $"Tidak bisa digabung tiap {pembagi} kotak! Baik pembilang ({target.Pembilang}) maupun penyebut ({target.Penyebut}) harus sama-sama habis dibagi {pembagi}.",
                Color.FromArgb(253, 232, 232),
                Color.FromArgb(155, 28, 28));
        }
    }

    private void EvaluasiJawaban()
    {
        if (_soalSudahBenar) return;
        SoalSementara soal = _daftarSoal[_indeksSoal];

        if (_level == 1)
        {
            BatangPecahan bentukSederhana = _batangA.Sederhanakan();
            if (_batangA.Penyebut != bentukSederhana.Penyebut)
            {
                TampilkanPesan(
                    $"Pecahan {_batangA} belum paling sederhana! Coba gabungkan lagi kotak pada Batang A supaya tidak bisa dibagi bersama lagi.",
                    Color.FromArgb(253, 232, 232),
                    Color.FromArgb(155, 28, 28));
                return;
            }

            int poin = _penilai.Nilai(_langkahSoalIni, soal.LangkahMinimal);
            _skor += poin;
            _soalSudahBenar = true;
            _panelHasil.AturBatang(new BatangPecahan(_batangA.Pembilang, _batangA.Penyebut));
            TampilkanPesan(
                $"Benar! (+{poin} poin) {soal.PembilangA}/{soal.PenyebutA} paling sederhana adalah {_batangA}. Panjang arsirannya sama persis karena nilainya tidak berubah.",
                Color.FromArgb(223, 246, 226),
                Color.FromArgb(21, 87, 36));
        }
        else if (_batangB != null)
        {
            if (_batangA.Penyebut != _batangB.Penyebut)
            {
                TampilkanPesan(
                    $"Belum bisa dihitung! Ukuran potongan Batang A ({_batangA.Penyebut} bagian) dan Batang B ({_batangB.Penyebut} bagian) belum sama. Iris batang sampai penyebutnya sama dulu.",
                    Color.FromArgb(253, 232, 232),
                    Color.FromArgb(155, 28, 28));
                return;
            }

            int pembilangHasil = _level == 2
                ? _batangA.Pembilang + _batangB.Pembilang
                : _batangA.Pembilang - _batangB.Pembilang;

            var hasil = new BatangPecahan(pembilangHasil, _batangA.Penyebut);
            BatangPecahan sederhana = hasil.Sederhanakan();
            int poin = _penilai.Nilai(_langkahSoalIni, soal.LangkahMinimal);

            _skor += poin;
            _soalSudahBenar = true;
            _panelHasil.AturBatang(hasil);

            string tanda = _level == 2 ? "+" : "-";
            string infoSederhana = hasil.Penyebut != sederhana.Penyebut ? $" (bentuk sederhana: {sederhana})" : "";
            TampilkanPesan(
                $"Benar! (+{poin} poin) Karena penyebut sudah sama ({_batangA.Penyebut}), kita hitung pembilangnya: {_batangA.Pembilang} {tanda} {_batangB.Pembilang} = {hasil.Pembilang}. Hasilnya {hasil}{infoSederhana}.",
                Color.FromArgb(223, 246, 226),
                Color.FromArgb(21, 87, 36));
        }

        _lblSkor.Text = $"Skor: {_skor} | Langkah: {_langkahSoalIni}";
        _btnAksiUtama.Enabled = false;
        _btnLanjut.Enabled = true;
        _btnLanjut.Text = _indeksSoal == _daftarSoal.Count - 1 ? "Lihat Hasil Level" : "Soal Berikutnya >>";
    }

    private void LanjutKeSoalBerikutnya()
    {
        if (_indeksSoal < _daftarSoal.Count - 1)
        {
            _indeksSoal++;
            MuatSoalSekarang(resetLangkah: true);
            return;
        }

        int skorMaksimal = _daftarSoal.Count * 10;
        int bintang = _skor >= skorMaksimal * 0.85 ? 3 : (_skor >= skorMaksimal * 0.6 ? 2 : 1);
        SimpanProgresTerbaik(_level, _skor, bintang);

        string ringkasan = bintang == 3
            ? "Hebat! Kamu memahami cara menyamakan ukuran potongan dengan sangat efisien."
            : "Bagus! Terus berlatih agar langkah menyamakan potongan makin cepat dan tepat.";

        using var dialogHasil = new FormHasilLevel(_level, _skor, skorMaksimal, bintang, ringkasan);
        dialogHasil.ShowDialog(this);

        if (dialogHasil.InginMengulang)
        {
            _indeksSoal = 0;
            _skor = 0;
            MuatSoalSekarang(resetLangkah: true);
        }
        else
        {
            Close();
        }
    }

    private void SimpanProgresTerbaik(int level, int skorBaru, int bintangBaru)
    {
        string kunciSkor = $"level_{level}_skor";
        string kunciBintang = $"level_{level}_bintang";

        int skorLama = int.TryParse(_penyimpanan.Muat(kunciSkor), out int s) ? s : 0;
        int bintangLama = int.TryParse(_penyimpanan.Muat(kunciBintang), out int b) ? b : 0;

        if (skorBaru > skorLama)
            _penyimpanan.Simpan(kunciSkor, skorBaru.ToString());

        if (bintangBaru > bintangLama)
            _penyimpanan.Simpan(kunciBintang, bintangBaru.ToString());
    }

    private void PerbaruiTampilanBatang()
    {
        _panelA.AturBatang(_batangA);
        _panelB.AturBatang(_batangB);
        _lblSkor.Text = $"Skor: {_skor} | Langkah: {_langkahSoalIni}";
    }

    private void TampilkanPesan(string teks, Color warnaLatar, Color warnaTeks)
    {
        _lblUmpanBalik.Text = teks;
        _lblUmpanBalik.BackColor = warnaLatar;
        _lblUmpanBalik.ForeColor = warnaTeks;
    }

    // TODO: Ganti dengan ManajerSesi & ISumberSoal (30 soal) setelah selesai di src/Logika
    private static List<SoalSementara> BuatDaftarSoalSementara(int level) => level switch
    {
        1 => new List<SoalSementara>
        {
            new("Sederhanakan pecahan 6/8 hingga menjadi bentuk paling sederhana!", 6, 8, 0, 1, 1),
            new("Sederhanakan pecahan 4/6 hingga menjadi bentuk paling sederhana!", 4, 6, 0, 1, 1),
            new("Sederhanakan pecahan 6/9 hingga menjadi bentuk paling sederhana!", 6, 9, 0, 1, 1),
        },
        2 => new List<SoalSementara>
        {
            new("Samakan potongan 1/2 dan 1/3, lalu tekan Gabungkan (+)!", 1, 2, 1, 3, 2),
            new("Samakan potongan 1/2 dan 1/4, lalu tekan Gabungkan (+)!", 1, 2, 1, 4, 1),
            new("Samakan potongan 1/3 dan 1/4, lalu tekan Gabungkan (+)!", 1, 3, 1, 4, 2),
        },
        _ => new List<SoalSementara>
        {
            new("Samakan potongan 1/2 dan 1/3, lalu tekan Kurangkan (-)!", 1, 2, 1, 3, 2),
            new("Samakan potongan 3/4 dan 1/2, lalu tekan Kurangkan (-)!", 3, 4, 1, 2, 1),
            new("Samakan potongan 2/3 dan 1/4, lalu tekan Kurangkan (-)!", 2, 3, 1, 4, 2),
        }
    };
}