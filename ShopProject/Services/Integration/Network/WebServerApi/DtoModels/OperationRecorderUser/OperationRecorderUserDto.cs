using ShopProject.Services.Integration.Network.WebServerApi.DtoModels.OperationRecorder;
using ShopProject.Services.Integration.Network.WebServerApi.DtoModels.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ShopProject.Services.Integration.Network.WebServerApi.DtoModels.OperationRecorderUser
{
    public class OperationRecorderUserDto
    {
        [JsonPropertyName("User")]
        public UserDto? User { get; set; }
        [JsonPropertyName("OpertionsRecorders")]
        public IEnumerable<OperationRecorderDto>? OpertionsRecorders { get; set; }
    }
}
