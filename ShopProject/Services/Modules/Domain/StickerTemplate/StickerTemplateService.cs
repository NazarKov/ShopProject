using ShopProject.Services.Integration.Network.WebServerApi.Interface;
using ShopProject.Services.Modules.Common;
using ShopProject.Services.Modules.Domain.StickerTemplate.Interface;
using ShopProject.Services.Modules.Mapping.OperaionResult;
using ShopProject.Services.Modules.Mapping.StickerTemplate; 
using System.Collections.Generic;
using System.Threading.Tasks;
using StickerTemplateModel = ShopProject.Model.Domain.StickerTemplate.StickerTemplate;

namespace ShopProject.Services.Modules.Domain.StickerTemplate
{
    internal class StickerTemplateService : IStickerTemplateService
    {
        private IMainWebServerService _webServerService;

        public StickerTemplateService(IMainWebServerService webServerService) 
        {
            _webServerService = webServerService;
        }

        public async Task<OperationResult<StickerTemplateModel>> Add(StickerTemplateModel item)
        {
            var response = (await _webServerService.DataBase.StickerTemplateController.Add(item.ToCreateStickerTemplate())).ToOperationResult();
          
            return new OperationResult<StickerTemplateModel>()
            {
                Source = response.Source,
                Status = response.Status,
                Data = response.Data.ToStickerTemplate(),
                ErrorMessage = response.ErrorMessage,
                ErrorType = response.ErrorType,
                ValidationErrors = response.ValidationErrors,
            };
        }


        public async Task<OperationResult<IEnumerable<StickerTemplateModel>>> GetAll()
        {
            var response = (await _webServerService.DataBase.StickerTemplateController.GetAll()).ToOperationResult();

            return new OperationResult<IEnumerable<StickerTemplateModel>>()
            {
                Source = response.Source,
                Status = response.Status,
                Data = response.Data.ToStickerTemplate(),
                ErrorMessage = response.ErrorMessage,
                ErrorType = response.ErrorType,
                ValidationErrors = response.ValidationErrors,
            };

        }

    }
}
