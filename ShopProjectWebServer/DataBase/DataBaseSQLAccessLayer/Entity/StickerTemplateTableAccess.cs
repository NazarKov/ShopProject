using Microsoft.EntityFrameworkCore;
using ShopProjectDataBase.Context;
using ShopProjectDataBase.Entities;
using ShopProjectWebServer.DataBase.Interface.EntityInterface; 

namespace ShopProjectWebServer.DataBase.DataBaseSQLAccessLayer.Entity
{
    public class StickerTemplateTableAccess : IStickerTemplateTableAccess
    {
        private readonly ContextDataBase _contextDataBase;

        public StickerTemplateTableAccess(ContextDataBase contextDataBase)
        {
            _contextDataBase = contextDataBase;
        }

        public async Task<StickerTemplateEntity> AddAsync(StickerTemplateEntity item)
        {
            await _contextDataBase.StickerTemplates.AddAsync(item);
            await _contextDataBase.SaveChangesAsync();
            return item;
        }

        public void Delete(StickerTemplateEntity item)
        {
            _contextDataBase.StickerTemplates.Remove(item);
            _contextDataBase.SaveChanges();
        }

        public IEnumerable<StickerTemplateEntity> GetAll()
        {
            return _contextDataBase.StickerTemplates.AsNoTracking();
        }

        public async Task UpdateAsync(StickerTemplateEntity item)
        {
            UpdateFieldSticker(_contextDataBase.StickerTemplates.Find(item.ID), item);
            await _contextDataBase.SaveChangesAsync();
        }

        private void UpdateFieldSticker(StickerTemplateEntity StickerUpdate, StickerTemplateEntity Sticker)
        {
            StickerUpdate.Description = Sticker.Description; 
        }
    }
}
