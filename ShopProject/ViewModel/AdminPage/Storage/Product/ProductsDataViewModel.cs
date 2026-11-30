using ShopProject.Controls.MessegeBox.Enum;
using ShopProject.Controls.Paginator;
using ShopProject.Infrastructure.Mvvm;
using ShopProject.Infrastructure.Mvvm.Command;
using ShopProject.Infrastructure.Mvvm.Interface;
using ShopProject.Model.Domain.Paginator;
using ShopProject.Model.Enum;
using ShopProject.Model.Navigation;
using ShopProject.Model.UI.Product; 
using ShopProject.View.AdminPage.Storage.Product;
using ShopProject.View.AdminPage.Storage.Tools;
using ShopProject.View.Integration.Excel.Export;
using ShopProject.View.Integration.Excel.Import;
using ShopProject.View.Integration.Printing;
using ShopProject.ViewModel.Integration.Printing;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using ShopProject.Services.Infrastructure.Mediator;
using ShopProject.Services.Modules.Common.Interface;
using ShopProject.Services.Modules.Control.Interface;
using ShopProject.Services.Modules.Domain.Product.Interface;
using ShopProject.Services.Modules.Domain.Storage.Interface;
using ShopProject.Services.Modules.Mapping.Product;
using ShopProject.Services.Modules.Common;

namespace ShopProject.ViewModel.AdminPage.Storage.Product
{
    internal class ProductsDataViewModel : ViewModel<ProductsDataViewModel>, IViewModelLoadResourse, IViewModelRefresh
    {
        private readonly ICommand _openCreateProductWindowCommand; 
        private readonly ICommand _updateSizeGridCommand;
        private readonly ICommand _updateProductDataGridViewCommand;
        private readonly ICommand _openDeliveriOfProductCommand;
        private readonly ICommand _openExportProductToExelCommand;
        private readonly ICommand _openImportProductWhichExelCommand;
        private readonly ICommand _searchCommand; 
        private readonly IProductServiсe _productService;
        private readonly IStorageService _storageService;
        private readonly IMessageBoxControlService _messageBoxControlService;
        private readonly IHandlerOperationResultService _handlerOperationResultService;
        private bool _reloadField;
        private bool _isInitialized;
        private bool _isReadyUpdateDataGriedView; 
        public ProductsDataViewModel(IProductServiсe productServiсe, IMessageBoxControlService messageBoxControlService , IStorageService storageService, IHandlerOperationResultService handlerOperationResultService)
        {
            _productService = productServiсe;
            _storageService = storageService;
            _handlerOperationResultService = handlerOperationResultService;
            _productslist = new List<ProductModel>(); 
            _statusProducts = new List<string>();
            _countShowList = new List<string>();
            _paginator = new PaginatorViewModel();
            _messageBoxControlService = messageBoxControlService;
            _statusBarCountProduct = string.Empty;
            _isReadyUpdateDataGriedView = false; 
            _searchItem = string.Empty;
            _shadowVisibility = Visibility.Collapsed; 
            _reloadField = false; 
            _openCreateProductWindowCommand = CreateCommand(() => { ShowWindow(App.Container.GetNewViewWithViewModel<CreateProductView, CreateProductViewModel>()); }); 
            _openDeliveriOfProductCommand = CreateCommand(() => { new DeliveryProductView().Show(); });
            _openExportProductToExelCommand = CreateCommand(() => { new ExportExcelProductView().Show(); });
            _openImportProductWhichExelCommand = CreateCommand(() => { new ImportProductExcelView().Show(); });
            _updateProductDataGridViewCommand = CreateCommandAsync(async () => { _reloadField = false; SearchItem = string.Empty; SelectedStatusProduct = 0; SelectIndexCountShowList = 0; await SetFieldPage(); });
            _updateSizeGridCommand = CreateCommand(UpdateSizes);
            _searchCommand = CreateCommandAsync(DebounceSearch);

            Paginator.Callback = async (int i) => { await UpdateDataGridView(i); };

            MediatorService.AddEventAsync(NavigationButton.ReloadProduct.ToString(), async () =>{ await SafeExecuteAsync(RefreshPage); }); 
        }

        public async Task LoadResourse()
        {
            if (_isInitialized)
            {
                await RefreshAsync();
                return;
            }

            await SafeExecuteAsync(async () =>
            {
                await SetFieldPage();
            });

            _isInitialized = true;
        }

        public async Task RefreshAsync()
        {
            await SafeExecuteAsync(async () =>
            {
                await RefreshPage();
            });
        }

        private string _searchItem;
        public string SearchItem
        {
            get { return _searchItem; }
            set { _searchItem = value; OnPropertyChanged(nameof(SearchItem)); if (_reloadField) { SearchCommand.Execute(null); } }
        }

