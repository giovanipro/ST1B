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
using System.Linq;

namespace ST1B.UI.Modules.Products.ViewModels
{
    // A nova ViewModel deve ser parecida com ProductDetailsViewModel,
    // mas otimizada para a criação.
    public class AddProductViewModel : ViewModelBase, IDetailView
    {
        // ============================
        // PROPRIEDADES PRINCIPAIS
        // ============================

        private ProductViewItem _newProduct;
        private readonly ProductsService _service;

        // Eventos para comunicação com a ViewModel que a chamou (ProductsViewModel)
        public event Action RequestClose;
        public event Action<ProductViewItem> ProductAdded;

        // Propriedade para o Produto (NÃO precisa de clone, pois é novo)
        public ProductViewItem Product
        {
            get => _newProduct;
            set { _newProduct = value; OnPropertyChanged(); LoadProductFields(); }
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
                    // Atualiza o ProductViewItem subjacente
                    if (Product != null && value != null)
                    {
                        Product.PackagingId = value.PackagingId;
                        Product.PackagingDetails = value.Description;
                    }
                }
            }
        }

        // Campos expostos para a View (Propriedades para Bindings de Edição)
        // Usamos as propriedades do ProductViewItem diretamente para o TwoWay Binding na View,
        // mas precisamos chamá-las de forma mais eficiente:

        // Exemplo:
        // public string Barcode
        // { 
        //     get => Product?.Barcode;
        //     set { if (Product != null) Product.Barcode = value; OnPropertyChanged(); }
        // }
        // O restante dos campos pode seguir este padrão ou ser feito diretamente na View 
        // se o Product for atribuído como DataContext, mas para validação e notificação 
        // de campos individuais, o ideal é expor como no ProductDetailsViewModel,
        // mas com setters que atualizam o objeto `Product`.

        // Nota: Para simplificar, vou manter a estrutura do ProductDetailsViewModel
        // para os campos que podem ser editados, usando o objeto Product diretamente.
        // **Neste caso, a View deve usar um TwoWay Binding direto para as propriedades 
        // do objeto 'Product' (ex: Text="{Binding Product.CommonName, Mode=TwoWay}")**

        // Se fosse estritamente necessário expor cada campo:
        // public string FullName { get; set; } // O setter chamaria OnPropertyChanged
        // ...

        // ============================
        // COMANDOS
        // ============================

        // O modo de edição deve ser sempre true (IsEditingMode = true por padrão)
        public bool IsEditingMode => true;
        public bool IsReadOnlyMode => false;

        // Comandos de Salvar e Fechar
        public ICommand SaveCommand { get; }
        public ICommand CloseCommand { get; }

        // ============================
        // CONSTRUTOR
        // ============================

        public AddProductViewModel(ProductsService service)
        {
            _service = service;

            // Inicializa um novo ProductViewItem VAZIO
            Product = new ProductViewItem();

            SaveCommand = new AsyncRelayCommand(async () =>
            {
                await SaveProductAsync();
                Keyboard.ClearFocus();
            });

            CloseCommand = new AsyncRelayCommand(async () =>
            {
                RequestClose?.Invoke(); // Aciona o fechamento da janela
                await Task.CompletedTask;
            });

            LoadPackagingOptionsAsync();
        }

        // ============================
        // CARREGAR DADOS DO PRODUTO (e opções)
        // ============================

        private void LoadProductFields()
        {
            // Chamado na atribuição do Product. 
            // Para adição, este método pode inicializar valores padrão se necessário.

            // Exemplo de inicialização de campos:
            if (Product != null)
            {
                Product.Status = 1; // Ativo por padrão
                // Outras inicializações...
            }
        }

        private async void LoadPackagingOptionsAsync()
        {
            // Carrega as opções de embalagem do serviço
            PackagingOptions = await _service.GetAllPackagingsAsync();

            // Opcional: pré-selecionar uma embalagem padrão ou a primeira
            SelectedPackaging = PackagingOptions?.FirstOrDefault();
        }

        // ============================
        // IMPLEMENTAÇÃO DO MÉTODO LoadDetails (Obrigatório pela IDetailView, mas não usado para adição)
        // ============================

        public void LoadDetails(object parameter)
        {
            // Não usado em AddProductViewModel, pois estamos criando um novo.
            // Poderia lançar uma exceção ou simplesmente retornar.
            throw new NotSupportedException("AddProductViewModel é para criação de novo produto e não suporta LoadDetails.");
        }

        // ============================
        // CHAMADAS
        // ============================

        private async Task SaveProductAsync()
        {
            if (Product == null) return;

            // 1. Validação (Implementação completa de validação não está aqui, mas deve ser considerada)
            if (string.IsNullOrWhiteSpace(Product.CommonName))
            {
                MsgBox.Show("O nome comum do produto é obrigatório.", "Erro de Validação", MessageBoxType.Error);
                return;
            }

            var result = MsgBox.Show(
                $"Deseja salvar o novo produto:\n\n{Product.CommonName}?",
                "Salvar Novo Produto",
                MessageBoxType.Info,
                MessageBoxButtons.YesNo
            );

            if (result != MessageBoxResultEx.Yes) return;

            // 2. Chama o serviço para salvar o NOVO produto
            var savedProduct = await _service.SaveProductAsync(Product); // <== CHAMADA CORRIGIDA

            // 3. Verifica se o produto foi salvo (se o ID foi gerado)
            if (savedProduct != null && savedProduct.ProductId > 0)
            {
                // Dispara o evento, enviando a instância do produto recém-criado
                ProductAdded?.Invoke(savedProduct); // <== USA savedProduct

                // Fecha a janela de cadastro
                RequestClose?.Invoke();
            }
            else
            {
                MsgBox.Show("Não foi possível salvar o produto.", "Erro ao Salvar", MessageBoxType.Error);
            }
        }
    }
}