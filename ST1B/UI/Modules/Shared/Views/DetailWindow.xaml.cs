using ST1B.UI.Core.Interfaces;
using System.Windows;
using System.Windows.Controls;

namespace ST1B.UI.Modules.Shared.Views
{

    public partial class DetailWindow : Window
    {
        public DetailWindow(UserControl content)
        {
            InitializeComponent();

            // Define o UserControl como conteúdo da janela
            this.DataContext = content.DataContext;

            this.Content = content;

            // Assina o evento RequestClose se o DataContext implementar ICloseable
            if (DataContext is IDetailView closeable)
            {
                closeable.RequestClose += CloseWindow;  // Assina o evento de fechamento
            }
        }

        private void CloseWindow()
        {
            System.Windows.Application.Current.Dispatcher.Invoke(() => this.Close());
        }

        protected override void OnClosed(EventArgs e)
        {
            if (DataContext is ICloseable closeable)
            {
                closeable.RequestClose -= CloseWindow; // Desassina o evento
            }
            base.OnClosed(e);
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Ajusta o tamanho da janela e a posiciona conforme o desejado
            this.MaxHeight = SystemParameters.WorkArea.Height;
            this.MaxWidth = SystemParameters.WorkArea.Width;
            this.Width = this.MaxWidth * 0.6;
            this.Height = this.MaxHeight * 0.9;

            double centerX = (SystemParameters.WorkArea.Width - this.Width) / 2;
            double centerY = (SystemParameters.WorkArea.Height - this.Height) / 2;

            // Ajusta para a direita e para cima
            double offsetX = 50; // Deslocamento para a direita
            double offsetY = -30; // Deslocamento para cima

            this.Left = centerX + offsetX;
            this.Top = centerY + offsetY;

            // Manualmente definindo a localização da janela para o centro ajustado
            this.WindowStartupLocation = WindowStartupLocation.Manual;
        }
    }
}