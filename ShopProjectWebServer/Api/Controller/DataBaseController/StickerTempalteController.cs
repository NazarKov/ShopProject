using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopProjectWebServer.Api.Common;
using ShopProjectWebServer.Api.DtoModels.ProductUnit;
using ShopProjectWebServer.Api.DtoModels.StickerTemplate;
using ShopProjectWebServer.Services.Modules.Domain.StickerTemplate.Interface; 
using ShopProjectWebServer.Services.Modules.Mapping.StickerTemplate;

namespace ShopProjectWebServer.Api.Controller.DataBaseController
{
    [Route("api/[controller]")]
    [ApiController]
    public class StickerTempalteController : ControllerBase
    {
        private readonly IStickerTemplateService _service;

        public StickerTempalteController(IStickerTemplateService service)
        {
            _service = service;
        }

        [Authorize(AuthenticationSchemes = "ApiAuthorization")]
        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] CreateStickerTemplateDto unit)
        {
            try
            { 
                var result = await _service.AddAsync(unit.ToStickerTemplate());

                if (result.IsSuccess)
                {
                    return Ok(ApiResponse<StickerTemplateDto>.Ok(result.Data.ToStickerTemplateDto()));
                }
                else
                {
                    return Ok(ApiResponse<ProductUnitDto>.Fail(result.ErrorMessage, Enum.Parse<ErrorType>(result.ErrorType.ToString()), Enum.Parse<ErrorSource>(result.Source.ToString())));
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.Fail(ex.Message));
            }
        }


        [Authorize(AuthenticationSchemes = "ApiAuthorization")]
        [HttpPost("Update")]
        public async Task<IActionResult> Update([FromBody] UpdateStickerTemplateDto unit)
        {
            try
            {  
                var result = await _service.UpdateAsync(unit.ToStickerTemplate());

                if (result.IsSuccess)
                {
                    return Ok(ApiResponse<bool>.Ok(true));
                }
                else
                {
                    return Ok(ApiResponse<bool>.Fail(result.ErrorMessage, Enum.Parse<ErrorType>(result.ErrorType.ToString()), Enum.Parse<ErrorSource>(result.Source.ToString())));
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.Fail(ex.Message, ErrorType.Server));
            }
        }
        [Authorize(AuthenticationSchemes = "ApiAuthorization")]
        [HttpPost("Delete")]
        public async Task<IActionResult> Delete([FromBody] int id)
        {
            try
            {
                var result = await _service.Delete(id);
                if (result.IsSuccess)
                {
                    return Ok(ApiResponse<bool>.Ok(true));
                }
                else
                {
                    return Ok(ApiResponse<bool>.Fail(result.ErrorMessage, Enum.Parse<ErrorType>(result.ErrorType.ToString()), Enum.Parse<ErrorSource>(result.Source.ToString())));
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.Fail(ex.Message));
            }
        }
        [Authorize(AuthenticationSchemes = "ApiAuthorization")]
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _service.GetAll();
                if (result.IsSuccess)
                {
                    return Ok(ApiResponse<IEnumerable<StickerTemplateDto>>.Ok(result.Data.ToStickerTemplateDto()));
                }
                else
                {
                    return Ok(ApiResponse<IEnumerable<StickerTemplateDto>>.Fail(result.ErrorMessage, Enum.Parse<ErrorType>(result.ErrorType.ToString()), Enum.Parse<ErrorSource>(result.Source.ToString())));
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.Fail(ex.Message));
            }
        }
    }
}
