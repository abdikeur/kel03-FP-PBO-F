using System.Drawing;
using System.Windows.Forms;
using PecahanApp.Logika.Model;

namespace Aplikasi;

public class PanelBatangPecahan : Panel
{
    public string Judul { get; set; } = "Batang";
    public Color WarnaArsir { get; set; } = Color.FromArgb(235, 87, 87);
    public BatangPecahan? Batang { get; private set; }

    public PanelBatangPecahan()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.White;
        BorderStyle = BorderStyle.FixedSingle;
    }

    public void AturBatang(BatangPecahan? batang)
    {
        Batang = batang;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics g = e.Graphics;
        using Font fontJudul = new Font("Segoe UI", 14, FontStyle.Bold);
        using Brush kuasTeks = new SolidBrush(Color.FromArgb(45, 45, 45));

        string teksHeader = Batang != null ? $"{Judul} ({Batang})" : $"{Judul} (-)";
        g.DrawString(teksHeader, fontJudul, kuasTeks, 12, 8);

        Rectangle areaBatang = new Rectangle(12, 42, Width - 24, Height - 56);
        if (areaBatang.Width <= 0 || areaBatang.Height <= 0)
            return;

        if (Batang == null)
        {
            using Pen penaPutus = new Pen(Color.Gray, 2) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash };
            g.DrawRectangle(penaPutus, areaBatang);
            using Font fontKosong = new Font("Segoe UI", 14, FontStyle.Italic);
            g.DrawString("Belum ada hasil", fontKosong, Brushes.Gray, areaBatang.X + 12, areaBatang.Y + 12);
            return;
        }

        int totalKotak = Batang.Penyebut;
        int kotakArsir = Math.Min(Batang.Pembilang, totalKotak);
        float lebarKotak = areaBatang.Width / (float)totalKotak;

        using Brush kuasArsir = new SolidBrush(WarnaArsir);
        using Brush kuasKosong = new SolidBrush(Color.FromArgb(248, 249, 250));
        using Pen penaGaris = new Pen(Color.FromArgb(50, 50, 50), 2);

        for (int i = 0; i < totalKotak; i++)
        {
            float x = areaBatang.X + (i * lebarKotak);
            RectangleF kotak = new RectangleF(x, areaBatang.Y, lebarKotak, areaBatang.Height);
            g.FillRectangle(i < kotakArsir ? kuasArsir : kuasKosong, kotak);
            g.DrawRectangle(penaGaris, kotak.X, kotak.Y, kotak.Width, kotak.Height);
        }
    }
}