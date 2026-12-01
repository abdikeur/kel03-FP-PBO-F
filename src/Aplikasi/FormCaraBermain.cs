using System.Drawing;
using System.Windows.Forms;

namespace Aplikasi;

public class FormCaraBermain : Form
{
    public FormCaraBermain()
    {
        Text = "Cara Bermain - Fractional Calculation";
        ClientSize = new Size(760, 520);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.FromArgb(255, 247, 232);

        var lblJudul = new Label
        {
            Text = "Cara Bermain Fractional Calculation",
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.FromArgb(196, 77, 35),
            AutoSize = true,
            Location = new Point(28, 22)
        };

        var txtPanduan = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.White,
            Font = new Font("Segoe UI", 14),
            Location = new Point(28, 72),
            Size = new Size(704, 360),
            Text =
                "1. Pilih Level dan Mode Penilaian di Menu Utama:\r\n" +
                "   - Level 1: Penyederhanaan pecahan (1 batang).\r\n" +
                "   - Level 2: Penjumlahan pecahan berbeda penyebut.\r\n" +
                "   - Level 3: Pengurangan pecahan berbeda penyebut.\r\n\r\n" +
                "2. Gunakan tombol IRIS (x2, x3, x4) untuk memotong setiap kotak menjadi bagian lebih kecil tanpa mengubah panjang warna.\r\n\r\n" +
                "3. Gunakan tombol GABUNG (:2, :3, :5) untuk menyatukan kotak agar pecahan menjadi lebih sederhana.\r\n\r\n" +
                "4. Untuk penjumlahan dan pengurangan, samakan dulu jumlah potongan (penyebut) Batang A dan Batang B sebelum menekan tombol Cek Jawaban.\r\n\r\n" +
                "5. Jika langkah belum tepat, baca penjelasan di kotak bawah untuk mengetahui alasannya lalu coba lagi!"
        };

        var btnTutup = new Button
        {
            Text = "Mengerti",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            BackColor = Color.FromArgb(230, 88, 46),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Size = new Size(160, 48),
            Location = new Point(572, 450),
            DialogResult = DialogResult.OK
        };
        btnTutup.FlatAppearance.BorderSize = 0;

        Controls.Add(lblJudul);
        Controls.Add(txtPanduan);
        Controls.Add(btnTutup);
        AcceptButton = btnTutup;
    }
}