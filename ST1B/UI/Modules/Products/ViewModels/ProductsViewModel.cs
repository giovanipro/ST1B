using Microsoft.Extensions.DependencyInjection;
using ST1B.Application;
using ST1B.Core.Interfaces;
using ST1B.Core.Services;
using ST1B.UI.Core.Components.MessageBox;
using ST1B.UI.Core.Factories;
using ST1B.UI.Core.Interfaces;
using ST1B.UI.Core.ViewModels;
using ST1B.UI.Modules.Main.ViewModels;
using ST1B.UI.Modules.Products.Items;
using ST1B.UI.Modules.Products.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using MsgBox = ST1B.UI.Core.Components.MessageBox.MessageBox;
using System.Windows.Controls;

namespace ST1B.UI.Modules.Products.ViewModels
{
    public class ProductsViewModel : ViewModelBase
    {
        private readonly ProductsService _productsService;
        private readonly IProductsRepository _repo;
        IStockReductionRepository _stockReductionRepo;
        IUserService _userService;

        // ============================
        // CONSTRUTOR
        // ============================
        public ProductsViewModel(ProductsService productsService, IProductsRepository repo, IStockReductionRepository stockReductionRepo, IUserService userService)
        {
            _productsService = productsService;
            _repo = repo;

            _stockReductionRepo = stockReductionRepo;
            _userService = userService; // Certifique-se de injetar e armazenar

            OpenDetailsCommand = new AsyncRelayCommand(OpenDetailsWindow);
            DeleteCommand = new AsyncRelayCommand(DeleteProductAsync);

            // NOVO COMANDO:
            OpenStockReductionCommand = new AsyncRelayCommand(OpenStockReductionWindow);

            RowsPerPage = DetectAutoRowCount();
        }

        // ============================
        // COMANDO DE BAIXA DE ESTOQUE
        // ============================

        public ICommand OpenStockReductionCommand { get; }

        private async Task OpenStockReductionWindow()
        {
            var productWithBatches = await _productsService.GetProductViewByIdAsync(SelectedProduct.ProductId);

            if (SelectedProduct == null)
            {
                MsgBox.Show("Selecione um produto para realizar a baixa de estoque.", "Atenção", MessageBoxType.Info);
                return;
            }

            // 1. Cria um novo escopo de serviço, para garantir que as dependências sejam resolvidas corretamente
            // Isso é importante para ViewModels filhas
            var scope = App.ServiceProvider.CreateScope();

            // 2. Resolve a nova instância da StockReductionViewModel
            // Atenção: Aqui assumimos que o ProductViewItem tem a lista de Batches carregada.
            // Se o ProductsViewModel carrega apenas dados resumidos, você pode precisar
            // primeiro buscar os detalhes do produto e seus lotes antes de instanciar o StockReductionViewModel.

            // **ASSUMIMOS QUE O SelectedProduct.Batches ESTÁ CARREGADO**.

            var stockReductionVm = new StockReductionViewModel(
                    productWithBatches, // <-- Usa o produto com lotes
                    _productsService,
                    scope.ServiceProvider.GetRequiredService<IStockReductionRepository>(),
                    scope.ServiceProvider.GetRequiredService<IUserService>()
                );

            // 3. Associa o evento de fechamento e o descarte do escopo
            stockReductionVm.RequestClose += () =>
            {
                if (scope is IDisposable disposableScope)
                {
                    disposableScope.Dispose();
                }
            };

            // 4. Associa o evento que será disparado após a baixa ser salva no DB
            stockReductionVm.StockReduced += OnStockReduced;

            // 5. Exibe a View
            var mainVm = App.ServiceProvider.GetRequiredService<MainViewModel>();
            mainVm.ExecuteShowView(stockReductionVm);

            await Task.CompletedTask;
        }

        // ============================
        // MANIPULADOR DE EVENTO PÓS-BAIXA
        // ============================

        // 🛑 EM ProductsViewModel.cs

        // 🛑 EM ProductsViewModel.cs (MÉTODO OnStockReduced)

        private async void OnStockReduced(int productId, decimal quantityReduced)
        {
            var existingItem = Products.FirstOrDefault(p => p.ProductId == productId);

            if (existingItem != null)
            {
                // 1. Recarrega a versão atualizada do produto do serviço
                var updatedProduct = await _productsService.GetProductViewByIdAsync(productId);

                if (updatedProduct != null)
                {
                    // 2. ✅ USA O MÉTODO UPDATEFROM
                    // Atualiza as propriedades do objeto existente. Isso dispara OnPropertyChanged
                    // DENTRO do objeto, o que é mais confiável que substituir o objeto inteiro.
                    existingItem.UpdateFrom(updatedProduct);
                }
            }

            // 3. Reaplica filtros e paginação (ainda é necessário se o item mudou de posição ou saiu de um filtro)
            ApplyFilters();
        }

