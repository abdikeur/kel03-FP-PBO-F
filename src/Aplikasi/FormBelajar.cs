using System.Drawing;
using System.Windows.Forms;
using Logika.Layanan;

namespace Aplikasi;

public class FormBelajar : Form
{
    private readonly ManajerSesi _sesi;
    private readonly int _level;
    private readonly bool _modeSulit;

    private readonly Label _lblHeader;
    private readonly Label _lblSkor;
    private readonly Label _lblPetunjuk;
    private readonly Label _lblBadgeMode;
    private readonly PanelBatangPecahan _panelA;
    private readonly PanelBatangPecahan _panelB;
    private readonly PanelBatangPecahan _panelHasil;
    private readonly Label _lblOperator;
    private readonly Button _btnAksiUtama;
    private readonly Button _btnLanjut;
    private readonly Label _lblUmpanBalik;

    public FormBelajar(ManajerSesi sesi, int level, bool modeSulit)
    {
        ArgumentNullException.ThrowIfNull(sesi);
        _sesi = sesi;
        _level = level;
        _modeSulit = modeSulit;

        string namaMode = _modeSulit ? "Mode Sulit" : "Mode Mudah";
        Text = $"Fractional Calculation - Level {level} ({namaMode})";
        ClientSize = new Size(1240, 700);
        MinimumSize = new Size(1120, 660);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.FromArgb(255, 248, 235);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(20, 12, 20, 14),
            BackColor = Color.Transparent
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));

        // 1. Baris Header
        var barAtas = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            BackColor = Color.Transparent
        };
        barAtas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
        barAtas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
        barAtas.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 185));

        _lblHeader = new Label
        {
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            ForeColor = Color.FromArgb(196, 77, 35),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        _lblSkor = new Label
        {
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            ForeColor = Color.FromArgb(50, 50, 50),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleRight,
            Padding = new Padding(0, 0, 12, 0)
        };

        var btnKembali = new Button
        {
            Text = "Menu Utama",
            Font = new Font("Segoe UI", 14),
            BackColor = Color.White,
            Dock = DockStyle.Fill,
            Margin = new Padding(4, 3, 0, 3)
        };
        btnKembali.Click += (_, _) => Close();

        barAtas.Controls.Add(_lblHeader, 0, 0);
        barAtas.Controls.Add(_lblSkor, 1, 0);
        barAtas.Controls.Add(btnKembali, 2, 0);

        // 2. Baris Petunjuk & Badge Mode
        var barPetunjuk = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent
        };
        barPetunjuk.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72));
        barPetunjuk.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28));

        _lblPetunjuk = new Label
        {
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            ForeColor = Color.FromArgb(40, 40, 40),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        _lblBadgeMode = new Label
        {
            Text = _modeSulit ? "Mode Sulit (Langkah Minimal)" : "Mode Mudah (Bebas)",
            Font = new Font("Segoe UI", 13, FontStyle.Bold),
            ForeColor = _modeSulit ? Color.FromArgb(155, 28, 28) : Color.FromArgb(21, 87, 36),
            BackColor = _modeSulit ? Color.FromArgb(253, 232, 232) : Color.FromArgb(223, 246, 226),
            BorderStyle = BorderStyle.FixedSingle,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Margin = new Padding(8, 4, 0, 4)
        };

        barPetunjuk.Controls.Add(_lblPetunjuk, 0, 0);
        barPetunjuk.Controls.Add(_lblBadgeMode, 1, 0);

        // 3. Area Tengah (Kiri: Batang visual | Kanan: Kontrol & tombol aksi)
        var areaTengah = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0, 6, 0, 8),
            BackColor = Color.Transparent
        };
        areaTengah.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56));
        areaTengah.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44));

        var kolomKiri = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Margin = new Padding(0, 0, 14, 0),
            BackColor = Color.Transparent
        };
        kolomKiri.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        kolomKiri.RowStyles.Add(new RowStyle(SizeType.Percent, _level > 1 ? 31 : 48));
        kolomKiri.RowStyles.Add(new RowStyle(SizeType.Absolute, _level > 1 ? 34 : 0));
        kolomKiri.RowStyles.Add(new RowStyle(SizeType.Percent, _level > 1 ? 31 : 0));
        kolomKiri.RowStyles.Add(new RowStyle(SizeType.Percent, _level > 1 ? 38 : 52));

        _panelA = new PanelBatangPecahan
        {
            Judul = "Batang A",
            WarnaArsir = Color.FromArgb(66, 133, 244),
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 0, 6)
        };

        _lblOperator = new Label
        {
            Text = _level == 2 ? "+" : "-",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            ForeColor = Color.FromArgb(196, 77, 35),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Visible = _level > 1
        };

        _panelB = new PanelBatangPecahan
        {
            Judul = "Batang B",
            WarnaArsir = Color.FromArgb(242, 153, 74),
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 4, 0, 10),
            Visible = _level > 1
        };

        _panelHasil = new PanelBatangPecahan
        {
            Judul = "Batang Hasil",
            WarnaArsir = Color.FromArgb(46, 160, 67),
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 6, 0, 0)
        };

        kolomKiri.Controls.Add(_panelA, 0, 0);
        kolomKiri.Controls.Add(_lblOperator, 0, 1);
        kolomKiri.Controls.Add(_panelB, 0, 2);
        kolomKiri.Controls.Add(_panelHasil, 0, 3);

        var kolomKanan = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            BackColor = Color.Transparent
        };
        kolomKanan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        kolomKanan.RowStyles.Add(new RowStyle(SizeType.Absolute, 160));
        kolomKanan.RowStyles.Add(new RowStyle(SizeType.Absolute, _level > 1 ? 160 : 0));
        kolomKanan.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        kolomKanan.RowStyles.Add(new RowStyle(SizeType.Absolute, 118));

        var panelKontrolA = BuatPanelKontrol("Atur Batang A", PilihanBatang.A);
        var panelKontrolB = BuatPanelKontrol("Atur Batang B", PilihanBatang.B);
        panelKontrolB.Visible = _level > 1;

        var panelAksi = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            BackColor = Color.Transparent
        };
        panelAksi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));
        panelAksi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
        panelAksi.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        panelAksi.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        _btnAksiUtama = new Button
        {
            Text = _level == 1 ? "Cek Jawaban" : (_level == 2 ? "Gabungkan (+)" : "Kurangkan (-)"),
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            BackColor = Color.FromArgb(230, 88, 46),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 8, 6)
        };
        _btnAksiUtama.FlatAppearance.BorderSize = 0;
        _btnAksiUtama.Click += (_, _) => JawabSoalAktif();

        var btnReset = new Button
        {
            Text = "Reset Soal",
            Font = new Font("Segoe UI", 14),
            BackColor = Color.White,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 0, 6)
        };
        btnReset.Click += (_, _) =>
        {
            _sesi.ResetSoal();
            SinkronkanBatang();
        };

        _btnLanjut = new Button
        {
            Text = "Soal Berikutnya >>",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            BackColor = Color.FromArgb(46, 160, 67),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 2, 0, 0),
            Enabled = false
        };
        _btnLanjut.FlatAppearance.BorderSize = 0;
        _btnLanjut.Click += (_, _) =>
        {
            bool apakahTerakhir = _sesi.SoalTerakhir;
            _sesi.SoalBerikutnya();
            if (!apakahTerakhir)
                SinkronkanTampilanSoal();
        };

        panelAksi.Controls.Add(_btnAksiUtama, 0, 0);
        panelAksi.Controls.Add(btnReset, 1, 0);
        panelAksi.Controls.Add(_btnLanjut, 0, 1);
        panelAksi.SetColumnSpan(_btnLanjut, 2);

        kolomKanan.Controls.Add(panelKontrolA, 0, 0);
        kolomKanan.Controls.Add(panelKontrolB, 0, 1);
        kolomKanan.Controls.Add(panelAksi, 0, 3);

        areaTengah.Controls.Add(kolomKiri, 0, 0);
        areaTengah.Controls.Add(kolomKanan, 1, 0);

        // 4. Kotak Umpan Balik Edukatif (Bawah)
        _lblUmpanBalik = new Label
        {
            Font = new Font("Segoe UI", 14),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(45, 45, 45),
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(12),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        root.Controls.Add(barAtas, 0, 0);
        root.Controls.Add(barPetunjuk, 0, 1);
        root.Controls.Add(areaTengah, 0, 2);
        root.Controls.Add(_lblUmpanBalik, 0, 3);

        Controls.Add(root);

        // Langganan event dari ManajerSesi (K6)
        _sesi.SkorBerubah += OnSkorBerubah;
        _sesi.UmpanBalikDiberikan += OnUmpanBalikDiberikan;
        _sesi.LevelSelesai += OnLevelSelesai;

        _sesi.MulaiLevel(_level);
        SinkronkanTampilanSoal();
    }

    private TableLayoutPanel BuatPanelKontrol(string judul, PilihanBatang pilihan)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 5,
            RowCount = 3,
            BackColor = Color.White,
            Padding = new Padding(10, 8, 10, 8),
            Margin = new Padding(0, 0, 0, 10)
        };
        panel.Paint += (_, e) =>
        {
            using var pena = new Pen(Color.FromArgb(160, 160, 160), 1);
            e.Graphics.DrawRectangle(pena, 0, 0, panel.Width - 1, panel.Height - 1);
        };

        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112));
        for (int i = 0; i < 4; i++)
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        var lblJudul = new Label
        {
            Text = judul,
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };
        panel.Controls.Add(lblJudul, 0, 0);
        panel.SetColumnSpan(lblJudul, 5);

        var lblIris = new Label
        {
            Text = "Iris:",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 80, 160),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };
        panel.Controls.Add(lblIris, 0, 1);

        int[] faktor = { 2, 3, 4, 5 };
        for (int i = 0; i < faktor.Length; i++)
        {
            int f = faktor[i];
            var btn = new Button
            {
                Text = $"x{f}",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                BackColor = Color.FromArgb(232, 240, 254),
                Dock = DockStyle.Fill,
                Margin = new Padding(3)
            };
            btn.Click += (_, _) =>
            {
                _sesi.IrisBatang(pilihan, f);
                SinkronkanBatang();
            };
            panel.Controls.Add(btn, i + 1, 1);
        }

        var lblGabung = new Label
        {
            Text = "Gabung:",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            ForeColor = Color.FromArgb(170, 95, 20),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };
        panel.Controls.Add(lblGabung, 0, 2);

        for (int i = 0; i < faktor.Length; i++)
        {
            int f = faktor[i];
            var btn = new Button
            {
                Text = $":{f}",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                BackColor = Color.FromArgb(254, 243, 224),
                Dock = DockStyle.Fill,
                Margin = new Padding(3)
            };
            btn.Click += (_, _) =>
            {
                _sesi.GabungBatang(pilihan, f);
                SinkronkanBatang();
            };
            panel.Controls.Add(btn, i + 1, 2);
        }

        return panel;
    }

    private void JawabSoalAktif()
    {
        if (_sesi.SoalSudahBenar) return;

        _sesi.JawabSoal();
        SinkronkanBatang();

        _btnAksiUtama.Enabled = !_sesi.SoalSudahBenar;
        _btnAksiUtama.BackColor = _sesi.SoalSudahBenar
            ? Color.FromArgb(165, 165, 165)
            : Color.FromArgb(230, 88, 46);
        _btnLanjut.Enabled = _sesi.SoalSudahBenar;
        _btnLanjut.Text = _sesi.SoalTerakhir ? "Lihat Hasil Level" : "Soal Berikutnya >>";
    }

    private void SinkronkanTampilanSoal()
    {
        SinkronkanBatang();

        _lblHeader.Text = $"Level {_sesi.NomorLevel}: {_sesi.NamaLevel} (Soal {_sesi.NomorSoal}/{_sesi.JumlahSoal})";
        _lblPetunjuk.Text = _sesi.SoalAktif.Petunjuk;

        _btnAksiUtama.Enabled = !_sesi.SoalSudahBenar;
        _btnAksiUtama.BackColor = _sesi.SoalSudahBenar
            ? Color.FromArgb(165, 165, 165)
            : Color.FromArgb(230, 88, 46);
        _btnLanjut.Enabled = _sesi.SoalSudahBenar;
        _btnLanjut.Text = _sesi.SoalTerakhir ? "Lihat Hasil Level" : "Soal Berikutnya >>";

        string pesanAwal = _modeSulit
            ? $"Mode Sulit aktif! Selesaikan dalam maksimal {_sesi.SoalAktif.LangkahMinimal} langkah untuk mendapatkan poin penuh (10 poin)."
            : "Gunakan tombol Iris (x2–x5) atau Gabung (:2–:5) di sebelah kanan, lalu tekan tombol aksi untuk memeriksa jawabanmu.";

        TampilkanPesan(pesanAwal, Color.White, Color.FromArgb(45, 45, 45));
    }

    private void SinkronkanBatang()
    {
        _panelA.AturBatang(_sesi.BatangA);
        _panelB.AturBatang(_sesi.BatangB);
        _panelHasil.AturBatang(_sesi.BatangHasil);
    }

    private void OnSkorBerubah(object? sender, SkorBerubahEventArgs e)
    {
        int target = _sesi.SoalAktif.LangkahMinimal;
        _lblSkor.Text = _modeSulit
            ? $"Skor: {e.Skor} | Langkah: {e.Langkah} (Target: {target})"
            : $"Skor: {e.Skor} | Langkah: {e.Langkah}";
    }

    private void OnUmpanBalikDiberikan(object? sender, UmpanBalikEventArgs e)
    {
        (Color latar, Color teks) = e.Jenis switch
        {
            JenisUmpanBalik.Benar => (Color.FromArgb(223, 246, 226), Color.FromArgb(21, 87, 36)),
            JenisUmpanBalik.Salah => (Color.FromArgb(253, 232, 232), Color.FromArgb(155, 28, 28)),
            JenisUmpanBalik.Peringatan => (Color.FromArgb(255, 243, 205), Color.FromArgb(133, 100, 4)),
            _ => (Color.FromArgb(232, 244, 253), Color.FromArgb(12, 84, 150))
        };

        TampilkanPesan(e.Pesan, latar, teks);
    }

    private void OnLevelSelesai(object? sender, LevelSelesaiEventArgs e)
    {
        string namaMode = _modeSulit ? "Mode Sulit" : "Mode Mudah";
        using var dialogHasil = new FormHasilLevel(
            e.Level,
            namaMode,
            e.Skor,
            e.SkorMaksimal,
            e.Bintang,
            e.Ringkasan);

        dialogHasil.ShowDialog(this);

        if (dialogHasil.InginMengulang)
        {
            _sesi.MulaiLevel(_level);
            SinkronkanTampilanSoal();
        }
        else
        {
            Close();
        }
    }

    private void TampilkanPesan(string teks, Color warnaLatar, Color warnaTeks)
    {
        _lblUmpanBalik.Text = teks;
        _lblUmpanBalik.BackColor = warnaLatar;
        _lblUmpanBalik.ForeColor = warnaTeks;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _sesi.SkorBerubah -= OnSkorBerubah;
        _sesi.UmpanBalikDiberikan -= OnUmpanBalikDiberikan;
        _sesi.LevelSelesai -= OnLevelSelesai;
        base.OnFormClosed(e);
    }
}