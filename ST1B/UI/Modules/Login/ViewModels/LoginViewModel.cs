using ST1B.Core.Interfaces;
using System;
using System.Security;
using System.Security.Principal;
using System.Threading.Tasks;
using System.Windows.Input;
using ST1B.UI.Core.ViewModels;

namespace ST1B.UI.Modules.Login.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        private string _username;
        private SecureString _password;
        private string _errorMessage;
        private bool _isViewVisible = true;

        private readonly IUserRepository _userRepository;
        public event Action<int> LoginSucceeded;

        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                OnPropertyChanged(nameof(Username));
                RaiseCanExecuteChanged(); // 💡 CHAMA A REAVALIAÇÃO
            }
        }

        public SecureString Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged(nameof(Password));
                RaiseCanExecuteChanged(); // 💡 CHAMA A REAVALIAÇÃO
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(nameof(ErrorMessage)); }
        }

        public bool IsViewVisible
        {
            get => _isViewVisible;
            set { _isViewVisible = value; OnPropertyChanged(nameof(IsViewVisible)); }
        }

        public ICommand LoginCommand { get; }

        public LoginViewModel(IUserRepository userRepository)
        {
            _userRepository = userRepository;
            LoginCommand = new AsyncRelayCommand(async () => await ExecuteLoginCommand(), CanExecuteLoginCommand);
        }

        private bool CanExecuteLoginCommand()
        {
            return !string.IsNullOrWhiteSpace(Username) && Username.Length >= 3 &&
                   Password != null && Password.Length >= 3;
        }

        private void RaiseCanExecuteChanged()
        {
            // 🎯 CORREÇÃO: Chama o método público específico da sua classe de comando
            // para notificar que a condição CanExecute deve ser reavaliada.

            // Isso pressupõe que sua classe AsyncRelayCommand tenha um método público RaiseCanExecuteChanged()
            (LoginCommand as AsyncRelayCommand)?.RaiseCanExecuteChanged();
        }

        private async Task ExecuteLoginCommand()
        {
            var result = await _userRepository.AuthenticateUserAsync(Username, Password);
            if (result.Sucess)
            {
                var user = await _userRepository.GetUserByNameAsync(Username);
                Thread.CurrentPrincipal = new GenericPrincipal(new GenericIdentity(Username), null);
                LoginSucceeded?.Invoke(user.user_id); // Dispara evento para abrir MainView
            }
            else
            {
                ErrorMessage = "* Usuário ou senha inválidos";
            }
        }
    }
}