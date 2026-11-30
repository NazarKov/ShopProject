using System.Text.Json.Serialization;

namespace ShopProjectWebServer.Api.DtoModels.StickerTemplate
{
    public class StickerTemplateDto
    {
        [JsonPropertyName("ID")]
        public int ID { get; set; }
        [JsonPropertyName("Description")]
        public string Description { get; set; } = string.Empty;
    }
}
