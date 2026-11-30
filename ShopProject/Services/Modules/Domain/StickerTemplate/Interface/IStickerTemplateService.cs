
using ShopProject.Services.Modules.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StickerTemplateModel = ShopProject.Model.Domain.StickerTemplate.StickerTemplate;

namespace ShopProject.Services.Modules.Domain.StickerTemplate.Interface
{
    internal interface IStickerTemplateService
    {
        public Task<OperationResult<StickerTemplateModel>> Add(StickerTemplateModel item);
        public Task<OperationResult<IEnumerable<StickerTemplateModel>>> GetAll();
    }
}
