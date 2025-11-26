using Microsoft.Extensions.DependencyInjection;
using ST1B.UI.Core.Factories;
using ST1B.UI.Core.Interfaces;
using ST1B.UI.Core.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows;

namespace ST1B.UI.Core.Services
{
    public class NavigationService : INavigationService
    {
        private readonly IServiceProvider _serviceProvider;

        public NavigationService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public void ShowMainView(Type viewModelType)
        {
            var viewModel = _serviceProvider.GetRequiredService(viewModelType) as ViewModelBase;
            var view = _serviceProvider.GetRequiredService<IViewFactory>().GetViewForViewModel(viewModelType);

            if (view is UserControl uc)
            {
                uc.DataContext = viewModel;
                // Defina o conteúdo da MainView com a nova view
                // Exemplo:
                // MainWindow.Content = uc;
            }
        }

        public void ShowDetailView(Type viewModelType, object parameter)
        {
            var viewModel = _serviceProvider.GetRequiredService(viewModelType) as IDetailView;
            if (viewModel == null)
            {
                throw new Exception($"O ViewModel {viewModelType.Name} não implementa IDetailView.");
            }

            viewModel.LoadDetails(parameter); // Carrega os detalhes

            var view = _serviceProvider.GetRequiredService<IViewFactory>().GetViewForViewModel(viewModelType);

            if (view is UserControl userControl)
            {
                // Exibe a view em uma nova janela
                var window = new Window
                {
                    Content = userControl,
                    DataContext = viewModel,
                    Title = "Detalhes do Produto"
                };
                window.Show();
            }
            else
            {
                throw new Exception("A view não é suportada. Apenas UserControl ou Window são permitidos.");
            }
        }
    }
}
