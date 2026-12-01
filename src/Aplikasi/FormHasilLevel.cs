using System.Drawing;
using System.Windows.Forms;

namespace Aplikasi;

public class FormHasilLevel : Form
{
    public bool InginMengulang { get; private set; }

    public FormHasilLevel(int level, int skor, int skorMaksimal, int bintang, string ringkasan)
    {
        Text = $"Hasil Level {level}";
        ClientSize = new Size(560, 420);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.FromArgb(255, 243, 214);

        var lblJudul = new Label
        {
            Text = $"Level {level} Selesai!",
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            ForeColor = Color.FromArgb(196, 77, 35),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(20, 24),
            Size = new Size(520, 46)
        };

        string teksBintang = new string('★', bintang) + new string('☆', 3 - bintang);
        var lblBintang = new Label
        {
            Text = teksBintang,
            Font = new Font("Segoe UI", 36, FontStyle.Bold),
            ForeColor = Color.FromArgb(235, 165, 20),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(20, 80),
            Size = new Size(520, 72)
        };

        var lblSkor = new Label
        {
            Text = $"Skor Akhir: {skor} / {skorMaksimal}",
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            ForeColor = Color.FromArgb(50, 50, 50),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(20, 164),
            Size = new Size(520, 36)
        };

        var lblRingkasan = new Label
        {
            Text = ringkasan,
            Font = new Font("Segoe UI", 14),
            ForeColor = Color.FromArgb(65, 65, 65),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(36, 212),
            Size = new Size(488, 92)
        };

        var btnUlang = new Button
        {
            Text = "Ulangi Level",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(196, 77, 35),
            Size = new Size(190, 50),
            Location = new Point(70, 330)
        };
        btnUlang.Click += (_, _) =>
        {
            InginMengulang = true;
            DialogResult = DialogResult.Retry;
            Close();
        };

        var btnMenu = new Button
        {
            Text = "Kembali ke Menu",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            BackColor = Color.FromArgb(230, 88, 46),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Size = new Size(210, 50),
            Location = new Point(280, 330)
        };
        btnMenu.FlatAppearance.BorderSize = 0;
        btnMenu.Click += (_, _) =>
        {
            InginMengulang = false;
            DialogResult = DialogResult.OK;
            Close();
        };

        Controls.Add(lblJudul);
        Controls.Add(lblBintang);
        Controls.Add(lblSkor);
        Controls.Add(lblRingkasan);
        Controls.Add(btnUlang);
        Controls.Add(btnMenu);
    }
}