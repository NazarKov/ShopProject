using ShopProjectDataBase.Entities;
using StickerTemplateModel = ShopProjectWebServer.Models.Domain.StickerTemplate.StickerTemplate;

namespace ShopProjectWebServer.Services.Modules.Mapping.StickerTemplate
{
    public static class StickerTemplateEntityMappingExtensions
    {
        public static StickerTemplateEntity ToStickerTemplateEntiti(this StickerTemplateModel item)
        {
            return new StickerTemplateEntity()
            {
                ID = item.ID,
                Description = item.Description,
            };
        }

        public static StickerTemplateModel ToStickerTemplate(this StickerTemplateEntity item)
        {
            return new StickerTemplateModel()
            {
                ID = item.ID,
                Description = item.Description,
            };
        }

        public static IEnumerable<StickerTemplateModel> ToStickerTemplate(this IEnumerable<StickerTemplateEntity> item) 
        {
            var result = new List<StickerTemplateModel>();
            foreach (var entity in item)
            {
                result.Add(ToStickerTemplate(entity));
            }
            return result;
        }
    }
}
