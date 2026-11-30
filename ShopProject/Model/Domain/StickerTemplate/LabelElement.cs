using System.Drawing;

namespace ShopProject.Model.Domain.StickerTemplate
{
    internal class LabelElement
    {
        public string Name { get; set; } = string.Empty;
        public ElementType Type { get; set; }
        public float X { get; set; }         
        public float Y { get; set; }
        public float Width { get; set; }
        public float Height { get; set; }

        public string Content { get; set; } = string.Empty;  
        public string FontName { get; set; } = "Verdana";
        public float FontSize { get; set; } = 12;
        public bool Bold { get; set; }
        public StringAlignment Align { get; set; } = StringAlignment.Near;
    }
}
