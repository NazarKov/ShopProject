using ShopProject.Model.Domain.Operation; 
using ShopProject.Model.Enum;
using ShopProject.Services.Modules.Common; 
using System.Threading.Tasks; 

namespace ShopProject.Services.Modules.Domain.PoinOfSale.SaleMenu.Interface
{
    internal interface IWorkingShiftService
    {
        public Task<OperationResult<string>> OpenShift();
        public Task<OperationResult<string>> DepositAndWithdrawalMoney(decimal cash, TypeOperation typeOperation);
        public Task<OperationResult<string>> CloseShift(); 
        public Model.Domain.WorkingShift.WorkingShiftStatus GetWorkingShiftStatusFromSession(); 
        public Model.Domain.WorkingShift.WorkingShiftStatus GetWorkingShiftStatusFromSetting(); 
        public Task<OperationInfo> GetOperationInfo(int id);
        public Operation GetOperationSession();
        public bool IsTestMode();
        public Task<OperationResult<bool>> PrintLastCheck();
    }
}
