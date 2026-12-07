using System.Drawing;
using System.Windows.Forms;
using Aplikasi.Services;
using Logika;
using Logika.Layanan;

namespace Aplikasi;

public class FormMenu : Form
{
    private const string NamaFolderApp = "FractionalCalculation";

    private readonly IPenyimpanan _penyimpanan;
    private readonly ISumberSoal _sumberSoal;
    private readonly IReadOnlyList<LevelBelajar> _daftarLevel;
    private readonly ComboBox _cmbMode;
    private readonly Label _lblInfoMode;
    private readonly Label[] _lblProgresLevel;

    public FormMenu()
    {
        _penyimpanan = new PenyimpananBerkas(NamaFolderApp);
        _sumberSoal = new SumberSoalBawaan();
        _daftarLevel = _sumberSoal.Muat();
        _lblProgresLevel = new Label[_daftarLevel.Count];

        Text = "Fractional Calculation";
        ClientSize = new Size(980, 670);
        MinimumSize = new Size(920, 640);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.FromArgb(255, 241, 212);

        var layoutUtama = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 6,
            Padding = new Padding(44, 20, 44, 20),
            BackColor = Color.Transparent
        };
        layoutUtama.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var lblJudul = new Label
        {
            Text = "Fractional Calculation",
            Font = new Font("Segoe UI", 26, FontStyle.Bold),
            ForeColor = Color.FromArgb(196, 77, 35),
            AutoSize = true,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Margin = new Padding(0, 0, 0, 4)
        };

        var lblSubjudul = new Label
        {
            Text = "Belajar menyederhanakan, menjumlahkan, dan mengurangkan pecahan secara visual",
            Font = new Font("Segoe UI", 14),
            ForeColor = Color.FromArgb(70, 70, 70),
            AutoSize = true,
            MaximumSize = new Size(880, 0),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Margin = new Padding(0, 0, 0, 14)
        };

