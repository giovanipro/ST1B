using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ST1B.Application.Services;
using ST1B.Core.Interfaces;
using ST1B.Core.Interfaces.Data;
using ST1B.Core.Interfaces.Services;
using ST1B.Core.Services;
using ST1B.Infrastructure.Data;
using ST1B.UI;
using ST1B.UI.Core.Components.MessageBox;
using ST1B.UI.Core.Factories;
using ST1B.UI.Core.ViewModels;
using ST1B.UI.Modules.Home.ViewModels;
using ST1B.UI.Modules.Login.ViewModels;
using ST1B.UI.Modules.Login.Views;
using ST1B.UI.Modules.Main.ViewModels;
using ST1B.UI.Modules.Main.Views;
using ST1B.UI.Modules.Products.Items;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;

namespace ST1B.Application
{
    public partial class App : System.Windows.Application
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        public App()
        {
            var services = new ServiceCollection();
            ConfigureServices(services);
            ServiceProvider = services.BuildServiceProvider();
        }

        // Dentro de App.xaml.cs, no método private void ApplicationStart(...)

        private void ApplicationStart(object sender, StartupEventArgs e)
        {
            var loginView = ServiceProvider.GetRequiredService<LoginView>();
            var loginViewModel = ServiceProvider.GetRequiredService<LoginViewModel>();
            loginView.DataContext = loginViewModel;
            loginView.Show();

            // Injeta o SessionContext aqui
            var sessionContext = ServiceProvider.GetRequiredService<ISessionContext>();

            loginViewModel.LoginSucceeded += (loggedInUserId) => // 🚨 ATUALIZE O EVENTO LoginSucceeded
            {
                // 1. SALVA O ID DO USUÁRIO NO CONTEXTO DA SESSÃO
                sessionContext.SetCurrentUser(loggedInUserId);

                // 2. Continua o processo de navegação
                var mainView = ServiceProvider.GetRequiredService<MainView>();
                Current.MainWindow = mainView;
                mainView.Show();

                if (mainView.DataContext is MainViewModel mainVM)
                {
                    mainVM.ShowViewCommand.Execute(typeof(HomeViewModel));
                }

                loginView.Close();
            };
        }

        public void ConfigureServices(IServiceCollection services)
        {
            // === AUTO-REGISTER VIEWMODELS ===
            var vmBase = typeof(ViewModelBase);
            Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(t => vmBase.IsAssignableFrom(t) && !t.IsAbstract)
                .ToList()
                .ForEach(t => services.AddTransient(t));

            // === AUTO-REGISTER VIEWS ===
            Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(t =>
                    typeof(Window).IsAssignableFrom(t) && !t.IsAbstract ||
                    typeof(System.Windows.Controls.UserControl).IsAssignableFrom(t) && !t.IsAbstract)
                .ToList()
                .ForEach(t => services.AddTransient(t));

            // === DATABASE CONFIGURATION ===
            // Recupera a string de conexão de appsettings.json (ou de variáveis de ambiente)
            var connectionString = "server=localhost;port=3306;database=st1beng;user=root;";

            // Registra o DbContext para o MySQL com a string de conexão
            services.AddDbContext<AppDbContext>(options =>
                    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)),
                    ServiceLifetime.Transient);

            // === REPOSITORIES & SERVICES ===
            services.AddTransient<IUserRepository, UserRepository>();
            services.AddTransient<IProductsRepository, ProductsRepository>(); // De Scoped para Transient
            services.AddTransient<ProductsService>(); // De Scoped para Transient
            services.AddTransient<IStockReductionRepository, StockReductionRepository>();
            services.AddTransient<PeopleService>();
            services.AddTransient<IPeopleRepository, PeopleRepository>();

            // === FACTORIES / DIALOGS ===
            services.AddSingleton<IViewFactory, ViewFactory>();
            services.AddSingleton<IMessageBoxService, MessageBoxService>();
            services.AddSingleton<ISessionContext, SessionContext>();

            // Serviço de Usuário (Depende do SessionContext para obter o ID)
            services.AddTransient<IUserService, UserService>();
            services.AddTransient<IPeopleService, PeopleService>();
            // === REGISTRAR ProductViewItem ===
            services.AddTransient<ProductViewItem>();  // Registra o ProductViewItem no DI

        }

        // Método chamado ao carregar um ViewModel, caso necessário para navegação
        private void OnViewModelLoaded(object sender, RoutedEventArgs e)
        {
            if (sender is ContentPresenter cp && cp.DataContext != null)
            {
                cp.Content = ViewLocator.ResolveView(cp.DataContext);
            }
        }
    }
}