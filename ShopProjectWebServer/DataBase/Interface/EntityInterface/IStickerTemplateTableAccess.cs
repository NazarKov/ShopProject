using ShopProjectDataBase.Entities;

namespace ShopProjectWebServer.DataBase.Interface.EntityInterface
{
    public interface IStickerTemplateTableAccess
    {
        Task<StickerTemplateEntity> AddAsync(StickerTemplateEntity item);
        Task UpdateAsync(StickerTemplateEntity item);
        void Delete(StickerTemplateEntity item);
        IEnumerable<StickerTemplateEntity> GetAll();
    }
}
