using ShopProject.Model.UI.TaxObject;
using ShopProject.Model.UI.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShopProject.Services.Modules.Mapping.SignatureKey;
using ShopProject.Services.Modules.Mapping.UserRole;

namespace ShopProject.Services.Modules.Mapping.User
{
    internal static class UiUserMappingExtensions
    {
        public static Model.Domain.User.User ToUser(this UserModel item)
        {
            var result = new Model.Domain.User.User()
            {
                Status = item.Status,
                AutomaticLogin = item.AutomaticLogin,
                CreatedAt = item.CreatedAt,
                Email = item.Email,
                FullName = item.FullName,
                Login = item.Login,
                ID = item.ID,
                Password = item.Password,
                TIN = item.TIN,
                Token = item.Token,
            };
            if (item.Role!=null)
            {
                result.Role = item.Role.ToUserRole();
            }
            if (item.SignatureKey != null)
            {
                result.SignatureKey = item.SignatureKey.ToSignatureKey();
            }
            return result;
        }
        public static UserModel ToUserModel(this Model.Domain.User.User item)
        {
            var result = new UserModel()
            {
                Status = item.Status,
                AutomaticLogin = item.AutomaticLogin,
                CreatedAt = item.CreatedAt,
                Email = item.Email,
                FullName = item.FullName,
                Login = item.Login,
                ID = item.ID,
                Password = item.Password,
                TIN = item.TIN,
                Token = item.Token,
            };
            if (item.Role != null)
            {
                result.Role = item.Role.ToUserRoleModel();
            }
            if (item.SignatureKey != null)
            {
                result.SignatureKey = item.SignatureKey.ToSignatureKeyModel();
            }
            return result;
        }
        public static IEnumerable<UserModel> ToUserModel(this IEnumerable<Model.Domain.User.User> items)
        {
            var result = new List<UserModel>();
            foreach (var item in items)
            {
                result.Add(ToUserModel(item));
            }
            return result;
        }

        public static IEnumerable<UserSelectItemModel> ToUserSelectItemModel(this IEnumerable<Model.Domain.User.User> items)
        {
            var result = new List<UserSelectItemModel>();
            foreach (var item in items)
            {
                result.Add(new UserSelectItemModel() { User = item.ToUserModel(), IsActive = false });
            }
            return result;
        }
        public static IEnumerable<Model.Domain.User.User> ToUserModel(this IEnumerable<UserSelectItemModel> items)
        {
            var result = new List<Model.Domain.User.User>();
            foreach (var item in items)
            {
                result.Add(item.User.ToUser());
            }
            return result;
        }
    }
}
