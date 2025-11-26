using Microsoft.Extensions.DependencyInjection; // Necessário para criar escopo
using ST1B.Application;
using ST1B.Core.Services;
using ST1B.UI.Core.Components.MessageBox;
using ST1B.UI.Core.ViewModels;
using ST1B.UI.Modules.Main.ViewModels;
using ST1B.UI.Modules.People.Items;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
// Alias para simplificar a referência à MessageBox
using MsgBox = ST1B.UI.Core.Components.MessageBox.MessageBox;

namespace ST1B.UI.Modules.People.ViewModels
{
    /// <summary>
    /// ViewModel para a tela de consulta e gerenciamento de Pessoas (Clientes/Fornecedores/etc).
    /// </summary>
    public class PeopleViewModel : ViewModelBase
    {
        // Injeção de Dependências (ajuste conforme seu container, aqui simulamos o necessário)
        private readonly PeopleService _peopleService;
        private ObservableCollection<PeopleViewItem> _people = new ObservableCollection<PeopleViewItem>();
        public ObservableCollection<PeopleViewItem> People
        {
            get => _people;
            set { _people = value; OnPropertyChanged(); }
        }
        // private readonly IPeopleRepository _repo; // Repositório real ficaria aqui

        // ============================
        // CONSTRUTOR
        // ============================
        public PeopleViewModel(ST1B.Core.Services.PeopleService peopleService)
        {
            _peopleService = peopleService;
            // _repo = repo; 

            // Inicialização de Comandos
            LoadedCommand = new AsyncRelayCommand(LoadPeopleAsync);
            OpenDetailsCommand = new AsyncRelayCommand(OpenDetailsWindow);
            DeleteCommand = new AsyncRelayCommand(DeletePeopleAsync);
            SearchCommand = new AsyncRelayCommand(async () => await Task.Run(ApplyFilters));

            // Comandos de Paginação
            NextPageCommand = new AsyncRelayCommand(() => { NextPage(); return Task.CompletedTask; });
            PreviousPageCommand = new AsyncRelayCommand(() => { PreviousPage(); return Task.CompletedTask; });
            ToggleSortOrderCommand = new AsyncRelayCommand(() => { ToggleSortOrder(); return Task.CompletedTask; });
            AddCommand = new AsyncRelayCommand(() => { OpenAddWindow(); return Task.CompletedTask; });

            // Inicializa a quantidade de linhas por página
            RowsPerPage = DetectAutoRowCount();
        }

        // ============================
        // LISTAS PRINCIPAIS
        // ============================

        private ObservableCollection<PeopleViewItem> _filteredPeople = new();
        public ObservableCollection<PeopleViewItem> FilteredPeople
        {
            get => _filteredPeople;
            set { _filteredPeople = value; OnPropertyChanged(); }
        }

        private ObservableCollection<PeopleViewItem> _pagedPeople = new();
        public ObservableCollection<PeopleViewItem> PagedPeople
        {
            get => _pagedPeople;
            set { _pagedPeople = value; OnPropertyChanged(); }
        }

        // ============================
        // SELEÇÃO
        // ============================
        private PeopleViewItem _selectedPeople;
        public PeopleViewItem SelectedPeople
        {
            get => _selectedPeople;
            set
            {
                _selectedPeople = value;
                OnPropertyChanged();
            }
        }

        // ============================
        // FILTROS & ORDENAÇÃO
        // ============================

        public string SortLabel => "Ordenar Por:";
        public string StatusLabel => "Status:";
        public string TypeLabel => "Tipo:";
        public string SearchPlaceHolder => "Pesquisar por Nome, ID ou CPF/CNPJ...";

        public ObservableCollection<string> FilterStatusItems { get; } =
            new() { "Tudo", "Ativo", "Inativo" };

        public ObservableCollection<string> FilterTypeItems { get; } =
            new() { "Tudo", "Jurídica", "Física" };

        public ObservableCollection<string> FilterSortItems { get; } =
            new() { "Tudo", "Nome", "ID", "Data de Criação", "Data de Modificação", "Estado" };