        private PaginatorViewModel _paginator;
        public PaginatorViewModel Paginator
        {
            get { return _paginator; }
            set { _paginator = value; OnPropertyChanged(nameof(Paginator)); }
        }

        private List<string> _countShowList;
        public List<string> CountShowList
        {
            get { return _countShowList; }
            set { _countShowList = value; OnPropertyChanged(nameof(CountShowList)); }
        }

        private int _selectIndexCountShowList;
        public int SelectIndexCountShowList
        {
            get { return _selectIndexCountShowList; }
            set
            {
                _selectIndexCountShowList = value; OnPropertyChanged(nameof(SelectIndexCountShowList));
                if (_reloadField)
                { 
                    _= UpdateDataGridView();
                }
            }
        }

        private List<ProductModel>? _productslist;
        public List<ProductModel>? ProductList
        {
            get { return _productslist; }
            set { _productslist = value; OnPropertyChanged(nameof(ProductList)); }
        }

        private List<string> _statusProducts;
        public List<string> StatusProducts
        {
            get { return _statusProducts; }
            set { _statusProducts = value; OnPropertyChanged(nameof(StatusProducts)); }
        }

        private int _selectedStatusProduct;
        public int SelectedStatusProduct
        {
            get { return _selectedStatusProduct; }
            set
            {
                _selectedStatusProduct = value; OnPropertyChanged(nameof(SelectedStatusProduct));
                if (_reloadField)
                {
                    _= UpdateDataGridView();
                }
            }
        }
        private int _heigth;
        public int Heigth
        {
            get { return _heigth; }
            set { _heigth = value; OnPropertyChanged(nameof(Heigth)); }
        }

        private string _statusBarCountProduct;
        public string StatusBarCountProduct
        {
            get { return _statusBarCountProduct; }
            set { _statusBarCountProduct = value; OnPropertyChanged(nameof(StatusBarCountProduct)); }
        }

        private Visibility _shadowVisibility;
        public Visibility ShadowVisibility
        {
            get { return _shadowVisibility; }
            set { _shadowVisibility = value; OnPropertyChanged(nameof(ShadowVisibility)); }
        } 
        private ICommand? _lostfocusCommand;
        public ICommand? LostFocusCommand
        {
            get { return _lostfocusCommand; }
            set { _lostfocusCommand = value; OnPropertyChanged(nameof(LostFocusCommand)); }
        }

        public async Task SetFieldPage()
        { 
            SetComboBox();
            SetFielComboBoxTypeStatusProduct();
            await SetFiledStatusBar();
            await SetFieldDataGridView(int.Parse(CountShowList.ElementAt(SelectIndexCountShowList)), 1, true); 
            _reloadField = true;
        } 
        public async Task RefreshPage()
        {
            await SetFiledStatusBar();
            await UpdateDataGridView(Paginator.SelectIndexButton,true); 
        }

        private void SetComboBox()
        {
            var setting = _storageService.GetSetting();
            if (CountShowList.Count == 0)
            {
                CountShowList = setting.CountShowList;
            }
            SelectIndexCountShowList = setting.SelectIndexCountShowList;
        }

        private void SetFielComboBoxTypeStatusProduct()
        {
            if (StatusProducts.Count == 0)
            {
                StatusProducts = new List<string>(ProductStatusModel.GetProductStatusForStorage()); 
            }
            SelectedStatusProduct = 0;
        }

        private async Task SetFiledStatusBar()
        {
            var result = await _productService.GetProductStatistics();
            if (result.IsSuccess)
            {
                if (result.Data != null)
                {
                    StatusBarCountProduct = $"Кількість товарів: {result.Data.CountProductAllStatus}   " +
                                       $"Кількість товарів в наявності: {result.Data.CountProductInStockStatus}  " +
                                       $"Кількість товарів не в наявносіть: {result.Data.CountProductOutStockStatus}  " +
                                       $"Кількксть товарів в архіві: {result.Data.CountProductArchivedStauts}  ";
                }
            }
            else
            {
                await _handlerOperationResultService.CheckOperaionResultErrorStatus(result);
            }
            
        }

        private async Task SetFieldDataGridView(int countCoulmn, int page = 1, bool reloadbutton = true)
        {
            var result = await _productService.GetPageColumn(page, countCoulmn, Enum.Parse<TypeStatusProduct>(Enum.GetNames(typeof(TypeStatusProduct)).ToList().ElementAt(SelectedStatusProduct)));
            if (result.IsSuccess)
            {
                if (result.Data != null)
                {
                    if (reloadbutton)
                    {

                        if (result.Data.Pages == 0)
                        {
                            Paginator.CountButton = 1;
                        }
                        else
                        { 
                            Paginator.CountButton = result.Data.Pages;
                        }
                    }
                    if (result.Data.Data != null)
                    {
                        ProductList = result.Data.Data.ToProductModel().ToList();
                    }
                } 
                _isReadyUpdateDataGriedView = true;
            }
            else
            {
               await _handlerOperationResultService.CheckOperaionResultErrorStatus(result);
            }
        }

