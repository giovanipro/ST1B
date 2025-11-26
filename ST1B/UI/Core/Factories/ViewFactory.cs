using ST1B.UI.Core.ViewModels;
using ST1B.UI.Modules.Main.Views;
using System;
using System.Windows;
using System.Windows.Controls;
using MsgBox = ST1B.UI.Core.Components.MessageBox.MessageBox;

namespace ST1B.UI.Core.Factories
{
    public class ViewFactory : IViewFactory
    {
        private readonly IServiceProvider _provider;

        public ViewFactory(IServiceProvider provider)
        {
            _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        }

        public object GetViewForViewModel(Type viewModelType)
        {
            try
            {
                if (viewModelType == null)
                    throw new ArgumentNullException(nameof(viewModelType));

                string viewName = viewModelType.FullName!
                    .Replace("ViewModels", "Views")
                    .Replace("ViewModel", "View");

                var viewType = Type.GetType(viewName);

                if (viewType == null)
                    throw new Exception($"View não encontrada para o ViewModel: {viewModelType.Name}");

                var view = _provider.GetService(viewType);
                if (view == null)
                    throw new Exception($"Erro ao resolver a View para {viewType.Name}");

                if (view is UserControl uc)
                {
                    var viewModel = _provider.GetService(viewModelType) as ViewModelBase;
                    if (viewModel != null)
                        uc.DataContext = viewModel;
                }

                return view;
            }
            catch (Exception ex)
            {
                MsgBox.Show($"Erro ao resolver a view: {ex.Message}");
                throw;
            }
        }
    }
}