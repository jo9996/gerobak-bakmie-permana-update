using System.Drawing;
using System.Windows.Forms;

namespace Mie_Permana
{
    // Helper layout konsisten untuk form MDI child yang di-maximize.
    internal static class FormLayoutHelper
    {
        public const int Margin = 28;
        public const int HeaderTop = 44;
        public const int SubtitleTop = 88;
        public const int ContentTop = 120;

        // Method untuk melakukan operasi AturJudul
        public static void AturJudul(Label lblJ, Label lblS)
        {
            lblJ.Location = new Point(Margin, HeaderTop);
            lblS.Location = new Point(Margin, lblJ.Bottom + 6);
        }

        public static int GetContentTop(Label lblS) => lblS.Bottom + 12;

        // Method untuk melakukan operasi AreaKonten
        public static Rectangle AreaKonten(Form form, int top = ContentTop) =>
            new Rectangle(
                Margin,
                top,
                Math.Max(200, form.ClientSize.Width - Margin * 2),
                Math.Max(120, form.ClientSize.Height - top - Margin));

        // Method untuk melakukan operasi LetakkanKanan
        public static void LetakkanKanan(Control ctrl, Form form, int lebar, int top, int tinggi)
        {
            ctrl.SetBounds(form.ClientSize.Width - Margin - lebar, top, lebar, tinggi);
        }

        public static void LetakkanDuaKolom(
            Control kiri, Control kanan, Form form,
            int lebarKanan, int top, int gap = 16)
        {
            int tinggi = Math.Max(120, form.ClientSize.Height - top - Margin);
            LetakkanKanan(kanan, form, lebarKanan, top, tinggi);
            int lebarKiri = Math.Max(200, form.ClientSize.Width - Margin * 2 - gap - lebarKanan);
            kiri.SetBounds(Margin, top, lebarKiri, tinggi);
        }

        // Menangani event untuk PaintBentukCard
        public static void PaintBentukCard(object? sender, PaintEventArgs e)
        {
            if (sender is Control ctrl)
            {
                using (var pen = new Pen(Color.FromArgb(226, 221, 216), 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, ctrl.Width - 1, ctrl.Height - 1);
                }
            }
        }
    }
}