        var panelMode = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = false,
            Anchor = AnchorStyles.None,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 4, 0, 4)
        };

        var lblMode = new Label
        {
            Text = "Mode Penilaian:",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            AutoSize = true,
            Margin = new Padding(0, 8, 12, 0)
        };

        _cmbMode = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 14),
            Width = 420,
            Margin = new Padding(0, 2, 0, 0)
        };
        _cmbMode.Items.Add("Mode Mudah (Bebas)");
        _cmbMode.Items.Add("Mode Sulit (Langkah Minimal)");
        _cmbMode.SelectedIndex = 0;
        _cmbMode.SelectedIndexChanged += (_, _) => PerbaruiTampilanMode();

        panelMode.Controls.Add(lblMode);
        panelMode.Controls.Add(_cmbMode);

        _lblInfoMode = new Label
        {
            Font = new Font("Segoe UI", 12, FontStyle.Italic),
            ForeColor = Color.FromArgb(115, 75, 40),
            AutoSize = true,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Margin = new Padding(0, 0, 0, 14)
        };

        var panelLevel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = _daftarLevel.Count,
            BackColor = Color.Transparent
        };
        panelLevel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        float persenBaris = 100f / Math.Max(1, _daftarLevel.Count);
        for (int i = 0; i < _daftarLevel.Count; i++)
            panelLevel.RowStyles.Add(new RowStyle(SizeType.Percent, persenBaris));

        for (int i = 0; i < _daftarLevel.Count; i++)
        {
            LevelBelajar level = _daftarLevel[i];
            int nomorLevel = level.Nomor;

            var kartu = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                BackColor = Color.White,
                CellBorderStyle = TableLayoutPanelCellBorderStyle.None,
                Padding = new Padding(18, 10, 18, 10),
                Margin = new Padding(0, 6, 0, 6)
            };
            kartu.Paint += (_, e) =>
            {
                using var pena = new Pen(Color.FromArgb(160, 160, 160), 1);
                e.Graphics.DrawRectangle(pena, 0, 0, kartu.Width - 1, kartu.Height - 1);
            };
            kartu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            kartu.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180));
            kartu.RowStyles.Add(new RowStyle(SizeType.Percent, 52));
            kartu.RowStyles.Add(new RowStyle(SizeType.Percent, 48));

            var lblNama = new Label
            {
                Text = $"Level {level.Nomor}: {level.Nama} ({level.JumlahSoal} Soal)",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 45, 45),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft
            };

            var lblProgres = new Label
            {
                Font = new Font("Segoe UI", 14),
                ForeColor = Color.FromArgb(100, 100, 100),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopLeft
            };
            _lblProgresLevel[i] = lblProgres;

            var btnMulai = new Button
            {
                Text = "Mulai",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                BackColor = Color.FromArgb(230, 88, 46),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(156, 50),
                Anchor = AnchorStyles.None
            };
            btnMulai.FlatAppearance.BorderSize = 0;
            btnMulai.Click += (_, _) => BukaLevel(nomorLevel);

            kartu.Controls.Add(lblNama, 0, 0);
            kartu.Controls.Add(lblProgres, 0, 1);
            kartu.Controls.Add(btnMulai, 1, 0);
            kartu.SetRowSpan(btnMulai, 2);

            panelLevel.Controls.Add(kartu, 0, i);
        }

        var btnCaraBermain = new Button
        {
            Text = "Cara Bermain",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(196, 77, 35),
            Size = new Size(240, 50),
            Anchor = AnchorStyles.None,
            Margin = new Padding(0, 12, 0, 0)
        };
        btnCaraBermain.Click += (_, _) =>
        {
            using var formPanduan = new FormCaraBermain();
            formPanduan.ShowDialog(this);
        };

        layoutUtama.Controls.Add(lblJudul, 0, 0);
        layoutUtama.Controls.Add(lblSubjudul, 0, 1);
        layoutUtama.Controls.Add(panelMode, 0, 2);
        layoutUtama.Controls.Add(_lblInfoMode, 0, 3);
        layoutUtama.Controls.Add(panelLevel, 0, 4);
        layoutUtama.Controls.Add(btnCaraBermain, 0, 5);

        Controls.Add(layoutUtama);

        PerbaruiTampilanMode();
    }

    private bool ModeSulitAktif => _cmbMode.SelectedIndex == 1;
    private string KunciModeAktif => ModeSulitAktif ? "sulit" : "mudah";

    private void PerbaruiTampilanMode()
    {
        _lblInfoMode.Text = ModeSulitAktif
            ? "Mode Sulit: Langkah melebihi target mengurangi poin (-2 per langkah kelebihan)."
            : "Mode Mudah: Bebas mencoba langkah iris/gabung tanpa pengurangan poin.";

        MuatProgresTersimpan();
    }

    private void BukaLevel(int level)
    {
        bool modeSulit = ModeSulitAktif;
        IPenilaiLangkah penilai = modeSulit
            ? new PenilaiLangkahMinimal()
            : new PenilaiBebas();
        IPenyimpanan simpanMode = new PenyimpananBerprefiks(_penyimpanan, KunciModeAktif);

        Hide();
        using (PerekamRiwayatLatihan? perekam = BuatPerekamRiwayat())
        {
            var sesi = new ManajerSesi(_sumberSoal, penilai, simpanMode, perekam);
            using var formBelajar = new FormBelajar(sesi, level, modeSulit);
            formBelajar.ShowDialog(this);
        }
        MuatProgresTersimpan();
        Show();
    }

    private void MuatProgresTersimpan()
    {
        IPenyimpanan simpanMode = new PenyimpananBerprefiks(_penyimpanan, KunciModeAktif);
        for (int i = 0; i < _daftarLevel.Count; i++)
        {
            LevelBelajar level = _daftarLevel[i];
            int skor = int.TryParse(simpanMode.Muat($"level_{level.Nomor}_skor"), out int s) ? s : 0;
            int bintang = int.TryParse(simpanMode.Muat($"level_{level.Nomor}_bintang"), out int b) ? b : 0;
            string teksBintang = new string('★', bintang) + new string('☆', 3 - bintang);

            _lblProgresLevel[i].Text = $"Progres: {teksBintang}   |   Skor Terbaik: {skor}/{level.SkorMaksimal}";
        }
    }

    private static PerekamRiwayatLatihan? BuatPerekamRiwayat()
    {
        try
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                NamaFolderApp);
            Directory.CreateDirectory(folder);
            var penulis = new StreamWriter(Path.Combine(folder, "riwayat.log"), append: true);
            return new PerekamRiwayatLatihan(penulis);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}