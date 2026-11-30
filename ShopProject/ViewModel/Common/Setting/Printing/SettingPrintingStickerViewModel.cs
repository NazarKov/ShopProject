using ShopProject.Controls.MessegeBox.Enum;
using ShopProject.Infrastructure.Mvvm;
using ShopProject.Infrastructure.Mvvm.Interface;
using ShopProject.Model.Domain.Setting;
using ShopProject.Model.Domain.StickerTemplate;
using ShopProject.Model.Integration.Printing.Sticker; 
using ShopProject.Services.Infrastructure.Mediator;
using ShopProject.Services.Integration.Printing;
using ShopProject.Services.Integration.Printing.Interface;
using ShopProject.Services.Modules.Control.Interface;
using ShopProject.Services.Modules.Setting.Interface;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace ShopProject.ViewModel.Common.Setting.Printing
{
    internal class SettingPrintingStickerViewModel : ViewModel<SettingPrintingStickerViewModel> , IViewModelLoadResourse
    {
        private ICommand _saveSettingCommand;
        private ICommand _printTestCheckCommand;

        private ICommand _openSettingStickerPageCommand;
        private readonly ISettingService _settingService;
        private readonly IPrintingStikerService _printingStikerService;
        private readonly IMessageBoxControlService _messageBoxControlService;
        private readonly PrintingStickerService printingStiker;
        public SettingPrintingStickerViewModel(ISettingService settingService,IPrintingStikerService printingStikerService, IMessageBoxControlService messageBoxControlService)
        {
            _settingService  = settingService;
            _printingStikerService = printingStikerService;
            _messageBoxControlService = messageBoxControlService;
            _saveSettingCommand = CreateCommand(SaveSetting);
            _printTestCheckCommand = CreateCommand(PrintTest);
            _openSettingStickerPageCommand = CreateCommand(() => { MediatorService.ExecuteNavigation(ShopProject.Model.Navigation.NavigationButton.RedirectToSettingStickerPage); });
            printingStiker = new PrintingStickerService();
            _printer = new List<string>();
            _selectedPrinter = string.Empty;
            _nameCompany = string.Empty;
            _templatePrinting = new List<string>();
            _selectedTemplate = string.Empty;
            _stiker = new BitmapImage();
        }
        public Task LoadResourse()
        {
            SafeExecute(SetFieldTextBox);
            return Task.CompletedTask;
        }

        private void SetFieldTextBox()
        {
            foreach (string printer in PrinterSettings.InstalledPrinters)
            {
                _printer.Add(printer);
            }

            var setting = _settingService.GetSetting<PrinterStickerSetting>();
            if(setting == null)
            {
                setting = new PrinterStickerSetting();
            }
            NameCompany = setting.NameCompany;
            SelectedPrinter = setting.Printer;

            TemplatePrinting.Add("Стандарт 1");
            SelectedTempalte = TemplatePrinting[0];

            var stiker = printingStiker.Render(StickerTemplate.Default1(), new StickerData() { Company = _nameCompany, Name = "Товар 1", Description = "Опис товару 1", Code = "1234567891234" });
            _stiker = ConvertAndCopyBitmap.BitmapForBitmapImage(stiker);
            //_stiker = _printingStikerService.CreateBarCode(_nameCompany, "Товар 1", "Опис товару 1", "1234567891234");
        }
        private List<string> _printer;
        public List<string> Printer
        {
            get { return _printer; }
            set { _printer = value; OnPropertyChanged(nameof(Printer)); }
        }
        private string _selectedPrinter;
        public string SelectedPrinter
        {
            get { return _selectedPrinter; }
            set { _selectedPrinter = value; OnPropertyChanged(nameof(SelectedPrinter)); }
        }

        private List<string> _templatePrinting;
        public List<string> TemplatePrinting
        {
            get { return _templatePrinting; }
            set { _templatePrinting = value; OnPropertyChanged(nameof(TemplatePrinting));}
        }

        private string _selectedTemplate;
        public string SelectedTempalte
        {
            get { return _selectedTemplate; }
            set { _selectedTemplate = value; OnPropertyChanged(nameof(SelectedTempalte)); }
        }

        private string _nameCompany;
        public string NameCompany
        {
            get { return _nameCompany; }
            set { _nameCompany = value; OnPropertyChanged(nameof(NameCompany)); }
        }

        private BitmapImage _stiker;
        public BitmapImage Stiker
        {
            get { return _stiker; }
            set { _stiker = value;OnPropertyChanged(nameof(Stiker)); }
        }

        public ICommand SaveSettingCommand => _saveSettingCommand;

        private void SaveSetting()
        {
            _settingService.SetSetting<PrinterStickerSetting>(new PrinterStickerSetting() { Printer = SelectedPrinter ,NameCompany = NameCompany });
            _messageBoxControlService.Show("Налаштування збережено", "Успішно", MessageBoxType.Success, "SettingSnadow");
            var stiker = printingStiker.Render(StickerTemplate.Default(), new StickerData() { Company = _nameCompany, Name = "Товар 1", Description = "Опис товару 1", Code = "1234567891234" });
            Stiker = ConvertAndCopyBitmap.BitmapForBitmapImage(stiker);
        } 
        public ICommand PrintTestCheck => _printTestCheckCommand;
        private void PrintTest()
        {
            try
            {

                var printer = _settingService.GetSetting<PrinterStickerSetting>().Printer;

                if (printer == null || printer == string.Empty || printer == " ")
                {
                    throw new Exception("Ви не вказали принтера");
                }
                Image image = new Image();
                image.Source = Stiker;
                PrintDialog printDialog = new PrintDialog();
                printDialog.PrintQueue = new System.Printing.PrintQueue(new System.Printing.PrintServer(), printer);
                if (printDialog.ShowDialog() == true)
                {
                    printDialog.PrintVisual(image, "file");
                } 
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message); 
            }
        }

        public ICommand OpenSettingStickerPage => _openSettingStickerPageCommand;
    }
}
