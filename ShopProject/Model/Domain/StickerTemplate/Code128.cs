using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;

namespace ShopProject.Model.Domain.StickerTemplate
{
    public static class Code128
    {
        // Ширини елементів (смуга, пробіл, смуга, ...) для значень 0..105
        private static readonly string[] Patterns =
        {
        "212222","222122","222221","121223","121322","131222","122213","122312","132212","221213",
        "221312","231212","112232","122132","122231","113222","123122","123221","223211","221132",
        "221231","213212","223112","312131","311222","321122","321221","312212","322112","322211",
        "212123","212321","232121","111323","131123","131321","112313","132113","132311","211313",
        "231113","231311","112133","112331","132131","113123","113321","133121","313121","211331",
        "231131","213113","213311","213131","311123","311321","331121","312113","312311","332111",
        "314111","221411","431111","111224","111422","121124","121421","141122","141221","112214",
        "112412","122114","122411","142112","142211","241211","221114","413111","241112","134111",
        "111242","121142","121241","114212","124112","124211","411212","421112","421211","212141",
        "214121","412121","111143","111341","131141","114113","114311","411113","411311","113141",
        "114131","311141","411131","211412","211214","211232"
    };

        private const string Stop = "2331112";
        private const int StartB = 104;

        /// <summary>Повертає рядок ширин елементів: перший - смуга, далі пробіл, смуга...</summary>
        public static string GetWidths(string text)
        {
            var values = new List<int> { StartB };
            foreach (char c in text)
            {
                if (c < 32 || c > 126)
                    throw new ArgumentException($"Символ '{c}' не підтримується в Code 128 (набір B).");
                values.Add(c - 32);
            }

            int sum = StartB;
            for (int i = 1; i < values.Count; i++)
                sum += values[i] * i;
            values.Add(sum % 103);                       // контрольна сума

            var sb = new StringBuilder();
            foreach (int v in values) sb.Append(Patterns[v]);
            sb.Append(Stop);
            return sb.ToString();
        }

        public static void Draw(Graphics g, string text, RectangleF area)
        {
            string widths = GetWidths(text);
            int totalModules = widths.Sum(ch => ch - '0');

            const int quietZone = 10;                    // вільні поля з боків, у модулях
            int moduleWidth = Math.Max(1, (int)(area.Width / (totalModules + 2 * quietZone)));

            float x = area.X + (area.Width - totalModules * moduleWidth) / 2f;
            bool isBar = true;

            var oldSmoothing = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.None;        // чіткі краї смуг, без згладжування

            foreach (char ch in widths)
            {
                float w = (ch - '0') * moduleWidth;
                if (isBar)
                    g.FillRectangle(Brushes.Black, x, area.Y, w, area.Height);
                x += w;
                isBar = !isBar;
            }

            g.SmoothingMode = oldSmoothing;
        }
    }
}