        // ============================
        // LISTAS PRINCIPAIS
        // ============================
        public ObservableCollection<ProductViewItem> Products { get; set; } = new();

        private ObservableCollection<ProductViewItem> _filteredProducts = new();
        public ObservableCollection<ProductViewItem> FilteredProducts
        {
            get => _filteredProducts;
            set { _filteredProducts = value; OnPropertyChanged(); }
        }

        private ObservableCollection<ProductViewItem> _pagedProducts = new();
        public ObservableCollection<ProductViewItem> PagedProducts
        {
            get => _pagedProducts;
            set { _pagedProducts = value; OnPropertyChanged(); }
        }

        // ============================
        // FILTROS
        // ============================

        public string SortLabel => "Ordenar Por:";
        public string StatusLabel => "Status:";
        public string StockLabel => "Estoque:";

        public ObservableCollection<string> FilterStockItems { get; } =
            new() { "Tudo", "Sem Estoque", "Estoque Baixo", "Em Estoque" };

        public ObservableCollection<string> FilterStatusItems { get; } =
            new() { "Tudo", "Descontinuado", "Ativo" };

        public ObservableCollection<string> FilterSortItems { get; } =
            new() { "Tudo", "Data Validade", "Data Entrada", "Preço", "Data de Modificação" };

        public string SelectedStockFilter
        {
            get => CurrentStockFilter;
            set { CurrentStockFilter = value; ApplyFilters(); }
        }

        public string SelectedStatusFilter
        {
            get => CurrentStatusFilter;
            set { CurrentStatusFilter = value; ApplyFilters(); }
        }

        public string SelectedSortFilter
        {
            get => CurrentSortFilter;
            set { CurrentSortFilter = value; ApplyFilters(); }
        }

