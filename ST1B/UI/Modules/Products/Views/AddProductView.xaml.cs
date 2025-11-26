using ST1B.UI.Modules.Products.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ST1B.UI.Modules.Products.Views
{
    /// <summary>
    /// Lógica interna para ProductCreationView.xaml
    /// </summary>
    public partial class AddProductView : UserControl
    {
        public AddProductView(ProductDetailsViewModel viewModel)
        {
            InitializeComponent();
            this.DataContext = viewModel;
        }
    }
}
