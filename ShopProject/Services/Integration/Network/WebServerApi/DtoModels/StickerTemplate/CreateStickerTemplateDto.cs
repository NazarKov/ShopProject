using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ShopProject.Services.Integration.Network.WebServerApi.DtoModels.StickerTemplate
{
    public class CreateStickerTemplateDto
    {
        [JsonPropertyName("Description")]
        public string Description { get; set; } = string.Empty;
    }
}
