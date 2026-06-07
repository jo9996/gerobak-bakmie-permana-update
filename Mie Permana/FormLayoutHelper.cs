using System.Drawing;
using System.Windows.Forms;

namespace Mie_Permana
{
    /// <summary>Helper layout konsisten untuk form MDI child yang di-maximize.</summary>
    internal static class FormLayoutHelper
    {
        public const int Margin = 28;
        public const int HeaderTop = 14;
        public const int SubtitleTop = 58;
        public const int ContentTop = 90;

        public static void AturJudul(Label lblJ, Label lblS)
        {
            lblJ.Location = new Point(Margin, HeaderTop);
            lblS.Location = new Point(Margin, SubtitleTop);
        }

        public static Rectangle AreaKonten(Form form, int top = ContentTop) =>
            new Rectangle(
                Margin,
                top,
                Math.Max(200, form.ClientSize.Width - Margin * 2),
                Math.Max(120, form.ClientSize.Height - top - Margin));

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
    }
}
