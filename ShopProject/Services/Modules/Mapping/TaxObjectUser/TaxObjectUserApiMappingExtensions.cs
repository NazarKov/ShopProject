using ShopProject.Services.Integration.Network.WebServerApi.DtoModels.TaxObjectUser;
using ShopProject.Services.Modules.Mapping.OperationRecorder;
using ShopProject.Services.Modules.Mapping.TaxObject;
using ShopProject.Services.Modules.Mapping.User;
using ShopProject.Services.Modules.Mapping.UserRole;
using System.Collections.Generic;

namespace ShopProject.Services.Modules.Mapping.TaxObjectUser
{
    internal static class TaxObjectUserApiMappingExtensions
    {
        public static Model.Domain.TaxObjectUser.TaxObjectUser ToTaxObjectUser(this TaxObjectUserDto item,IEnumerable<Model.Domain.UserRole.UserRole> userRole)
        {
            var result = new Model.Domain.TaxObjectUser.TaxObjectUser()
            {
                ID = item.ID,
            };
            if (item.TaxObject != null)
            {
                result.TaxObject = item.TaxObject.ToTaxObject();
                if (item.OperationRecorder != null)
                {
                    result.OperationRecorders = item.OperationRecorder.ToOperationRecorder();
                }
            }
            if (item.User != null)
            {
                result.User = item.User.ToUser(userRole.ToUserRoleDto());
            }
            return result;
        }

        public static IEnumerable<Model.Domain.TaxObjectUser.TaxObjectUser> ToTaxObjectUser(this IEnumerable<TaxObjectUserDto> items, IEnumerable<Model.Domain.UserRole.UserRole> userRole)
        {
            var result = new List<Model.Domain.TaxObjectUser.TaxObjectUser>();
            foreach (var item in items)
            {
                result.Add(ToTaxObjectUser(item, userRole));
            }
            return result;
        }
    }
}