        private async Task UpdateDataGridView(int page = 1,bool reloadbutton = false)
        { 
            if (_isReadyUpdateDataGriedView)
            {
                if (ProductList != null && ProductList.Count > 0)
                {
                    ProductList.Clear();
                }
                int countCoulmn = int.Parse(CountShowList.ElementAt(SelectIndexCountShowList));
                if (_searchItem == string.Empty && _searchItem == "")
                {
                    if (page == 1)
                    {
                        await SetFieldDataGridView(countCoulmn, page);
                    }
                    else
                    {
                        await SetFieldDataGridView(countCoulmn, page, reloadbutton);
                    }
                }
                else
                {
                    await SearchByNameAndByBarCode(countCoulmn, page);
                }
            }
        }

        public ICommand SearchCommand => _searchCommand;

        private CancellationTokenSource? _searchCts;
        private async Task DebounceSearch()
        {
            _searchCts?.Cancel();
            _searchCts = new CancellationTokenSource();

            try
            {
                await Task.Delay(2000, _searchCts.Token); 
                await SafeExecuteAsync(async () =>
                {
                    await UpdateDataGridView(Paginator.SelectIndexButton, true);
                });
            }
            catch (TaskCanceledException) { }
        }  

        private async Task SearchByNameAndByBarCode(int countColumn, int page)
        {
            var result = new OperationResult<Paginator<ShopProject.Model.Domain.Product.Product,TypeStatusProduct>>();

            _searchItem = _productService.RemoveSeparatorBarCode(_searchItem);

            if (Regex.Matches(_searchItem, "[0-9]").Count == _searchItem.Length)
            {
                result = (await _productService.SearchByBarCode(_searchItem,page, countColumn,
                    Enum.Parse<TypeStatusProduct>(Enum.GetNames(typeof(TypeStatusProduct)).ToList().ElementAt(SelectedStatusProduct))));
            }
            else
            {
                result = await _productService.SearchByName(_searchItem, page, countColumn,
                    Enum.Parse<TypeStatusProduct>(Enum.GetNames(typeof(TypeStatusProduct)).ToList().ElementAt(SelectedStatusProduct)));
            }
            if (result.IsSuccess)
            {
                if (result.Data != null&&result.Data.Data != null)
                {
                    if (result.Data.Data.Count() > 0 & result.Data.Pages == 0)
                    {
                        Paginator.CountButton = 1;
                    }
                    else
                    {
                        Paginator.CountButton = result.Data.Pages;
                    }
                    ProductList = result.Data.Data.ToProductModel().ToList();
                } 
            }
            else
            {
                await _handlerOperationResultService.CheckOperaionResultErrorStatus(result);
                ProductList = new List<ProductModel>();
                Paginator.CountButton = 0;
            } 
        }


        public ICommand UpdateProductCommand { get => CreateCommandParameterAsync<object>(UpdateProduct); }
        private async Task UpdateProduct(object parameter)
        {

            var products = new List<ShopProject.Model.Domain.Product.Product>();
            if (parameter != null) 
                products = _productService.ContertIListToList((IList)parameter);

            if (products.Count == 1)
            {
                    _productService.SetProductOnSession(products[0]);
                var windwow = App.Container.GetNewViewWithViewModel<UpdateProductView, UpdateProductViewModel>();
                windwow.ShowDialog();
                await RefreshPage();
            } 
            else if (products.Count > 0)
            {
                _productService.SetProductsOnSession(products.ToList());
                var windwow = App.Container.GetNewViewWithViewModel<UpdateProductRangeView, UpdateProductRangeViewModel>();
                windwow.ShowDialog();
                await RefreshPage();
            }

            if (products.Count == 0)
            {
                await _messageBoxControlService.Show("Ви не обрали елемент.", "Warninng", MessageBoxType.Warning, "StorageSnadow");
            } 
        }

