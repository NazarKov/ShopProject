using ShopProjectWebServer.Services.Common;
using StickerTemplateModel = ShopProjectWebServer.Models.Domain.StickerTemplate.StickerTemplate;

namespace ShopProjectWebServer.Services.Modules.Domain.StickerTemplate.Interface
{
    public interface IStickerTemplateService
    {
        public Task<OperationResult<StickerTemplateModel>> AddAsync(StickerTemplateModel item);
        public Task<OperationResult<bool>> UpdateAsync(StickerTemplateModel item);
        public Task<OperationResult<bool>> Delete(int item);
        public Task<OperationResult<IEnumerable<StickerTemplateModel>>> GetAll();
    }
}
