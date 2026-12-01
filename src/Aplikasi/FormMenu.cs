using System.Drawing;
using System.Windows.Forms;
using Aplikasi.Services;
using Logika;
using Logika.layanan;
using Logika.Layanan;

namespace Aplikasi;

public class FormMenu : Form
{
    private readonly IPenyimpanan _penyimpanan;
    private readonly ComboBox _cmbMode;
    private readonly Label[] _lblProgresLevel = new Label[3];

    public FormMenu()
    {
        _penyimpanan = new PenyimpananBerkas("FractionalCalculation");

        Text = "Fractional Calculation";
        ClientSize = new Size(920, 620);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.FromArgb(255, 241, 212);

        var lblJudul = new Label
        {
            Text = "Fractional Calculation",
            Font = new Font("Segoe UI", 28, FontStyle.Bold),
            ForeColor = Color.FromArgb(196, 77, 35),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(20, 26),
            Size = new Size(880, 56)
        };

        var lblSubjudul = new Label
        {
            Text = "Belajar menyederhanakan, menjumlahkan, dan mengurangkan pecahan secara visual",
            Font = new Font("Segoe UI", 14),
            ForeColor = Color.FromArgb(70, 70, 70),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(20, 86),
            Size = new Size(880, 34)
        };

        // Mode penilaian (Strategy: PenilaiBebas vs PenilaiLangkahMinimal)
        var lblMode = new Label
        {
            Text = "Mode Penilaian:",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(220, 140)
        };

        _cmbMode = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 14),
            Location = new Point(390, 136),
            Size = new Size(310, 36)
        };
        _cmbMode.Items.Add("Mode Bebas (Latihan Santai)");
        _cmbMode.Items.Add("Mode Tantangan (Langkah Minimal)");
        _cmbMode.SelectedIndex = 0;

        // 3 Kartu Level
        string[] judulLevel =
        {
            "Level 1: Penyederhanaan Pecahan",
            "Level 2: Penjumlahan Beda Penyebut",
            "Level 3: Pengurangan Beda Penyebut"
        };

        for (int i = 0; i < 3; i++)
        {
            int nomorLevel = i + 1;
            int y = 200 + (i * 106);

            var kartu = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(90, y),
                Size = new Size(740, 88)
            };

            var lblNama = new Label
            {
                Text = judulLevel[i],
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 45, 45),
                AutoSize = true,
                Location = new Point(18, 12)
            };

            var lblProgres = new Label
            {
                Font = new Font("Segoe UI", 14),
                ForeColor = Color.FromArgb(100, 100, 100),
                AutoSize = true,
                Location = new Point(18, 46)
            };
            _lblProgresLevel[i] = lblProgres;

            var btnMulai = new Button
            {
                Text = "Mulai",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                BackColor = Color.FromArgb(230, 88, 46),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(150, 48),
                Location = new Point(568, 19)
            };
            btnMulai.FlatAppearance.BorderSize = 0;
            btnMulai.Click += (_, _) => BukaLevel(nomorLevel);

            kartu.Controls.Add(lblNama);
            kartu.Controls.Add(lblProgres);
            kartu.Controls.Add(btnMulai);
            Controls.Add(kartu);
        }

        var btnCaraBermain = new Button
        {
            Text = "Cara Bermain",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(196, 77, 35),
            Size = new Size(220, 50),
            Location = new Point(350, 536)
        };
        btnCaraBermain.Click += (_, _) =>
        {
            using var formPanduan = new FormCaraBermain();
            formPanduan.ShowDialog(this);
        };

        Controls.Add(lblJudul);
        Controls.Add(lblSubjudul);
        Controls.Add(lblMode);
        Controls.Add(_cmbMode);
        Controls.Add(btnCaraBermain);

        MuatProgresTersimpan();
    }

    private void BukaLevel(int level)
    {
        IPenilaiLangkah penilai = _cmbMode.SelectedIndex == 0
            ? new PenilaiBebas()
            : new PenilaiLangkahMinimal();

        Hide();
        using (var formBelajar = new FormBelajar(level, penilai, _penyimpanan))
        {
            formBelajar.ShowDialog(this);
        }
        MuatProgresTersimpan();
        Show();
    }

    private void MuatProgresTersimpan()
    {
        for (int i = 0; i < 3; i++)
        {
            int level = i + 1;
            int skor = int.TryParse(_penyimpanan.Muat($"level_{level}_skor"), out int s) ? s : 0;
            int bintang = int.TryParse(_penyimpanan.Muat($"level_{level}_bintang"), out int b) ? b : 0;
            string teksBintang = new string('★', bintang) + new string('☆', 3 - bintang);

            _lblProgresLevel[i].Text = $"Progres: {teksBintang}   |   Skor Terbaik: {skor}";
        }
    }
}