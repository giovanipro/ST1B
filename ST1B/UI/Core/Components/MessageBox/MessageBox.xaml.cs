using ST1B.UI.Core.Components.MessageBox;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace ST1B.UI.Core.Components.MessageBox
{
    public partial class MessageBox : Window
    {
        public string DialogTitle { get; }
        public string DialogMessage { get; }
        public string OkText { get; }
        public string CancelText { get; }
        public string NoText { get; }
        public Visibility CancelVisible { get; }
        public Visibility NoVisible { get; }
        public MessageBoxButtons Buttons { get; }
        public MessageBoxType Type { get; }
        public MessageBoxResultEx Result { get; private set; }

        public MessageBox(
            string message,
            string title = "Confirmação",
            MessageBoxType type = MessageBoxType.Info,
            MessageBoxButtons buttons = MessageBoxButtons.Ok)
        {
            InitializeComponent();

            DialogTitle = title;
            DialogMessage = message;
            Buttons = buttons;
            Type = type;

            OkText = buttons == MessageBoxButtons.YesNo || buttons == MessageBoxButtons.YesNoCancel ? "Sim" : "OK";
            CancelText = "Cancelar";
            NoText = "Não";

            CancelVisible = (buttons == MessageBoxButtons.OkCancel || buttons == MessageBoxButtons.YesNoCancel) ? Visibility.Visible : Visibility.Collapsed;
            NoVisible = (buttons == MessageBoxButtons.YesNo || buttons == MessageBoxButtons.YesNoCancel) ? Visibility.Visible : Visibility.Collapsed;

            if (Buttons == MessageBoxButtons.YesNoCancel || Buttons == MessageBoxButtons.OkCancel)
            {
                CancelButton.Background = (Brush)System.Windows.Application.Current.Resources["BaseDark2"];
                CancelButton.Foreground = (Brush)System.Windows.Application.Current.Resources["TextPrimary"];
            }

            OkButton.Background = type == MessageBoxType.DeleteWarning
                                  ? (Brush)System.Windows.Application.Current.Resources["RedPrimary"]
                                  : (Brush)System.Windows.Application.Current.Resources["BluePrimary"];
            OkButton.Foreground = (Brush)System.Windows.Application.Current.Resources["TextPrimary"];


            DataContext = this;
        }
        public void PlayShake()
        {
            if (RootBorder.RenderTransform == null)
                RootBorder.RenderTransform = new TranslateTransform();

            var storyboard = (Storyboard)FindResource("ShakeStoryboard");
            storyboard.Begin(RootBorder);
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            Result = Buttons == MessageBoxButtons.YesNo || Buttons == MessageBoxButtons.YesNoCancel ? MessageBoxResultEx.Yes : MessageBoxResultEx.Ok;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Result = MessageBoxResultEx.Cancel;
            Close();
        }

        private void NoButton_Click(object sender, RoutedEventArgs e)
        {
            Result = MessageBoxResultEx.No;
            Close();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            OkButton.Focus();
        }

        protected override void OnPreviewKeyDown(KeyEventArgs e)
        {
            base.OnPreviewKeyDown(e);

            if (e.Key == Key.Enter)
            {
                if (Keyboard.FocusedElement is Button b)
                    b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

                e.Handled = true;
                return;
            }

            if (e.Key == Key.Escape)
            {
                if (CancelVisible == Visibility.Visible)
                    CancelButton_Click(CancelButton, null);
                else
                    Result = MessageBoxResultEx.Cancel;
                e.Handled = true;
                return;
            }

            List<Button> btns = new();
            if (NoVisible == Visibility.Visible) btns.Add(NoButton);
            if (CancelVisible == Visibility.Visible) btns.Add(CancelButton);
            btns.Add(OkButton);

            int index = btns.IndexOf((Button)Keyboard.FocusedElement);

            if (e.Key == Key.Left && index > 0)
                btns[index - 1].Focus();
            if (e.Key == Key.Right && index < btns.Count - 1)
                btns[index + 1].Focus();
        }

        public static MessageBoxResultEx Show(
            string message,
            string title = "Confirmação",
            MessageBoxType type = MessageBoxType.Info,
            MessageBoxButtons buttons = MessageBoxButtons.Ok)
        {
            var box = new MessageBox(message, title, type, buttons)
            {
                Owner = System.Windows.Application.Current.MainWindow
            };
            box.ShowDialog();
            return box.Result;
        }
    }
}
