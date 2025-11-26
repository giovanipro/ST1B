using ST1B.Core.Services;
using ST1B.UI.Core.Components.MessageBox;
using ST1B.UI.Core.Interfaces;
using ST1B.UI.Core.ViewModels;
using ST1B.UI.Modules.People.Items;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using MsgBox = ST1B.UI.Core.Components.MessageBox.MessageBox;

namespace ST1B.UI.Modules.People.ViewModels
{
    // A AddPeopleViewModel se assemelha à PeopleDetailsViewModel, mas é otimizada para a criação.
    public class AddPeopleViewModel : ViewModelBase, IDetailView
    {
        // ============================
        // PROPRIEDADES DE SERVIÇO/DATA
        // ============================
        private PeopleViewItem _newPeople;
        private readonly PeopleService _service;

        // Eventos
        public event Action RequestClose;
        public event Action<PeopleViewItem> PeopleAdded;

        /// <summary> O novo item de Pessoa a ser criado. </summary>
        public PeopleViewItem People
        {
            get => _newPeople;
            set { _newPeople = value; OnPropertyChanged(); }
        }

        // ============================
        // PROPRIEDADES DE LISTAS E COMBOBOX
        // ============================

        private ObservableCollection<PeopleTypeOption> _peopleTypeOptions; // <- MUDANÇA AQUI
        public ObservableCollection<PeopleTypeOption> PeopleTypeOptions
        {
            get => _peopleTypeOptions;
            set { _peopleTypeOptions = value; OnPropertyChanged(); }
        }

        private ObservableCollection<string> _statusOptions;
        public ObservableCollection<string> StatusOptions
        {
            get => _statusOptions;
            set { _statusOptions = value; OnPropertyChanged(); }
        }

        private PeopleAddressItem _selectedAddress;
        /// <summary> O endereço selecionado na lista para edição detalhada. </summary>
        public PeopleAddressItem SelectedAddress
        {
            get => _selectedAddress;
            set { _selectedAddress = value; OnPropertyChanged(); }
        }

        // ============================
        // COMANDOS
        // ============================

        public bool IsEditingMode => true;
        public ICommand SaveCommand { get; }
        public ICommand CloseCommand { get; }
        public ICommand AddAddressCommand { get; }
        public ICommand RemoveAddressCommand { get; }

        // ============================
        // CONSTRUTOR
        // ============================

        public AddPeopleViewModel(PeopleService service)
        {
            _service = service;

            // 1. Inicializa o novo objeto People
            People = new PeopleViewItem
            {
                Addresses = new ObservableCollection<PeopleAddressItem>()
            };

            // 2. Inicializa os comandos
            SaveCommand = new AsyncRelayCommand(SavePeopleAsync, CanSavePeople);

            CloseCommand = new AsyncRelayCommand(CloseViewAsync);
            AddAddressCommand = new AsyncRelayCommand(AddAddressAsync);
            RemoveAddressCommand = new AsyncRelayCommand<PeopleAddressItem>(RemoveAddressAsync);

            // 3. Carrega opções de ComboBox
            LoadOptions();

            // 4. Inicializa valores padrão
            InitializeDefaults();
        }

        // ============================
        // LÓGICA DE CARREGAMENTO
        // ============================

        private void LoadOptions()
        {
            // Opções de Tipo de Pessoa
            PeopleTypeOptions = new ObservableCollection<PeopleTypeOption>
            {
                new PeopleTypeOption { people_type = "Física", Description = "Pessoa Física (CPF)" },
                new PeopleTypeOption { people_type = "Jurídica", Description = "Pessoa Jurídica (CNPJ)" }
            };

            // Opções de Status
            StatusOptions = new ObservableCollection<string> { "Ativo", "Inativo" };
        }

        private void InitializeDefaults()
        {
            // Define valores padrão para campos essenciais no modo de Adição
            People.PeopleType = "Física"; // Valor padrão
            People.Status = 1; // Ativo (int)
        }

        // ============================
        // IMPLEMENTAÇÃO DA INTERFACE IDetailView
        // ============================

        public void LoadDetails(object parameter)
        {
            // Não usado em AddPeopleViewModel, pois estamos criando um novo.
            throw new NotSupportedException("AddPeopleViewModel é para criação e não suporta LoadDetails.");
        }

        // ============================
        // LÓGICA DE ENDEREÇO
        // ============================

        private async Task AddAddressAsync()
        {
            // 🛑 CORRIGIDO: Atribuição da nova instância à variável newAddress
            var newAddress = new PeopleAddressItem { Country = "BRASIL", StateAbbr = "SP" };
            People.Addresses.Add(newAddress);
            SelectedAddress = newAddress; // Seleciona o novo item para edição imediata
            await Task.CompletedTask;
        }

        // 🛑 Convertido para async Task
        private async Task RemoveAddressAsync(PeopleAddressItem addressToRemove)
        {
            if (addressToRemove == null)
            {
                await Task.CompletedTask;
                return;
            }

            var result = MsgBox.Show($"Tem certeza que deseja remover o endereço:\n{addressToRemove.StreetName}, {addressToRemove.Number}?",
                                     "Remover Endereço", MessageBoxType.Warning, MessageBoxButtons.YesNo);

            if (result == MessageBoxResultEx.Yes)
            {
                People.Addresses.Remove(addressToRemove);

                // Limpa o painel de detalhes se o item removido era o selecionado
                if (SelectedAddress == addressToRemove)
                {
                    SelectedAddress = null;
                }
            }
            await Task.CompletedTask;
        }

        // ============================
        // LÓGICA DE SALVAR
        // ============================

        private bool CanSavePeople()
        {
            // Validação mínima: LegalName e TaxId devem ser preenchidos.
            return !string.IsNullOrWhiteSpace(People?.LegalName) &&
                               !string.IsNullOrWhiteSpace(People?.TaxId);
        }

        private async Task SavePeopleAsync()
        {
            if (!CanSavePeople())
            {
                MsgBox.Show("Os campos Razão Social/Nome Legal e CPF/CNPJ são obrigatórios.", "Erro de Validação", MessageBoxType.Error);
                return;
            }

            // Você pode adicionar validação extra aqui (ex: garantir que pelo menos 1 endereço existe)
            if (People.Addresses.Count == 0)
            {
                MsgBox.Show("É necessário cadastrar pelo menos um endereço.", "Erro de Validação", MessageBoxType.Error);
                return;
            }

            var result = MsgBox.Show(
$"Deseja salvar a nova Pessoa:\n\n{People.LegalName}?",
                "Salvar Nova Pessoa",
                MessageBoxType.Info,
                MessageBoxButtons.YesNo
            );

            if (result != MessageBoxResultEx.Yes) return;

            // 1. Chama o serviço para salvar a NOVA pessoa (o serviço fará o mapeamento e o Save dos endereços)
            var savedPeople = await _service.SavePeopleAsync(People);

            // 2. Verifica se a pessoa foi salva (simulando que o ID foi gerado)
            if (savedPeople != null && savedPeople.PeopleId > 0)
            {
                // Dispara o evento de sucesso
                PeopleAdded?.Invoke(savedPeople);

                // Fecha a janela de cadastro
                CloseViewAsync();
            }
            else
            {
                MsgBox.Show("Não foi possível salvar a Pessoa.", "Erro ao Salvar", MessageBoxType.Error);
            }
        }

        // ============================
        // LÓGICA DE FECHAR
        // ============================

        private async Task CloseViewAsync()
        {
            RequestClose?.Invoke();
            await Task.CompletedTask;
        }
    }
}