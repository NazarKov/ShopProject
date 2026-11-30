using ShopProjectDataBase.Entities;
using ShopProjectWebServer.Api.DtoModels.StickerTemplate;
using StickerTemplateModel = ShopProjectWebServer.Models.Domain.StickerTemplate.StickerTemplate;

namespace ShopProjectWebServer.Services.Modules.Mapping.StickerTemplate
{
    public static class StikerTemplateApiMappingExtensions
    {
        public static StickerTemplateModel ToStickerTemplate(this CreateStickerTemplateDto item)
        {
            return new StickerTemplateModel()
            {
                Description = item.Description,
            };
        }
        public static StickerTemplateModel ToStickerTemplate(this UpdateStickerTemplateDto item)
        {
            return new StickerTemplateModel()
            {
                ID = item.ID,
                Description = item.Description,
            };
        }
        public static StickerTemplateModel ToStickerTemplate(this StickerTemplateDto item)
        {
            return new StickerTemplateModel()
            {
                ID = item.ID,
                Description = item.Description,
            };
        }

        public static StickerTemplateDto ToStickerTemplateDto(this StickerTemplateModel item)
        {
            return new StickerTemplateDto()
            {
                ID = item.ID,
                Description = item.Description,
            };
        }
        public static IEnumerable<StickerTemplateDto> ToStickerTemplateDto(this IEnumerable<StickerTemplateModel> items)
        {
            var result = new List<StickerTemplateDto>();
            foreach (var item in items)
            {
                result.Add(ToStickerTemplateDto(item));
            }
            return result;
        }
    }
}
