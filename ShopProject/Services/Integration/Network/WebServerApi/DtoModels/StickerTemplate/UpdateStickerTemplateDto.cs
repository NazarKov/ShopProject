using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ShopProject.Services.Integration.Network.WebServerApi.DtoModels.StickerTemplate
{
    public class UpdateStickerTemplateDto
    {
        [JsonPropertyName("ID")]
        public int ID { get; set; }
        [JsonPropertyName("Description")]
        public string Description { get; set; } = string.Empty;
    }
}
