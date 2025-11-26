using ST1B.UI.Core.Interfaces;
using ST1B.UI.Core.Services;
using ST1B.UI.Modules.Main.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ST1B.UI.Modules.Main.Views
{
    public partial class MainView : Window
    {
        private bool isMaximized = false;

        public MainView(MainViewModel mainViewModel)
        {
            InitializeComponent();

            this.DataContext = mainViewModel;

            this.PreviewKeyDown += HandleViewSpecificKeys;

            this.PreviewKeyDown += (s, e) =>
            {
                KeyboardService.HandlePreviewKeyDown(s, e, DataContext as IFocusableView);
            };

            Loaded += (s, e) =>
            {
                ApplyCustomMaximize();  // Chama a mesma lógica usada pelo botão
            };
        }

        // Função que lida com teclas específicas da view
        private void HandleViewSpecificKeys(object sender, KeyEventArgs e)
        {
            // Se foco está no menu → NÃO interferir
            if (Keyboard.FocusedElement is RadioButton || Keyboard.FocusedElement is ListBoxItem)
                return;

            // 1) Verifica se a view atual tem handler custom
            if (ContentView.Content is IKeyboardHandler handler)
            {
                if (handler.HandleKey(e))
                {
                    e.Handled = true;
                    return;
                }
            }

            // 2) Chama o KeyboardService para tratar TextBox, ComboBox, etc.
            if (ContentView.Content is IFocusableView focusableView)
            {
                KeyboardService.HandlePreviewKeyDown(sender, e, focusableView);
            }
        }

        private void ApplyCustomMaximize()
        {
            if (!isMaximized)
            {
                this.Top = 0;
                this.Left = 0;
                this.Width = SystemParameters.WorkArea.Width;
                this.Height = SystemParameters.WorkArea.Height;
                isMaximized = true;
            }
            else
            {
                this.Width = 1300;
                this.Height = 700;
                this.Left = (SystemParameters.WorkArea.Width - this.Width) / 2;
                this.Top = (SystemParameters.WorkArea.Height - this.Height) / 2;
                isMaximized = false;
            }
        }

        // Funções de controle de janela (minimizar, maximizar, fechar)
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            System.Windows.Application.Current.Shutdown();
        }

        private void btnMinimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void btnMaximize_Click(object sender, RoutedEventArgs e)
        {
            ApplyCustomMaximize();
        }
    }
}