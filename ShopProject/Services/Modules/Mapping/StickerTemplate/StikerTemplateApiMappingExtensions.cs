using ShopProject.Services.Integration.Network.WebServerApi.DtoModels.StickerTemplate;
using System.Collections.Generic;
using StickerTemplateModel = ShopProject.Model.Domain.StickerTemplate.StickerTemplate;

namespace ShopProject.Services.Modules.Mapping.StickerTemplate
{
    internal static class StikerTemplateApiMappingExtensions
    {
        public static CreateStickerTemplateDto ToCreateStickerTemplate(this StickerTemplateModel item)
        {
            return new CreateStickerTemplateDto()
            {
                Description = item.ToString(),
            };
        }
        public static UpdateStickerTemplateDto ToUpdateStickerTemplate(this StickerTemplateModel item)
        {
            return new UpdateStickerTemplateDto()
            {
                ID = item.ID,
                Description = item.ToString(),
            };
        }
        public static StickerTemplateModel ToStickerTemplate(this StickerTemplateDto item)
        {
            var sticker = StickerTemplateModel.ToStickerTemplate(item.Description);  
            return new StickerTemplateModel()
            {
                ID = item.ID,
                Elements = sticker.Elements,
                Height = sticker.Height,
                Name = sticker.Name,
                Width = sticker.Width,
            };
        }
        public static IEnumerable<StickerTemplateModel> ToStickerTemplate(this IEnumerable<StickerTemplateDto> items)
        {
            var result = new List<StickerTemplateModel>();
            foreach (var item in items)
            {
                result.Add(ToStickerTemplate(item));
            }
            return result;
        }

    }
}
