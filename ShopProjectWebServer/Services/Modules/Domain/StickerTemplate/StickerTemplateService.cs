using ShopProjectWebServer.DataBase.Interface;
using ShopProjectWebServer.Services.Common;
using ShopProjectWebServer.Services.Common.Enum;
using ShopProjectWebServer.Services.Modules.Domain.StickerTemplate.Interface;
using ShopProjectWebServer.Services.Modules.Mapping.StickerTemplate;
using StickerTemplateModel = ShopProjectWebServer.Models.Domain.StickerTemplate.StickerTemplate;
namespace ShopProjectWebServer.Services.Modules.Domain.StickerTemplate
{
    public class StickerTemplateService : IStickerTemplateService
    {
        private readonly IDataBaseService _dataBaseService;
        public StickerTemplateService(IDataBaseService dataBaseService)
        {
            _dataBaseService = dataBaseService;
        }
        public async Task<OperationResult<StickerTemplateModel>> AddAsync(StickerTemplateModel item)
        {
            try
            {
                var result = await _dataBaseService.DataBaseAccess.StickerTemplatesTable.AddAsync(item.ToStickerTemplateEntiti());
                return OperationResult<StickerTemplateModel>.Success(result.ToStickerTemplate());
            }
            catch(Exception ex)
            {
                return OperationResult<StickerTemplateModel>.Fail(ex.Message, ErrorType.Server, ErrorSource.Database);
            }
        }

        public async Task<OperationResult<bool>> Delete(int id)
        {
            try
            {
                _dataBaseService.DataBaseAccess.StickerTemplatesTable.Delete(new ShopProjectDataBase.Entities.StickerTemplateEntity() { ID = id});
                return OperationResult<bool>.Success(true);
            }
            catch (Exception ex) 
            {
                return OperationResult<bool>.Fail(ex.Message, ErrorType.Server, ErrorSource.Database);
            }
        }

        public async Task<OperationResult<IEnumerable<StickerTemplateModel>>> GetAll()
        {
            try
            {
                var result = _dataBaseService.DataBaseAccess.StickerTemplatesTable.GetAll();
                return OperationResult<IEnumerable<StickerTemplateModel>>.Success(result.ToStickerTemplate());
            }
            catch (Exception ex)
            {
                return OperationResult<IEnumerable<StickerTemplateModel>>.Fail(ex.Message, ErrorType.Server, ErrorSource.Database);
            }
        }

        public async Task<OperationResult<bool>> UpdateAsync(StickerTemplateModel item)
        {
            try
            {
                await _dataBaseService.DataBaseAccess.StickerTemplatesTable.UpdateAsync(item.ToStickerTemplateEntiti());
                return OperationResult<bool>.Success(true);
            }
            catch (Exception ex) 
            {
                return OperationResult<bool>.Fail(ex.Message, ErrorType.Server, ErrorSource.Database);
            }
        }
    }
}
