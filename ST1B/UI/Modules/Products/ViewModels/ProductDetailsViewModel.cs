using ST1B.Core.Services;
using ST1B.UI.Core.Components.MessageBox;
using ST1B.UI.Core.Interfaces;
using ST1B.UI.Core.ViewModels;
using ST1B.UI.Modules.Products.Items;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using MsgBox = ST1B.UI.Core.Components.MessageBox.MessageBox;

namespace ST1B.UI.Modules.Products.ViewModels
{
    public class ProductDetailsViewModel : ViewModelBase, IDetailView
    {
        // ============================
        // PROPRIEDADES PRINCIPAIS
        // ============================

        private ProductViewItem _productViewItem;
        private readonly ProductsService _service;
        public event Action RequestClose;
        public event Action<ProductViewItem> ProductSaved;
        // Propriedade para o Produto
        public ProductViewItem Product
        {
            get => _productViewItem;
            set
            {
                if (_productViewItem != value)
                {
                    // O objeto a ser editado é o CLONE do objeto de origem (value).
                    _productViewItem = value?.Clone();
                    OnPropertyChanged();
                    LoadProductFields(); // Carregar campos quando o produto for atribuído

                    // É crucial também atualizar o backup original para o objeto que foi passado:
                    _originalProductBackup = value?.Clone();
                }
            }
        }

        // ============================
        // PROPRIEDADES DE EMBALAGEM
        // ============================

        private ObservableCollection<PackagingViewItem> _packagingOptions;
        public ObservableCollection<PackagingViewItem> PackagingOptions
        {
            get => _packagingOptions;
            set { _packagingOptions = value; OnPropertyChanged(); }
        }

        private PackagingViewItem _selectedPackaging;
        public PackagingViewItem SelectedPackaging
        {
            get => _selectedPackaging;
            set
            {
                if (_selectedPackaging != value)
                {
                    _selectedPackaging = value;
                    OnPropertyChanged();
                    // 💡 IMPORTANTE: Atualiza o ProductViewItem subjacente
                    if (Product != null && value != null)
                    {
                        Product.PackagingId = value.PackagingId;
                        Product.PackagingDetails = value.Description;
                    }
                }
            }
        }

        // Campos expostos para a View
        public int ProductId { get; private set; }
        public string Barcode { get; private set; }
        public string FullName { get; private set; }
        public string CommonName { get; private set; }
        public string NcmCode { get; private set; }

        public decimal CostPrice { get; private set; }
        public decimal SalePrice { get; private set; }
        public decimal DiscountAmount { get; private set; }
        public decimal Margin => SalePrice - CostPrice;

        public decimal StockQuantity { get; private set; }
        public string StockStatus { get; private set; }

        public int PackagingId { get; private set; }
        public string PackagingDetails { get; private set; }

        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        public string StatusText { get; private set; }
        public ObservableCollection<BatchViewItem> Batches { get; set; } = new();

        private BatchViewItem _selectedBatch;
        public BatchViewItem SelectedBatch
        {
            get => _selectedBatch;
            set { _selectedBatch = value; OnPropertyChanged(); }
        }

        public ObservableCollection<string> StatusOptions { get; } =
            new ObservableCollection<string> { "Ativo", "Descontinuado" };

        // ============================
        // COMANDOS
        // ============================

        private bool _isEditingMode;
        public bool IsEditingMode
        {
            get => _isEditingMode;
            set
            {
                _isEditingMode = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsReadOnlyMode));
            }
        }

        public bool IsReadOnlyMode => !IsEditingMode;

        // Comandos para alternar os modos
        public ICommand EditCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand CloseCommand { get; }

        // ============================
        // CONSTRUTOR
        // ============================

        private ProductViewItem _originalProductBackup;

        public ProductDetailsViewModel(ProductViewItem product, ProductsService service)
        {
            Product = product;
            _service = service;

            EditCommand = new AsyncRelayCommand(async () =>
            {
                // cria backup antes de editar
                _originalProductBackup = Product.Clone();
                IsEditingMode = true;
                await Task.CompletedTask;
            });

            SaveCommand = new AsyncRelayCommand(async () =>
            {
                await SaveProductAsync();
                Keyboard.ClearFocus();
            });

            CancelCommand = new AsyncRelayCommand(async () =>
            {
                if (IsEditingMode)
                {
                    // Restaura o backup
                    Product = _originalProductBackup.Clone();
                    IsEditingMode = false;
                }

                await Task.CompletedTask;
            });

            CloseCommand = new AsyncRelayCommand(async () =>
            {
                RequestClose?.Invoke(); // Aciona o fechamento da janela
                await Task.CompletedTask;
            });

            LoadPackagingOptionsAsync();
        }

        // ============================
        // CARREGAR DADOS DO PRODUTO
        // ============================

        private void LoadProductFields()
        {
            if (Product == null)
                return;

            ProductId = Product.ProductId;
            Barcode = Product.Barcode;
            FullName = Product.FullName;
            CommonName = Product.CommonName;
            NcmCode = Product.NcmCode;

            CostPrice = Product.CostPrice;
            SalePrice = Product.SalePrice;

            StockQuantity = Product.StockQuantity;
            StockStatus = GetStockStatus(Product.StockQuantity);

            PackagingDetails = Product.PackagingDetails;

            // Carrega a coleção de lotes
            Batches = Product.Batches;

            // 💡 NOVO: Seleciona o primeiro lote por padrão, se houver
            SelectedBatch = Batches.FirstOrDefault();

            CreatedAt = Product.CreatedAt;
            UpdatedAt = Product.LastUpdate;

            StatusText = Product.Status == 1 ? "Ativo" : "Descontinuado";

            PackagingDetails = Product.PackagingDetails;
            SelectedPackaging = PackagingOptions?.FirstOrDefault(
                p => p.PackagingId == Product.PackagingId);

            OnPropertyChanged(null); // Atualiza todos os bindings da view
        }

        private async void LoadPackagingOptionsAsync()
        {
            // Carrega as opções de embalagem do serviço
            PackagingOptions = await _service.GetAllPackagingsAsync();

            // Se o produto já estiver carregado, tente selecionar a embalagem correta.
            if (Product != null)
            {
                SelectedPackaging = PackagingOptions?.FirstOrDefault(
                    p => p.PackagingId == Product.PackagingId);
            }
        }

        // Função para retornar o status de estoque
        private string GetStockStatus(decimal qty)
        {
            if (qty == 0) return "Sem Estoque";
            if (qty <= 5) return "Estoque Baixo";
            return "Em Estoque";
        }

        // ============================
        // IMPLEMENTAÇÃO DO MÉTODO LoadDetails
        // ============================

        public void LoadDetails(object parameter)
        {
            if (parameter is ProductViewItem productViewItem)
            {
                Product = productViewItem; // Atribui o produto e carrega seus detalhes
            }
            else
            {
                throw new ArgumentException("Parâmetro inválido para carregar os detalhes.");
            }
        }

        // ============================
        // CHAMADAS
        // ============================

        private async Task SaveProductAsync()
        {
            if (Product == null) return;

            var result = MsgBox.Show(
                    $"Deseja salvar as alterações do produto:\n\n{Product.CommonName}?",
                    "Salvar Produto",
                    MessageBoxType.Warning,
                    MessageBoxButtons.YesNoCancel
                );

            if (result != MessageBoxResultEx.Yes) return;

            await _service.SaveProductAsync(Product); // Salva

            IsEditingMode = false;

            // NOVO: Dispara o evento, enviando a instância atualizada do produto
            ProductSaved?.Invoke(Product);
        }
    }
}