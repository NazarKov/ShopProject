using ShopProject.Infrastructure.Mvvm;
using ShopProject.Infrastructure.Mvvm.Interface;
using ShopProject.Model.Domain.StickerTemplate;
using ShopProject.Model.Integration.Printing.Sticker; 
using ShopProject.Services.Infrastructure.Mediator;
using ShopProject.Services.Integration.Printing;
using ShopProject.Services.Modules.Domain.StickerTemplate.Interface;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace ShopProject.ViewModel.Common.Setting.Printing.Sticker
{
    internal class SettingStickerViewModel : ViewModel<SettingStickerViewModel> , IViewModelLoadResourse
    {
        private readonly PrintingStickerService printingStiker;
        private ICommand _exitPageCommand;
        private IStickerTemplateService _stickerTemplateService;

        private bool _isloadPage = false;
        public SettingStickerViewModel(IStickerTemplateService stickerTemplateService) 
        {
            _stickerTemplateService = stickerTemplateService; 
            
            _exitPageCommand = CreateCommand(() => { MediatorService.ExecuteNavigation(ShopProject.Model.Navigation.NavigationButton.ExitSettingStickerPage);});
            printingStiker = new PrintingStickerService();

            _templateStikersString = new List<string>();
            _templateSticker = new List<StickerTemplate>();
            _selectTemplateStikers = 0;
            _template = StickerTemplate.Default();
            _sticker = new BitmapImage();
            _parametersElement = new Dictionary<string, object>();
            _visibleParametersElement = Visibility.Collapsed;
            _nameElement = string.Empty;
            _selectTab = 0;
            _isloadPage = false; 
        } 
        public async Task LoadResourse()
        {
            await SetFieldPage();
        }

        private List<string> _templateStikersString;
        public List<string> TemplateStikersString
        {
            get { return _templateStikersString; }
            set { _templateStikersString = value; OnPropertyChanged(nameof(TemplateStikersString)); }
        }
        private int _selectTemplateStikers;
        public int SelectTemplateStikers
        {
            get { return _selectTemplateStikers; }
            set 
            {
                _selectTemplateStikers = value; 
                if (_isloadPage) 
                {
                    ChangeShowShicker();
                } 
                OnPropertyChanged(nameof(SelectTemplateStikers)); 
            }
        } 
        private List<StickerTemplate> _templateSticker;  
        private StickerTemplate _template;
        public StickerTemplate Template
        {
            get { return _template; }
            set { _template = value; OnPropertyChanged(nameof(Template));}
        }
        private int _selectElement;
        public int SelectElement
        {
            get { return _selectElement; }
            set { _selectElement = value;OnPropertyChanged(nameof(SelectElement)); }
        }


        private BitmapImage _sticker;
        public BitmapImage Sticker
        {
            get { return _sticker; }
            set { _sticker = value; OnPropertyChanged(nameof(Sticker)); }
        }


        private string _nameElement;
        public string NameElement
        {
            get { return _nameElement; }
            set { _nameElement = value; OnPropertyChanged(nameof(NameElement)); }
        }
        private Dictionary<string, object> _parametersElement;
        public Dictionary<string, object> ParametersElement
        {
            get { return _parametersElement; }
            set { _parametersElement = value; OnPropertyChanged(nameof(_parametersElement)); }
        }
        private Visibility _visibleParametersElement;
        public Visibility VisibilityParameterElement
        {
            get { return _visibleParametersElement; }
            set { _visibleParametersElement = value; OnPropertyChanged(nameof(VisibilityParameterElement)); }
        }


        private int _selectTab;
        public int SelectTab
        {
            get { return _selectTab; }
            set { _selectTab = value; OnPropertyChanged(nameof(SelectTab)); }
        }
        public async Task SetFieldPage()
        {
            var stickers = await _stickerTemplateService.GetAll(); 
            TemplateStikersString = new List<string>();
            if (stickers.IsSuccess)
            {
                foreach (var item in stickers.Data)
                {
                    TemplateStikersString.Add(item.Name);
                }
                _templateSticker = new List<StickerTemplate>(stickers.Data);

                if(TemplateStikersString.Count == 0)
                {
                    TemplateStikersString.Add("Стандарт 1");
                    var item = StickerTemplate.Default();
                    item.Name = "Стандарт 1";
                    await _stickerTemplateService.Add(item);
                }

                SelectTemplateStikers = 0;
            }
            ChangeShowShicker();
             
            _isloadPage = true;
        } 

        private void GetParametersElement(LabelElement element)
        {
            NameElement = element.Name;
            _parametersElement = new Dictionary<string, object>();
            _parametersElement.Add(nameof(element.Height),element.Height);
            _parametersElement.Add(nameof(element.Width),element.Width);
            _parametersElement.Add(nameof(element.Align), element.Align);
            _parametersElement.Add(nameof(element.FontName),element.FontName);
            _parametersElement.Add(nameof(element.FontSize),element.FontSize);
            _parametersElement.Add(nameof(element.Type),element.Type);
            _parametersElement.Add(nameof(element.X),element.X);
            _parametersElement.Add(nameof(element.Y),element.Y); 
            _parametersElement.Add(nameof(element.Bold),element.Bold);
            if (!string.IsNullOrEmpty(element.Content))
            {
                _parametersElement.Add(nameof(element.Content),element.Content); 
            }
            SelectTab = 1;
        }

        public void ChangeShowShicker()
        { 
            Template = _templateSticker.ElementAt(SelectTemplateStikers);
            var sticker = printingStiker.Render(Template, new StickerData() { Code = "1234567891234", Company = "Компанія", Description = "Опис товару", Name = "Назва товару" });
            Sticker = ConvertAndCopyBitmap.BitmapForBitmapImage(sticker);
            GetParametersElement(Template.Elements.ElementAt(0));
        }


        public ICommand VisibleElementParameterCommand { get => CreateCommand(VisibleElementParameter); }
        public void VisibleElementParameter()
        {
            GetParametersElement(Template.Elements.ElementAt(SelectElement));
            VisibilityParameterElement = Visibility.Visible;
        }




        public ICommand ExitPageCommand => _exitPageCommand;

       
    }
}
