using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ShopProject.Model.Domain.StickerTemplate
{
    internal class StickerTemplate
    {
        [JsonIgnore]
        public int ID;
        public string Name { get; set; } = string.Empty;
        public int Width { get; set; } = 500;
        public int Height { get; set; } = 300;
        public List<LabelElement> Elements { get; set; } = new(); 

        public static StickerTemplate Default() => new()
        {
            Name = "Стандартний",
            Width = 500,
            Height = 300,
            Elements =
             {
                new() { Name ="Rect", Type = ElementType.Rect, X = 20, Y = 20, Width = 460, Height = 260 },
                new() { Name ="LineTop", Type = ElementType.Line, X = 20, Y = 60,  Width = 460 },
                new() { Name ="LineBottom", Type = ElementType.Line, X = 20, Y = 150, Width = 460 },
                new() { Name ="TextCompany", Type = ElementType.Text, X = 20, Y = 30, Width = 460, Content = "{Company}", Align = StringAlignment.Center },
                new() { Name ="TextName", Type = ElementType.Text, X = 30, Y = 70,  Width = 440, Content = "Назва товару : {Name}" },
                new() { Name ="TextDescription", Type = ElementType.Text, X = 30, Y = 100, Width = 440, Content = "Опис товару : {Description}" },
                new() { Name ="Barcode", Type = ElementType.Barcode, X = 30, Y = 160, Width = 440, Height = 90, Content = "{Code}" },
                new() { Name ="TextCode", Type = ElementType.Text, X = 20, Y = 255, Width = 460, Content = "{Code}", Align = StringAlignment.Center },
             }
        };
        public static StickerTemplate Default1() => new()
        {
            Name = "Стандартний",
            Width = 500,
            Height = 300,
            Elements =
             {
                new() { Type = ElementType.Rect, X = 20, Y = 20, Width = 460, Height = 260 }, 
                new() { Type = ElementType.Barcode, X = 30, Y = 180, Width = 440, Height = 90, Content = "{Code}" },
                new() { Type = ElementType.Line , X = 20 , Y =  150 ,Width = 460 },
                new() { Type = ElementType.Line , X = 20 , Y =  170 ,Width = 460 },
                new() { Type = ElementType.Barcode, X = 30, Y = 40, Width = 440, Height = 90, Content = "{Code}" },
             }
        };

        public override string ToString()
        {
            return JsonSerializer.Serialize(this); 
        }
        public static StickerTemplate ToStickerTemplate(string json)
        {
            return JsonSerializer.Deserialize<StickerTemplate>(json);
        }

    }
}
