using ST1B.Core.Entities; // Sua classe StockReduction
using ST1B.Core.Interfaces;
using ST1B.Core.Services;
using ST1B.UI.Core.Components.MessageBox;
using ST1B.UI.Core.Interfaces;
using ST1B.UI.Core.ViewModels;
using ST1B.UI.Modules.Products.Items;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using MsgBox = ST1B.UI.Core.Components.MessageBox.MessageBox;

namespace ST1B.UI.Modules.Products.ViewModels
{
    public class StockReductionViewModel : ViewModelBase, IDetailView
    {
        // ============================
        // DEPENDÊNCIAS
        // ============================
        private readonly ProductsService _productsService;
        private readonly IStockReductionRepository _stockReductionRepo;
        private readonly IUserService _userService;
        private readonly ProductViewItem _sourceProduct;

        // Eventos
        public event Action RequestClose;
        // Notifica a ViewModel pai com o ID do produto e a quantidade reduzida para atualização
        public event Action<int, decimal> StockReduced;

        // ============================
        // PROPRIEDADES DE DADOS DA BAIXA
        // ============================
        public string HeaderTitle => $"Baixa de Estoque para: {_sourceProduct?.CommonName}";

        // Combobox (Lote)
        private BatchViewItem _selectedBatch;
        public BatchViewItem SelectedBatch
        {
            get => _selectedBatch;
            set
            {
                _selectedBatch = value;
                OnPropertyChanged();

                // CORREÇÃO: Verifica se o comando não é nulo antes de chamar o RaiseCanExecuteChanged()
                if (ReduceStockCommand is AsyncRelayCommand asyncCommand)
                {
                    asyncCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public ObservableCollection<BatchViewItem> Batches { get; set; } = new();

        // TextBox (Quantidade)
        private decimal _reductionQuantity;
        public decimal ReductionQuantity
        {
            get => _reductionQuantity;
            set
            {
                if (value < 0) value = 0;
                _reductionQuantity = value;
                OnPropertyChanged();

                // CORREÇÃO AQUI: Verifica se o comando não é nulo
                if (ReduceStockCommand is AsyncRelayCommand asyncCommand)
                {
                    asyncCommand.RaiseCanExecuteChanged();
                }
            }
        }

        // TextBox (Motivo)
        private string _reductionReason;
        public string ReductionReason
        {
            get => _reductionReason;
            set
            {
                _reductionReason = value;
                OnPropertyChanged();

                // CORREÇÃO AQUI: Verifica se o comando não é nulo
                if (ReduceStockCommand is AsyncRelayCommand asyncCommand)
                {
                    asyncCommand.RaiseCanExecuteChanged();
                }
            }
        }

        // ============================
        // CONSTRUTOR
        // ============================
        public StockReductionViewModel(
            ProductViewItem product,
            ProductsService productsService,
            IStockReductionRepository stockReductionRepo,
            IUserService userService)
        {
            _sourceProduct = product ?? throw new ArgumentNullException(nameof(product));
            _productsService = productsService;
            _stockReductionRepo = stockReductionRepo;
            _userService = userService;
            ReduceStockCommand = new AsyncRelayCommand(ReduceStockAsync, CanReduceStock);

            LoadBatchData();

            CloseCommand = new AsyncRelayCommand(async () => { RequestClose?.Invoke(); await Task.CompletedTask; });
        }

        // ============================
        // MÉTODOS DE DADOS
        // ============================

        private void LoadBatchData()
        {
            // Filtra e ordena: Baixar apenas lotes com estoque > 0.
            var availableBatches = _sourceProduct.Batches
                .Where(b => b.Quantity > 0)
                .OrderBy(b => b.NearestExpirationDate) // Sugestão: FIFO/FEFO
                .ToList();

            Batches = new ObservableCollection<BatchViewItem>(availableBatches);
            SelectedBatch = Batches.FirstOrDefault();
        }

        // ============================
        // COMANDOS E AÇÕES
        // ============================

        public ICommand CloseCommand { get; }
        public ICommand ReduceStockCommand { get; }

        private bool CanReduceStock(object parameter)
        {
            // A lógica de validação do comando:

            // 1. Lote deve estar selecionado
            if (SelectedBatch == null) return false;

            // 2. Quantidade deve ser positiva
            if (ReductionQuantity <= 0) return false;

            // 3. Quantidade não pode exceder o estoque do lote
            if (ReductionQuantity > SelectedBatch.Quantity) return false;

            // 4. Motivo deve ser preenchido
            if (string.IsNullOrWhiteSpace(ReductionReason)) return false;

            return true;
        }

        private async Task ReduceStockAsync()
        {
            if (!CanReduceStock(null))
            {
                MsgBox.Show($"Verifique se o Lote, Quantidade (máx: {SelectedBatch?.Quantity ?? 0}) e Motivo estão preenchidos corretamente.", "Erro de Validação", MessageBoxType.Error);
                return;
            }

            var result = MsgBox.Show(
                $"Confirma a baixa de **{ReductionQuantity}** unidades do produto **{_sourceProduct.CommonName}** (Lote: {SelectedBatch.BatchCode})?",
                "Confirmação de Baixa de Estoque",
                MessageBoxType.Warning,
                MessageBoxButtons.YesNo
            );

            if (result != MessageBoxResultEx.Yes) return;

            try
            {
                // 1. Cria a entidade StockReduction usando a sua estrutura correta
                var reduction = new StockReduction
                {
                    // Propriedades FK
                    BatchId = SelectedBatch.BatchId,
                    ProductId = _sourceProduct.ProductId,
                    UserId = _userService.GetLoggedInUserId(),

                    // Propriedades de Dados
                    ReductionQuantity = ReductionQuantity,
                    ReductionReason = ReductionReason,

                    // Propriedade de Auditoria
                    ReducedAt = DateTime.Now
                };

                // 2. Salva no repositório (O repositório é responsável por persistir a baixa
                // e atualizar o estoque do lote/produto)
                await _stockReductionRepo.AddReductionAsync(reduction);

                // 3. Notifica a ViewModel pai (ProductsViewModel) para atualizar a grade principal
                StockReduced?.Invoke(_sourceProduct.ProductId, ReductionQuantity);

                // 4. Feedback e Fechamento
                MsgBox.Show("Baixa de estoque registrada com sucesso!", "Sucesso", MessageBoxType.Info);
                RequestClose?.Invoke();
            }
            catch (Exception ex)
            {
                MsgBox.Show($"Erro ao registrar a baixa de estoque: {ex.Message}", "Erro Crítico", MessageBoxType.Error);
            }
        }

        // ============================
        // IDetailView IMPLEMENTAÇÃO
        // ============================

        public void LoadDetails(object parameter)
        {
            // Não é necessário implementar se o produto for passado no construtor.
        }
    }
}