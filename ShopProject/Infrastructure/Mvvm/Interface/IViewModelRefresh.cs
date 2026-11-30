using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopProject.Infrastructure.Mvvm.Interface
{
    internal interface IViewModelRefresh
    {
        Task RefreshAsync();
    }
}
