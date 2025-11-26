using System.Windows;
using ST1B.UI.Modules.Products.ViewModels;
using ST1B.UI.Modules.Shared.Views; // Para usar o DetailWindow
using System.Windows.Controls;

namespace ST1B.UI.Modules.Products.Views
{
    public partial class ProductDetailsView : UserControl
    {
        public ProductDetailsView(ProductDetailsViewModel viewModel)
        {
            InitializeComponent();

            // Define o DataContext da view com o ViewModel
            this.DataContext = viewModel;
        }
    }
}