using System.Text.Json.Serialization;

namespace ShopProjectWebServer.Api.DtoModels.StickerTemplate
{
    public class CreateStickerTemplateDto
    {
        [JsonPropertyName("Description")]
        public string Description { get; set; } = string.Empty;
    }
}