        private string _searchText = "";
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); /* ❌ REMOVIDO: ApplyFilters(); */ }
        }

        private string _currentStockFilter = "Tudo";
        public string CurrentStockFilter
        {
            get => _currentStockFilter;
            set { _currentStockFilter = value; OnPropertyChanged(); }
        }

        private string _currentStatusFilter = "Tudo";
        public string CurrentStatusFilter
        {
            get => _currentStatusFilter;
            set { _currentStatusFilter = value; OnPropertyChanged(); }
        }

        private string _currentSortFilter = "Tudo";
        public string CurrentSortFilter
        {
            get => _currentSortFilter;
            set { _currentSortFilter = value; OnPropertyChanged(); }
        }

        // ============================
        // PAGINAÇÃO
        // ============================
        public int CurrentPage { get; set; } = 1;

        private int _rowsPerPage = 10;
        public int TotalPages { get; set; }
        public string PageInfo => $"Página {CurrentPage} de {TotalPages}";

        // ============================
        // SELEÇÃO
        // ============================
        // A propriedade SelectedProduct é um ProductViewItem
        private ProductViewItem _selectedProduct;
        public ProductViewItem SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                _selectedProduct = value;
                OnPropertyChanged();  // Notifica a mudança para o binding na UI
            }
        }

        // ============================
        // COMANDOS
        // ============================
        public ICommand LoadedCommand => new AsyncRelayCommand(async () => await LoadProductsAsync());
        public ICommand OpenDetailsCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand NextPageCommand => new AsyncRelayCommand(() =>
        {
            NextPage();
            return Task.CompletedTask;
        });
        public ICommand PreviousPageCommand => new AsyncRelayCommand(() =>
        {
            PreviousPage();
            return Task.CompletedTask;
        });
        public ICommand SearchCommand => new AsyncRelayCommand(() =>
        {
            ApplyFilters();
            return Task.CompletedTask;
        });
        public ICommand SortCommand => new AsyncRelayCommand(() =>
        {
            ToggleSortOrder();
            return Task.CompletedTask;
        });
        public ICommand AddCommand => new AsyncRelayCommand(() =>
        {
            OpenAddWindow();
            return Task.CompletedTask;
        });

        // ============================
        // SORT ORDER
        // ============================
        private bool _isAscending = true;
        public bool IsAscending
        {
            get => _isAscending;
            set { _isAscending = value; OnPropertyChanged(); }
        }

        // ============================
        // LOAD PRODUCTS
        // ============================
        public async Task LoadProductsAsync()
        {
            var list = await _productsService.GetAllProductsAsync();
            Products.Clear();

            foreach (var p in list)
                Products.Add(p);

            FilteredProducts = new ObservableCollection<ProductViewItem>(Products);

            CurrentPage = 1;
            TotalPages = (int)Math.Ceiling((double)FilteredProducts.Count / RowsPerPage);
            UpdatePagedProducts();
            OnPropertyChanged(nameof(PageInfo));
        }

        // ============================
        // FILTROS
        // ============================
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

                    // Atualiza paginação
                    TotalPages = (int)Math.Ceiling((double)FilteredProducts.Count / RowsPerPage);
                    if (CurrentPage > TotalPages) CurrentPage = TotalPages;
                    UpdatePagedProducts();
                    OnPropertyChanged(nameof(PageInfo));
                }
            }
        }

        public void ApplyFilters()
        {
            IEnumerable<ProductViewItem> filtered = Products;

            // FILTRO ESTOQUE
            filtered = CurrentStockFilter switch
            {
                "Sem Estoque" => filtered.Where(p => p.StockQuantity == 0),
                "Estoque Baixo" => filtered.Where(p => p.StockQuantity > 0 && p.StockQuantity <= 5),
                "Em Estoque" => filtered.Where(p => p.StockQuantity > 5),
                _ => filtered
            };

            // FILTRO STATUS
            filtered = CurrentStatusFilter switch
            {
                "Descontinuado" => filtered.Where(p => p.Status == 0),
                "Ativo" => filtered.Where(p => p.Status == 1),
                _ => filtered
            };

            // PESQUISA
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var searchLower = SearchText.Trim().ToLowerInvariant();

                filtered = filtered.Where(p =>
                    // 1. Nomes Comuns e Completos (Correspondência Parcial)
                    p.CommonName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    p.FullName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||

                    // 2. Código de Barras (Correspondência Parcial/Exata)
                    (p.Barcode != null && p.Barcode.Contains(SearchText, StringComparison.OrdinalIgnoreCase)) ||

                    // 3. Código NCM (Correspondência Parcial/Exata)
                    (p.NcmCode != null && p.NcmCode.Contains(SearchText, StringComparison.OrdinalIgnoreCase)) ||

                    // 4. ID do Produto (Tenta converter o texto para int e comparar)
                    (int.TryParse(searchLower, out int productId) && p.ProductId == productId)
                );
            }

            // SORT
            filtered = CurrentSortFilter switch
            {
                "Data Validade" => IsAscending
        ? filtered.OrderBy(p => p.NearestExpirationDate ?? DateTime.MaxValue)
        : filtered.OrderByDescending(p => p.NearestExpirationDate ?? DateTime.MinValue),

                // 🎯 CORREÇÃO: Usar LatestEntryDate, que deve estar preenchido a partir do Max(batch.entry_date)
                "Data Entrada" => IsAscending
                    ? filtered.OrderBy(p => p.LatestEntryDate ?? DateTime.MaxValue)
                    : filtered.OrderByDescending(p => p.LatestEntryDate ?? DateTime.MinValue), // <== CORREÇÃO DE LÓGICA

                // 🎯 NOVO FILTRO: Usar a Data de Modificação (updated_at do ProductDetail)
                "Data de Modificação" => IsAscending
                    ? filtered.OrderBy(p => p.UpdatedAt ?? DateTime.MaxValue)
                    : filtered.OrderByDescending(p => p.UpdatedAt ?? DateTime.MinValue), // Se o UpdatedAt for um campo DateTime? na sua ProductViewItem

                "Preço" => IsAscending ? filtered.OrderBy(p => p.SalePrice)
                                         : filtered.OrderByDescending(p => p.SalePrice),

                _ => IsAscending ? filtered.OrderBy(p => p.ProductId)
                     : filtered.OrderByDescending(p => p.ProductId)
            };

            FilteredProducts = new ObservableCollection<ProductViewItem>(filtered);

            // RESET PAGE
            CurrentPage = 1;
            TotalPages = (int)Math.Ceiling((double)FilteredProducts.Count / RowsPerPage);

            UpdatePagedProducts();
            OnPropertyChanged(nameof(PageInfo));
        }

        // ============================
        // PAGINAÇÃO
        // ============================
        public void UpdatePagedProducts()
        {
            PagedProducts.Clear();

            foreach (var p in FilteredProducts
                     .Skip((CurrentPage - 1) * RowsPerPage)
                     .Take(RowsPerPage))
                PagedProducts.Add(p);

            OnPropertyChanged(nameof(PagedProducts));
        }

        public void NextPage()
        {
            if (CurrentPage < TotalPages)
            {
                CurrentPage++;
                UpdatePagedProducts();
                OnPropertyChanged(nameof(PageInfo));
            }
        }

        public void PreviousPage()
        {
            if (CurrentPage > 1)
            {
                CurrentPage--;
                UpdatePagedProducts();
                OnPropertyChanged(nameof(PageInfo));
            }
        }

        // ============================
        // SORT ORDER
        // ============================
        private void ToggleSortOrder()
        {
            IsAscending = !IsAscending;
            ApplyFilters();
        }

        // ============================
        // DETAILS
        // ============================

        private async Task OpenDetailsWindow()
        {
            if (SelectedProduct == null) { /* ... */ return; }

            // 1. 💡 CRIA UM NOVO ESCOPO DE SERVIÇO, MAS NÃO O DESCARTA.
            var scope = App.ServiceProvider.CreateScope();

            // 2. Resolve a nova instância do Service E do ViewModel dentro desse escopo
            var newServiceInstance = scope.ServiceProvider.GetRequiredService<ProductsService>();

            var vm = new ProductDetailsViewModel(SelectedProduct, newServiceInstance);

            // 3. Associa o descarte do escopo ao fechamento da ViewModel
            vm.RequestClose += () =>
            {
                // Garante que o escopo seja descartado quando a janela fechar.
                if (scope is IDisposable disposableScope)
                {
                    disposableScope.Dispose();
                }
            };

            // 4. O resto da lógica permanece a mesma
            vm.ProductSaved += UpdateProductInCollection;

            var mainVm = App.ServiceProvider.GetRequiredService<MainViewModel>();
            mainVm.ExecuteShowView(vm);
        }

        // NOVO MÉTODO: Trata o evento ProductSaved
        private void UpdateProductInCollection(ProductViewItem updatedProduct)
        {
            // 1. Procura o item na coleção principal (Products)
            var oldItemInProducts = Products.FirstOrDefault(p => p.ProductId == updatedProduct.ProductId);

            if (oldItemInProducts != null)
            {
                // 2. Substitui a instância na ObservableCollection principal
                var index = Products.IndexOf(oldItemInProducts);
                if (index >= 0)
                {
                    Products[index] = updatedProduct; // Substitui o objeto antigo pelo atualizado
                }
            }

            // 3. Reaplica os filtros e a paginação para que o item apareça corretamente na DataGrid.
            ApplyFilters();
        }

        // ============================
        // DELETE
        // ============================
        private async Task DeleteProductAsync(object parameter)
        {
            // Se o parâmetro for um ProductViewItem, converta para Product
            var productToDelete = parameter as ProductViewItem;

            if (productToDelete == null)
            {
                // Se não for um ProductViewItem, tente usar o SelectedProduct
                productToDelete = SelectedProduct;
            }

            if (productToDelete == null) return;

            // Converte o ProductViewItem para Product
            var product = ProductViewItem.ToProduct(productToDelete);

            // Pergunta ao usuário se deseja excluir
            var result = MsgBox.Show(
                $"Deseja realmente excluir o produto:\n\n{productToDelete.CommonName}?",
                "Excluir Produto",
                MessageBoxType.DeleteWarning,
                MessageBoxButtons.YesNoCancel
            );

            if (result != MessageBoxResultEx.Yes) return;

            // Deleta o produto (usando o Product real)
            await _repo.DeleteAsync(product.product_id);

            // Remove da lista de produtos na interface
            Products.Remove(productToDelete);
            FilteredProducts.Remove(productToDelete);

            // Atualiza a navegação paginada
            TotalPages = (int)Math.Ceiling((double)FilteredProducts.Count / RowsPerPage);
            if (CurrentPage > TotalPages)
                CurrentPage = TotalPages;

            UpdatePagedProducts();
            OnPropertyChanged(nameof(PageInfo));
        }

        // ============================
        // ROW COUNT
        // ============================
        public int DetectAutoRowCount()
        {
            double w = SystemParameters.PrimaryScreenWidth;
            double h = SystemParameters.PrimaryScreenHeight;

            if (w >= 1920 && h >= 1080) return 20;
            if (w >= 1600 && h >= 900) return 15;
            if (w >= 1366 && h >= 768) return 10;
            return 8;
        }

        // ============================
        // ADD (placeholder)
        // ============================
        private void OpenAddWindow()
        {
            // 1. CRIA UM NOVO ESCOPO DE SERVIÇO, MAS NÃO O DESCARTA IMEDIATAMENTE.
            // O descarte será responsabilidade da MainViewModel/estrutura que exibe a view.
            // Para simplificar, vamos assumir que a MainViewModel é responsável por fechar/descartar IDetailView.
            var scope = App.ServiceProvider.CreateScope();

            // 2. Resolve a nova instância do Service E do ViewModel dentro desse escopo
            var newServiceInstance = scope.ServiceProvider.GetRequiredService<ProductsService>();

            // **INSTANCIA A NOVA VIEWMODEL DE ADIÇÃO**
            var vm = new AddProductViewModel(newServiceInstance);

            vm.RequestClose += () =>
            {
                // Garante que o escopo seja descartado quando a janela fechar.
                // Se a MainViewModel já lida com o descarte, isso é redundante, mas seguro.
                if (scope is IDisposable disposableScope)
                {
                    disposableScope.Dispose();
                }
            };

            var mainVm = App.ServiceProvider.GetRequiredService<MainViewModel>();
            mainVm.ExecuteShowView(vm);
        }
    }
}