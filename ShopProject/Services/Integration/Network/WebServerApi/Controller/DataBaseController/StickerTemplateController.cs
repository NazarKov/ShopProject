using ShopProject.Services.Integration.Network.WebServerApi.Common;
using ShopProject.Services.Integration.Network.WebServerApi.DtoModels.StickerTemplate;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ShopProject.Services.Integration.Network.WebServerApi.Controller.DataBaseController
{
    public class StickerTemplateController
    {
        private HttpClient _httpClient;
        public StickerTemplateController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ApiResponse<StickerTemplateDto>> Add(CreateStickerTemplateDto item)
        {
            var content = JsonSerializer.Serialize(item);
            HttpContent httpContent = new StringContent(content, Encoding.UTF8, "application/json");
            return await SendHttpRequest.SendAsync<StickerTemplateDto>(() => _httpClient.PostAsync($"/api/StickerTempalte/Add", httpContent));
        }

        public async Task<ApiResponse<bool>> Update(UpdateStickerTemplateDto item)
        {
            var content = JsonSerializer.Serialize(item);
            HttpContent httpContent = new StringContent(content, Encoding.UTF8, "application/json");
            return await SendHttpRequest.SendAsync<bool>(() => _httpClient.PostAsync($"/api/StickerTempalte/Update", httpContent));
        }

        public async Task<ApiResponse<bool>> Delete(int id)
        {
            var content = JsonSerializer.Serialize(id.ToString());
            HttpContent httpContent = new StringContent(content, Encoding.UTF8, "application/json");
            return await SendHttpRequest.SendAsync<bool>(() => _httpClient.PostAsync($"/api/StickerTempalte/Delete", httpContent));
        }

        public async Task<ApiResponse<IEnumerable<StickerTemplateDto>>> GetAll()
        {
            return await SendHttpRequest.SendAsync<IEnumerable<StickerTemplateDto>>(() => _httpClient.GetAsync($"/api/StickerTempalte/GetAll"));
        }
    }
}