        private string _selectedStatusFilter = "Tudo";
        public string SelectedStatusFilter
        {
            get => _selectedStatusFilter;
            set { _selectedStatusFilter = value; ApplyFilters(); }
        }

        private string _selectedTypeFilter = "Tudo";
        public string SelectedTypeFilter
        {
            get => _selectedTypeFilter;
            set { _selectedTypeFilter = value; ApplyFilters(); }
        }

        private string _selectedSortFilter = "Tudo";
        public string SelectedSortFilter
        {
            get => _selectedSortFilter;
            set { _selectedSortFilter = value; ApplyFilters(); }
        }

        private string _searchText = "";
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); /* A chamada de ApplyFilters() será pelo SearchCommand */ }
        }

        private bool _isAscending = true;
        public bool IsAscending
        {
            get => _isAscending;
            set { _isAscending = value; OnPropertyChanged(); }
        }

        // ============================
        // PAGINAÇÃO
        // ============================
        public int CurrentPage { get; set; } = 1;
        private int _rowsPerPage = 10;
        public int TotalPages { get; set; }
        public string PageInfo => $"Página {CurrentPage} de {TotalPages}";
        public ObservableCollection<int> RowsPerPageItems { get; } = new ObservableCollection<int> { 5, 10, 15, 20, 50, 100 };

        public int RowsPerPage
        {
            get => _rowsPerPage;
            set
            {
                if (_rowsPerPage != value)
                {
                    _rowsPerPage = value;
                    OnPropertyChanged();

                    // Recalcula paginação
                    TotalPages = (int)Math.Ceiling((double)FilteredPeople.Count / RowsPerPage);
                    if (CurrentPage > TotalPages) CurrentPage = TotalPages;
                    UpdatePagedPeople();
                    OnPropertyChanged(nameof(PageInfo));
                }
            }
        }

        // ============================
        // COMANDOS
        // ============================
        public ICommand LoadedCommand { get; }
        public ICommand OpenDetailsCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand NextPageCommand { get; }
        public ICommand PreviousPageCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand ToggleSortOrderCommand { get; }
        public ICommand AddCommand { get; }


        // ============================
        // LÓGICA DE CARREGAMENTO
        // ============================
        public async Task LoadPeopleAsync()
        {
            // 1. Carrega a lista do Serviço
            var list = await _peopleService.GetAllPeopleAsync();
            People.Clear();

            foreach (var p in list)
                People.Add(p);

            // 2. Inicializa coleções e paginação
            FilteredPeople = new ObservableCollection<PeopleViewItem>(People);
            CurrentPage = 1;
            TotalPages = (int)Math.Ceiling((double)FilteredPeople.Count / RowsPerPage);
            UpdatePagedPeople();
            OnPropertyChanged(nameof(PageInfo));
        }

        // ============================
        // LÓGICA DE FILTRAGEM
        // ============================
        public void ApplyFilters()
        {
            IEnumerable<PeopleViewItem> filtered = People;

            // 1. FILTRO STATUS (Ativo/Inativo)
            filtered = SelectedStatusFilter switch
            {
                "Ativo" => filtered.Where(p => p.Status == 1),
                "Inativo" => filtered.Where(p => p.Status == 0),
                _ => filtered
            };

            // 2. FILTRO TIPO (Física/Jurídica)
            filtered = SelectedTypeFilter switch
            {
                "Jurídica" => filtered.Where(p => p.PeopleType.Equals("Jurídica", StringComparison.OrdinalIgnoreCase)),
                "Física" => filtered.Where(p => p.PeopleType.Equals("Física", StringComparison.OrdinalIgnoreCase)),
                _ => filtered
            };

            // 3. PESQUISA TEXTUAL
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var searchLower = SearchText.Trim().ToLowerInvariant();

                filtered = filtered.Where(p =>
                    // Nome ou Nome Fantasia
                    p.DisplayName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    p.LegalName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    p.TradeName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||

                    // CPF/CNPJ
                    (p.TaxId != null && p.TaxId.Contains(SearchText, StringComparison.OrdinalIgnoreCase)) ||

                    // ID
                    (int.TryParse(searchLower, out int peopleId) && p.PeopleId == peopleId)
                );
            }

            // 4. ORDENAÇÃO
            filtered = SelectedSortFilter switch
            {
                "Nome" => IsAscending ? filtered.OrderBy(p => p.DisplayName) : filtered.OrderByDescending(p => p.DisplayName),
                "ID" => IsAscending ? filtered.OrderBy(p => p.PeopleId) : filtered.OrderByDescending(p => p.PeopleId),
                "Data de Criação" => IsAscending
                    ? filtered.OrderBy(p => p.CreatedAt)
                    : filtered.OrderByDescending(p => p.CreatedAt),
                "Data de Modificação" => IsAscending
                    ? filtered.OrderBy(p => p.UpdatedAt ?? DateTime.MinValue) // Trata null para ordenação
                    : filtered.OrderByDescending(p => p.UpdatedAt ?? DateTime.MaxValue), // Trata null para ordenação
                "Estado" => IsAscending ? filtered.OrderBy(p => p.StateAbbr) : filtered.OrderByDescending(p => p.StateAbbr),
                _ => IsAscending ? filtered.OrderBy(p => p.PeopleId) : filtered.OrderByDescending(p => p.PeopleId) // Padrão por ID
            };

            // 5. Atualiza a lista filtrada
            FilteredPeople = new ObservableCollection<PeopleViewItem>(filtered);

            // 6. Reseta a paginação e atualiza a DataGrid
            CurrentPage = 1;
            TotalPages = (int)Math.Ceiling((double)FilteredPeople.Count / RowsPerPage);
            UpdatePagedPeople();
            OnPropertyChanged(nameof(PageInfo));
        }

        // ============================
        // LÓGICA DE PAGINAÇÃO
        // ============================

        // Mantive o nome do método original para consistência, mas ele opera em People.
        public void UpdatePagedPeople()
        {
            PagedPeople.Clear();

            foreach (var p in FilteredPeople
                             .Skip((CurrentPage - 1) * RowsPerPage)
                             .Take(RowsPerPage))
                PagedPeople.Add(p);

            OnPropertyChanged(nameof(PagedPeople));
        }

        public void NextPage()
        {
            if (CurrentPage < TotalPages)
            {
                CurrentPage++;
                UpdatePagedPeople();
                OnPropertyChanged(nameof(PageInfo));
            }
        }

        public void PreviousPage()
        {
            if (CurrentPage > 1)
            {
                CurrentPage--;
                UpdatePagedPeople();
                OnPropertyChanged(nameof(PageInfo));
            }
        }

        private void ToggleSortOrder()
        {
            IsAscending = !IsAscending;
            ApplyFilters();
        }


        // ============================
        // LÓGICA DE COMANDOS
        // ============================

        private async Task OpenDetailsWindow()
        {
            if (SelectedPeople == null)
            {
                MsgBox.Show("Selecione uma pessoa para ver os detalhes.", "Atenção", MessageBoxType.Info);
                return;
            }

            // Cria um novo escopo para o ciclo de vida da janela de detalhes/edição
            var scope = App.ServiceProvider.CreateScope();

            // 🛑 CORREÇÃO: Pede ao DI para resolver a PeopleDetailsViewModel
            // A PeopleDetailsViewModel deve ter um construtor que aceita o PeopleService.
            var vm = scope.ServiceProvider.GetRequiredService<PeopleDetailsViewModel>();

            // 1. Carrega os dados da pessoa selecionada na nova ViewModel
            // Você precisa criar o método LoadDetails na sua PeopleDetailsViewModel.
            vm.LoadDetails(SelectedPeople.PeopleId);

            // 2. Associa o descarte do escopo ao fechamento da ViewModel
            vm.RequestClose += () =>
            {
                if (scope is IDisposable disposableScope)
                {
                    disposableScope.Dispose();
                }
                // Recarrega a lista principal após o fechamento
                LoadPeopleAsync();
            };

            // 3. Chama o comando de navegação
            var mainVm = App.ServiceProvider.GetRequiredService<MainViewModel>();
            mainVm.ExecuteShowView(vm);
        }

        // Exemplo em PeopleDetailsViewModel.cs (ou AddPeopleViewModel.cs)

        private async Task DeletePeopleAsync(object parameter)
        {
            var peopleToDelete = parameter as PeopleViewItem ?? SelectedPeople;

            if (peopleToDelete == null) return;

            var result = MsgBox.Show(
                $"Deseja realmente excluir {peopleToDelete.DisplayName} (ID: {peopleToDelete.PeopleId})?",
                "Excluir Pessoa",
                MessageBoxType.DeleteWarning,
                MessageBoxButtons.YesNoCancel
            );

            if (result != MessageBoxResultEx.Yes) return;

            // Deleta a pessoa
            await _peopleService.DeletePeopleAsync(peopleToDelete.PeopleId);

            // Remove da lista
            People.Remove(peopleToDelete);
            FilteredPeople.Remove(peopleToDelete);

            // Atualiza a paginação
            TotalPages = (int)Math.Ceiling((double)FilteredPeople.Count / RowsPerPage);
            if (CurrentPage > TotalPages && TotalPages > 0)
                CurrentPage = TotalPages;
            else if (TotalPages == 0)
                CurrentPage = 0;

            UpdatePagedPeople();
            OnPropertyChanged(nameof(PageInfo));
        }

        private void OpenAddWindow()
        {
            // 1. Cria um novo escopo para o ciclo de vida da nova View
            var scope = App.ServiceProvider.CreateScope();

            // 🛑 CORREÇÃO: Pede ao DI para resolver a PeopleDetailsViewModel (Usando a mesma VM para Add/Edit, inicializada com ID 0)
            var vm = scope.ServiceProvider.GetRequiredService<PeopleDetailsViewModel>();

            // 2. Carrega a VM no modo de adição (ID 0)
            // Usamos o Task.Run ou Dispatcher.Invoke, pois este método é síncrono (ICommand).
            Task.Run(() => vm.LoadPeople(0));
            // Nota: Se LoadPeople for a única chamada assíncrona, Task.Run é um workaround comum para métodos void ICommand.

            // Lógica para liberar o escopo quando a View fechar
            vm.RequestClose += async () =>
            {
                // ... (lógica de dispose do escopo) ...
                if (scope is IDisposable disposableScope)
                {
                    disposableScope.Dispose();
                }

                // 💡 Recarrega a lista principal após o fechamento
                await LoadPeopleAsync();
            };

            var mainVm = App.ServiceProvider.GetRequiredService<MainViewModel>();
            mainVm.ExecuteShowView(vm);
        }

        // ============================
        // HELPERS
        // ============================
        private int DetectAutoRowCount()
        {
            // Lógica de detecção de linhas por página baseada na resolução (copiada do ProductsViewModel)
            double w = SystemParameters.PrimaryScreenWidth;
            double h = SystemParameters.PrimaryScreenHeight;

            if (w >= 1920 && h >= 1080) return 20;
            if (w >= 1600 && h >= 900) return 15;
            if (w >= 1366 && h >= 768) return 10;
            return 8;
        }
    }

    /// <summary>
    /// Placeholder para simular ViewModels de Detalhes e Adição.
    /// Em um projeto real, você usaria PeopleDetailsViewModel e AddPeopleViewModel.
    /// </summary>
    public class PlaceholderDetailViewModel : ViewModelBase, IDetailViewModel
    {
        public string Header { get; }
        public event Action RequestClose;

        public PlaceholderDetailViewModel(string header)
        {
            Header = header;
            CloseCommand = new AsyncRelayCommand(() => { RequestClose?.Invoke(); return Task.CompletedTask; });
        }

        public ICommand CloseCommand { get; }

        public Task SaveAsync()
        {
            throw new NotImplementedException();
        }
    }

    // Assumimos que o IDetailViewModel existe no seu Core.Interfaces
    public interface IDetailViewModel : IViewModel
    {
        event Action RequestClose;
        ICommand CloseCommand { get; }
        Task SaveAsync();
    }
}