        public ICommand AddProductArhiveCommand { get => CreateCommandParameterAsync<object>(AddProductArhive); }
        private async Task AddProductArhive(object parameter)
        {  
            var products = new List<ShopProject.Model.Domain.Product.Product>();
            if (parameter != null)
            {
                products = _productService.ContertIListToList((IList)parameter);
                if (products.Count == 1)
                {
                    if (await _messageBoxControlService.Show("Перенести?.", "Informations", MessageBoxType.Question, "StorageSnadow"))
                    {
                        var item = products[0];
                        var result = await _productService.UpdateParameter(nameof(item.Status), TypeStatusProduct.Archived, item);
                        if (result.IsSuccess)
                        {
                            await RefreshPage();
                            await _messageBoxControlService.Show("Товар перенесено в архів.", "Informations", MessageBoxType.Success, "StorageSnadow"); 
                        }
                        else
                        { 
                            await _messageBoxControlService.Show(await _handlerOperationResultService.CheckOperaionResultErrorStatus(result), "Error", MessageBoxType.Error, "StorageSnadow"); 
                        } 
                    }
                }
                else if(products.Count > 1)
                {
                    if (await _messageBoxControlService.Show("Перенести?.", "Informations", MessageBoxType.Question, "StorageSnadow"))
                    { 
                        var result = await _productService.UpdateParameterRange("Status", TypeStatusProduct.Archived, products);
                        if (result.IsSuccess)
                        {
                            await RefreshPage();
                            await _messageBoxControlService.Show("Товар перенесено в архів.", "Informations", MessageBoxType.Success, "StorageSnadow");
                        }
                        else
                        { 
                            await _messageBoxControlService.Show(await _handlerOperationResultService.CheckOperaionResultErrorStatus(result), "Error", MessageBoxType.Error, "StorageSnadow");
                        }
                    }
                }
                else
                {
                    await _messageBoxControlService.Show("Ви не обрали елемент.", "Warninng", MessageBoxType.Warning, "StorageSnadow");
                }
            }
        }

        public ICommand AddOutOfStockProductCommand { get => new DelegateParameterCommandAsync<object>(AddOutOfStockProduct); }
        private async Task AddOutOfStockProduct(object parameter)
        { 
            var products = new List<ShopProject.Model.Domain.Product.Product>();
            if (parameter != null)
            {
                products = _productService.ContertIListToList((IList)parameter);
                if (products.Count == 1)
                {
                    if (await _messageBoxControlService.Show("Перенести?.", "Informations", MessageBoxType.Question, "StorageSnadow"))
                    {
                        var item = products[0];
                        var result = await _productService.UpdateParameter(nameof(item.Status), TypeStatusProduct.OutStock, item);
                        if (result.IsSuccess)
                        {
                            await RefreshPage();
                            await _messageBoxControlService.Show("Товар перенесено.", "Informations", MessageBoxType.Success, "StorageSnadow");
                        }
                        else
                        { 
                            await _messageBoxControlService.Show(await _handlerOperationResultService.CheckOperaionResultErrorStatus(result), "Error", MessageBoxType.Error, "StorageSnadow");
                        }
                    }
                }
                else if (products.Count > 1)
                {
                    if (await _messageBoxControlService.Show("Перенести?.", "Informations", MessageBoxType.Question, "StorageSnadow"))
                    {
                        var result = await _productService.UpdateParameterRange("Status", TypeStatusProduct.OutStock, products);
                        if (result.IsSuccess)
                        {
                            await RefreshPage();
                            await _messageBoxControlService.Show("Товар перенесено.", "Informations", MessageBoxType.Success, "StorageSnadow");
                        }
                        else
                        { 
                            await _messageBoxControlService.Show(await _handlerOperationResultService.CheckOperaionResultErrorStatus(result), "Error", MessageBoxType.Error, "StorageSnadow");
                        }
                    }
                }
                else
                {
                    await _messageBoxControlService.Show("Ви не обрали елемент.", "Warninng", MessageBoxType.Warning, "StorageSnadow");
                }
            }
        }

        public ICommand OpenWindoiwCreateStikerCommand { get => CreateCommandParameter<object>(ShowWindowCreateStikerCommand); }
        private void ShowWindowCreateStikerCommand(object parameter)
        {
            var products = new List<ShopProject.Model.Domain.Product.Product>();
            if (parameter != null)
                products = _productService.ContertIListToList((IList)parameter);

            if (products.Count == 1)
            {
                _productService.SetProductOnSession(products[0]);
                ShowWindow(App.Container.GetNewViewWithViewModel<StickerPrintView, StickerPrintViewModel>()); 
            }
            else
            {
                _messageBoxControlService.Show("Ви не обрали елемент.", "Warninng", MessageBoxType.Warning, "StorageSnadow");
            }
        }

        public ICommand UpdateSizeCommand => _updateSizeGridCommand;

        private void UpdateSizes()
        {
            Heigth = (int)Application.Current.MainWindow.ActualHeight - 280;
        } 

        public ICommand UpdateProductDataGridView => _updateProductDataGridViewCommand;
        public ICommand OpenCreateProductWindowCommand => _openCreateProductWindowCommand; 
        public ICommand OpenDeliveriOfProductCommand => _openDeliveriOfProductCommand;
        public ICommand OpenExportProductToExelCommand => _openExportProductToExelCommand;
        public ICommand OpenImportProductWhichExelCommand => _openImportProductWhichExelCommand; 
    }
} 
