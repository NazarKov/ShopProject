using ShopProject.Services.Integration.Network.WebServerApi.DtoModels.ControlWebServer; 

namespace ShopProject.Services.Modules.Mapping.ControlWebServer
{
    internal static class ApiControlWebServerMappingExtensions
    {
        public static Model.Integration.Monitoring.WebServer.ControlWebServer ToControlWebServer(this ControlWebServerDto item)
        {
            return new Model.Integration.Monitoring.WebServer.ControlWebServer()
            {
                IsEnabled = item.IsEnabled,
                IsEnableDataBase = item.IsEnableDataBase,
            };
        }
    }
}
