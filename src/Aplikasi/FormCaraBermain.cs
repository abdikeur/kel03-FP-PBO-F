using System.Drawing;
using System.Windows.Forms;

namespace Aplikasi;

public class FormCaraBermain : Form
{
    public FormCaraBermain()
    {
        Text = "Cara Bermain - Fractional Calculation";
        ClientSize = new Size(820, 560);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.FromArgb(255, 247, 232);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(24, 18, 24, 18),
            BackColor = Color.Transparent
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));

        var lblJudul = new Label
        {
            Text = "Cara Bermain Fractional Calculation",
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.FromArgb(196, 77, 35),
            AutoSize = true,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 0, 12)
        };

        var txtPanduan = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.White,
            Font = new Font("Segoe UI", 14),
            Dock = DockStyle.Fill,
            Text =
                "1. Pilih Mode Penilaian di Menu Utama:\r\n" +
                "   - Mode Mudah (Bebas): Bebas bereksperimen tanpa pengurangan poin.\r\n" +
                "   - Mode Sulit (Langkah Minimal): Langkah melebihi target mengurangi poin (-2 per langkah).\r\n\r\n" +
                "2. Pilih Level Latihan:\r\n" +
                "   - Level 1: Penyederhanaan pecahan.\r\n" +
                "   - Level 2: Penjumlahan pecahan berbeda penyebut.\r\n" +
                "   - Level 3: Pengurangan pecahan berbeda penyebut.\r\n\r\n" +
                "3. Gunakan tombol IRIS (x2, x3, x4, x5) untuk memecah kotak menjadi lebih kecil (nilai penyebut dikali, panjang warna tetap sama).\r\n\r\n" +
                "4. Gunakan tombol GABUNG (:2, :3, :4, :5) untuk menyatukan kotak agar pecahan lebih sederhana (nilai penyebut dibagi).\r\n\r\n" +
                "5. Pada Level 2 dan 3, samakan dulu penyebut Batang A dan Batang B sebelum menekan tombol aksi."
        };

        var btnTutup = new Button
        {
            Text = "Mengerti",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            BackColor = Color.FromArgb(230, 88, 46),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Size = new Size(180, 46),
            Anchor = AnchorStyles.Right | AnchorStyles.Bottom,
            DialogResult = DialogResult.OK
        };
        btnTutup.FlatAppearance.BorderSize = 0;

        root.Controls.Add(lblJudul, 0, 0);
        root.Controls.Add(txtPanduan, 0, 1);
        root.Controls.Add(btnTutup, 0, 2);

        Controls.Add(root);
        AcceptButton = btnTutup;
    }
}