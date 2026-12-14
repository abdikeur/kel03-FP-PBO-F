using System.Drawing;
using System.Windows.Forms;

namespace Aplikasi;

public class FormHasilLevel : Form
{
    public bool InginMengulang { get; private set; }

    public FormHasilLevel(int level, string namaMode, int skor, int skorMaksimal, int bintang, string ringkasan)
    {
        Text = $"Hasil Level {level} ({namaMode})";
        ClientSize = new Size(640, 440);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.FromArgb(255, 243, 214);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            Padding = new Padding(28, 22, 28, 24),
            BackColor = Color.Transparent
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));

        var lblJudul = new Label
        {
            Text = $"Level {level} Selesai! ({namaMode})",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            ForeColor = Color.FromArgb(196, 77, 35),
            AutoSize = true,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter
        };

        string teksBintang = new string('★', bintang) + new string('☆', 3 - bintang);
        var lblBintang = new Label
        {
            Text = teksBintang,
            Font = new Font("Segoe UI", 36, FontStyle.Bold),
            ForeColor = Color.FromArgb(235, 165, 20),
            AutoSize = true,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Margin = new Padding(0, 6, 0, 6)
        };

        var lblSkor = new Label
        {
            Text = $"Skor Akhir: {skor} / {skorMaksimal}",
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            ForeColor = Color.FromArgb(50, 50, 50),
            AutoSize = true,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Margin = new Padding(0, 0, 0, 10)
        };

        var lblRingkasan = new Label
        {
            Text = ringkasan,
            Font = new Font("Segoe UI", 14),
            ForeColor = Color.FromArgb(65, 65, 65),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter
        };

        if(bintang < 3)
        {
            lblRingkasan.Text = $"{ringkasan}\n\nSaran: Coba ulangi level ini untuk meraih 3 bintang penuh!";
        }

        var barTombol = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent
        };
        barTombol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        barTombol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        var btnUlang = new Button
        {
            Text = "Ulangi Level",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(196, 77, 35),
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 4, 10, 0)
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
            Dock = DockStyle.Fill,
            Margin = new Padding(10, 4, 0, 0)
        };
        btnMenu.FlatAppearance.BorderSize = 0;
        btnMenu.Click += (_, _) =>
        {
            InginMengulang = false;
            DialogResult = DialogResult.OK;
            Close();
        };

        barTombol.Controls.Add(btnUlang, 0, 0);
        barTombol.Controls.Add(btnMenu, 1, 0);

        root.Controls.Add(lblJudul, 0, 0);
        root.Controls.Add(lblBintang, 0, 1);
        root.Controls.Add(lblSkor, 0, 2);
        root.Controls.Add(lblRingkasan, 0, 3);
        root.Controls.Add(barTombol, 0, 4);

        Controls.Add(root);
    }
}