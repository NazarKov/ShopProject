using ShopProject.Model.Domain.StickerTemplate;
using System.Drawing;
using System.Drawing.Drawing2D; 

namespace ShopProject.Model.Integration.Printing.Sticker
{
    internal class PrintingStickerService
    {
        public Bitmap Render(StickerTemplate t, StickerData data)
        {
            var bmp = new Bitmap(t.Width, t.Height);
            using var g = Graphics.FromImage(bmp);
            g.Clear(Color.White);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

            foreach (var e in t.Elements)
            {
                switch (e.Type)
                {
                    case ElementType.Rect:
                        g.DrawRectangle(Pens.Black, e.X, e.Y, e.Width, e.Height);
                        break;
                    case ElementType.Line:
                        g.DrawLine(Pens.Black, e.X, e.Y, e.X + e.Width, e.Y);
                        break;
                    case ElementType.Text:
                        DrawText(g, e, Fill(e.Content, data));
                        break;
                    case ElementType.Barcode:
                        DrawBarcode(g, e, Fill(e.Content, data));
                        break;
                }
            }
            return bmp;
        }

        private static string Fill(string template, StickerData d) =>
            (template ?? "")
                .Replace("{Company}", d.Company)
                .Replace("{Name}", d.Name)
                .Replace("{Description}", d.Description)
                .Replace("{Code}", d.Code);

        private static void DrawText(Graphics g, LabelElement e, string text)
        {
            var style = e.Bold ? FontStyle.Bold : FontStyle.Regular;
            using var font = new Font(e.FontName, e.FontSize, style);
            using var fmt = new StringFormat { Alignment = e.Align };
            var rect = new RectangleF(e.X, e.Y, e.Width, e.Height > 0 ? e.Height : font.Height * 2);
            g.DrawString(text, font, Brushes.Black, rect, fmt);
        }

        private static void DrawBarcode(Graphics g, LabelElement e, string code)
        {
            Code128.Draw(g, code, new RectangleF(e.X, e.Y, e.Width, e.Height));
        }
    }
}
