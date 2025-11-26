using System.Security;
using System.Windows;
using System.Windows.Controls;
using ST1B.UI.Modules.Home.Views;

namespace ST1B.UI.Core.CustomControls
{
    /// <summary>
    /// Interação lógica para BindablePasswordBox.xam
    /// </summary>
    public partial class BindablePasswordBox : UserControl
    {
        public BindablePasswordBox()
        {
            InitializeComponent();
            txtPassword.PasswordChanged += onPasswordChanged;
        }
        public static readonly DependencyProperty PasswordProperty =
            DependencyProperty.Register("Password", typeof(SecureString), typeof(BindablePasswordBox));

        public SecureString Password
        {
            get { return (SecureString)GetValue(PasswordProperty);}
            set { SetValue(PasswordProperty, value); }
        }

        public void onPasswordChanged(object sender, RoutedEventArgs e)
        {
            Password = txtPassword.SecurePassword;
        }
    }
}
