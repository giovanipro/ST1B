using FontAwesome.Sharp;
using Microsoft.Extensions.DependencyInjection;
using ST1B.Application;
using ST1B.UI.Core.Commands;
using ST1B.UI.Core.Factories;
using ST1B.UI.Core.Interfaces;
using ST1B.UI.Core.ViewModels;
using ST1B.UI.Modules.AccountsPayable.ViewModels;
using ST1B.UI.Modules.AccountsReceivable.ViewModels;
using ST1B.UI.Modules.CashRegister.ViewModels;
using ST1B.UI.Modules.Home.ViewModels;
using ST1B.UI.Modules.NewSale.ViewModels;
using ST1B.UI.Modules.People.ViewModels;
using ST1B.UI.Modules.Products.ViewModels;
using ST1B.UI.Modules.Sales.ViewModels;
using ST1B.UI.Modules.Shared.Views;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using MsgBox = ST1B.UI.Core.Components.MessageBox.MessageBox;

namespace ST1B.UI.Modules.Main.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private object _currentChildView;
        private string _caption;
        private IconChar _icon;
        private SolidColorBrush _color;
        private Type _selectedViewType;
        private ViewModelBase _currentViewModel;

        private int _selectedMenuIndex;

        private bool _updatingSelection = false;

        public int SelectedMenuIndex
        {
            get => _selectedMenuIndex;
            set
            {
                if (_selectedMenuIndex != value && !_updatingSelection)
                {
                    _selectedMenuIndex = value;
                    OnPropertyChanged();
                    UpdateMenuSelection();
                }
            }
        }

        // ViewModel para os itens do menu
        public class MenuItemViewModel : ViewModelBase
        {
            public Type ViewType { get; set; }
            public string Caption { get; set; }
            public IconChar Icon { get; set; }
            public SolidColorBrush Color { get; set; }

            private bool _isSelected;
            public bool IsSelected
            {
                get => _isSelected;
                set { _isSelected = value; OnPropertyChanged(); }
            }
        }

        public ViewModelBase CurrentViewModel
        {
            get => _currentViewModel;
            set { _currentViewModel = value; OnPropertyChanged(); }
        }

        public object CurrentChildView
        {
            get => _currentChildView;
            set { _currentChildView = value; OnPropertyChanged(); }
        }

        public string Caption
        {
            get => _caption;
            set { _caption = value; OnPropertyChanged(); }
        }

        public IconChar Icon
        {
            get => _icon;
            set { _icon = value; OnPropertyChanged(); }
        }

        public SolidColorBrush Color
        {
            get => _color;
            set { _color = value; OnPropertyChanged(); }
        }

        public Type SelectedViewType
        {
            get => _selectedViewType;
            private set
            {
                if (_selectedViewType != value)
                {
                    _selectedViewType = value;
                    OnPropertyChanged();
                    UpdateMenuSelection();
                }
            }
        }

        public ICommand ShowViewCommand { get; }

        public List<MenuItemViewModel> MenuItems { get; set; }

        public event Action<IFocusableView> ViewLoaded;

        public MainViewModel()
        {
            ShowViewCommand = new ViewModelCommand(ExecuteShowView);

            // Adiciona itens ao menu
            MenuItems = new List<MenuItemViewModel>
            {
                new MenuItemViewModel { ViewType = typeof(HomeViewModel), Caption = "Home", Icon = IconChar.Home, Color = (SolidColorBrush)System.Windows.Application.Current.Resources["color1"] },
                new MenuItemViewModel { ViewType = typeof(PeopleViewModel), Caption = "Pessoas", Icon = IconChar.UserGroup, Color = (SolidColorBrush)System.Windows.Application.Current.Resources["color2"] },
                new MenuItemViewModel { ViewType = typeof(ProductsViewModel), Caption = "Produtos", Icon = IconChar.Box, Color = (SolidColorBrush)System.Windows.Application.Current.Resources["color3"] },
                new MenuItemViewModel { ViewType = typeof(NewSaleViewModel), Caption = "Vender", Icon = IconChar.CashRegister, Color = (SolidColorBrush)System.Windows.Application.Current.Resources["color4"] },
                new MenuItemViewModel { ViewType = typeof(SalesViewModel), Caption = "Vendas", Icon = IconChar.FileInvoiceDollar, Color = (SolidColorBrush)System.Windows.Application.Current.Resources["color5"] },
                new MenuItemViewModel { ViewType = typeof(CashRegisterViewModel), Caption = "Caixa", Icon = IconChar.MoneyBillWave, Color = (SolidColorBrush)System.Windows.Application.Current.Resources["color6"] },
                new MenuItemViewModel { ViewType = typeof(AccountsPayableViewModel), Caption = "Pagar", Icon = IconChar.MoneyCheck, Color = (SolidColorBrush)System.Windows.Application.Current.Resources["color7"] },
                new MenuItemViewModel { ViewType = typeof(AccountsReceivableViewModel), Caption = "Receber", Icon = IconChar.MoneyCheckDollar, Color = (SolidColorBrush)System.Windows.Application.Current.Resources["color7"] }
            };
        }

        // Atualiza a seleção do menu com base na ViewType selecionada
        private void UpdateMenuSelection()
        {
            var menuItem = MenuItems.FirstOrDefault(m => m.ViewType == SelectedViewType);
            if (menuItem != null)
            {
                Caption = menuItem.Caption;
                Icon = menuItem.Icon;
                Color = menuItem.Color;

                // Atualiza também a seleção do ListBox!
                SelectedMenuIndex = -1;
            }

            foreach (var item in MenuItems)
                item.IsSelected = item.ViewType == SelectedViewType;
        }

        // Comando para exibir a View correspondente
        public void ExecuteShowView(object param)
        {
            ViewModelBase vm = null;
            Type vmType = null;

            // Verifica se o parâmetro é um ViewModelBase
            if (param is ViewModelBase vmParam)
            {
                vm = vmParam;
                vmType = vm.GetType();
            }
            // Verifica se o parâmetro é um Type (nome do ViewModel)
            else if (param is Type typeParam)
            {
                vmType = typeParam;
                vm = App.ServiceProvider.GetRequiredService(vmType) as ViewModelBase;
            }
            else
            {
                MsgBox.Show("Parâmetro inválido para ShowViewCommand.");
                return;
            }

            // Verifica se o ViewModel foi resolvido corretamente
            if (vm == null)
            {
                MsgBox.Show("Erro ao resolver ViewModel via DI.");
                return;
            }

            // Se for uma view de detalhes (exemplo: ProductDetailsViewModel)
            if (typeof(IDetailView).IsAssignableFrom(vmType))
            {
                OpenDetailView(vm as IDetailView); // Chama o método para abrir a view de detalhes
                return; // Interrompe o fluxo se for uma view de detalhes
            }

            // Para views de navegação normal (não de detalhes)
            SelectedViewType = vmType;
            CurrentViewModel = vm;

            // Resolve a view associada ao ViewModel
            var view = App.ServiceProvider.GetRequiredService<IViewFactory>().GetViewForViewModel(vmType);

            // Verifica se a view é do tipo UserControl
            if (view is UserControl uc)
            {
                uc.DataContext = vm; // Define o DataContext para o ViewModel
                CurrentChildView = uc; // Atualiza a view principal da aplicação
            }
            // Caso seja uma Window
            else if (view is Window win)
            {
                win.DataContext = vm; // Define o DataContext para o ViewModel
                win.Show(); // Exibe a janela
            }
            else
            {
                MsgBox.Show("Tipo de view não suportado.");
            }
        }

        // Método para abrir views de detalhes de maneira genérica
        private void OpenDetailView(IDetailView detailView)
        {
            // Resolve a view associada ao ViewModel de detalhes
            var view = App.ServiceProvider.GetRequiredService<IViewFactory>().GetViewForViewModel(detailView.GetType());

            // Verifica se a view é um UserControl
            if (view is UserControl uc)
            {
                uc.DataContext = detailView; // Define o DataContext para o ViewModel de detalhes

                // Agora, ao invés de abrir a view diretamente em uma janela comum,
                // vamos usar o DetailWindow.
                var detailWindow = new DetailWindow(uc);  // Passa o UserControl para o DetailWindow
                detailWindow.Show(); // Exibe a janela de detalhes
            }
            else
            {
                MsgBox.Show("Tipo de view para detalhes não encontrado.");
            }
        }

        // Método para definir o tipo de View selecionada
        public void SetSelectedViewType(Type viewType)
        {
            // Verifica se o tipo da view selecionada mudou
            if (_selectedViewType != viewType)
            {
                _selectedViewType = viewType;
                OnPropertyChanged(); // Notifica que houve mudança no tipo da view
            }
        }

        // Método público para mudar a view programaticamente
        public void ChangeView(ViewParameters parameters)
        {
            if (parameters?.ViewModel == null)
                throw new ArgumentException("ViewParameters inválido.", nameof(parameters));

            // Executa o ShowView com o ViewModel fornecido
            ExecuteShowView(parameters.ViewModel);

            // Atualiza os parâmetros da view
            Caption = parameters.Caption;
            Icon = parameters.Icon;
            Color = parameters.Color;
        }
    }

    // Classe para encapsular os parâmetros de uma view
    public class ViewParameters
    {
        public ViewModelBase ViewModel { get; set; }
        public string Caption { get; set; }
        public IconChar Icon { get; set; }
        public SolidColorBrush Color { get; set; }
    }
}