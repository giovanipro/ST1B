using ST1B.Core.Data.Entities;
using ST1B.Core.Services;
using ST1B.UI.Core.Components.MessageBox;
using ST1B.UI.Core.Interfaces;
using ST1B.UI.Core.ViewModels;
using ST1B.UI.Modules.People.Items;
using System;
using System.Collections.ObjectModel;
using System.Linq; // Adicionado para FirstOrDefault (em RemoveAddress)
using System.Threading.Tasks;
using System.Windows.Input;
using MsgBox = ST1B.UI.Core.Components.MessageBox.MessageBox;

namespace ST1B.UI.Modules.People.ViewModels
{
    // 🛑 Renomeado de ProductDetailsViewModel
    public class PeopleDetailsViewModel : ViewModelBase, IDetailView
    {
        // ============================
        // PROPRIEDADES PRINCIPAIS E SERVIÇOS
        // ============================
        private readonly PeopleService _service;
        public event Action RequestClose;
        public event Action<PeopleViewItem> PeopleSaved;

        private PeopleViewItem _people;
        public PeopleViewItem People
        {
            get => _people;
            set { _people = value; OnPropertyChanged(); }
        }

        private PeopleViewItem _originalPeopleBackup;

        // 💡 Esta propriedade é crucial para o binding da seção de Detalhes do Endereço.
        // ============================
        // GESTÃO DE ENDEREÇOS
        // ============================
        private PeopleAddressItem _selectedAddress;
        public PeopleAddressItem SelectedAddress
        {
            get => _selectedAddress;
            set { _selectedAddress = value; OnPropertyChanged(); }
        }

        public ObservableCollection<string> StatusOptions { get; } =
            new ObservableCollection<string> { "Ativo", "Inativo" };
        public ObservableCollection<string> TypeOptions { get; } =
            new ObservableCollection<string> { "Física", "Jurídica" };


        // ============================
        // CONTROLES DE MODO DE EDIÇÃO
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

        // ============================
        // MÉTODOS DE ENDEREÇO (NOVOS)
        // ============================
        private async Task AddAddressAsync()
        {
            // People.Addresses é do tipo ObservableCollection<PeopleAddressItem>
            if (People.Addresses == null)
            {
                // Este código só seria executado se a propriedade Addresses em PeopleViewItem não inicializasse.
                // Mas, por segurança, garanta que a inicialização usa o tipo correto.
                People.Addresses = new ObservableCollection<PeopleAddressItem>();
            }

            // Cria um novo item de visualização (PeopleAddressItem)
            var newAddress = new PeopleAddressItem { PeopleId = People.PeopleId };
            People.Addresses.Add(newAddress);
            SelectedAddress = newAddress;

            await Task.CompletedTask;
        }

        private async Task RemoveAddressAsync(PeopleAddressItem address)
        {
            if (address == null || People.Addresses == null) return;

            var result = MsgBox.Show(
                "Tem certeza que deseja remover este endereço?",
                "Confirmação de Remoção",
                MessageBoxType.Warning,
                MessageBoxButtons.YesNo
            );

            if (result == MessageBoxResultEx.Yes)
            {
                People.Addresses.Remove(address);
                if (SelectedAddress == address)
                {
                    SelectedAddress = People.Addresses.FirstOrDefault();
                }
            }
            await Task.CompletedTask;
        }

        public bool IsReadOnlyMode => !IsEditingMode;

        // Comandos para alternar os modos
        public ICommand EditCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand CloseCommand { get; }
        public ICommand AddAddressCommand { get; }
        public ICommand RemoveAddressCommand { get; }

        // ============================
        // CONSTRUTOR
        // ============================

        // 🛑 Construtor ajustado para receber PeopleViewItem e PeopleService
        public PeopleDetailsViewModel(PeopleService service)
        {
            _service = service;

            People = new PeopleViewItem();
            if (People.Addresses == null)
            {
                People.Addresses = new ObservableCollection<PeopleAddressItem>();
            }
            _originalPeopleBackup = People.Clone();
            IsEditingMode = false;

            EditCommand = new AsyncRelayCommand(async () =>
            {
                _originalPeopleBackup = People.Clone();
                IsEditingMode = true;
                await Task.CompletedTask;
            });

            SaveCommand = new AsyncRelayCommand(async () =>
            {
                await SavePeopleAsync();
                // Limpar o foco é uma boa prática para forçar a atualização do binding final
                Keyboard.ClearFocus();
            });

            CancelCommand = new AsyncRelayCommand(async () =>
            {
                if (IsEditingMode)
                {
                    // Restaura o backup
                    People = _originalPeopleBackup.Clone();
                    IsEditingMode = false;
                    SelectedAddress = People.Addresses?.FirstOrDefault(); // Restaura a seleção se houver
                }
                await Task.CompletedTask;
            });

            CloseCommand = new AsyncRelayCommand(async () =>
            {
                RequestClose?.Invoke();
                await Task.CompletedTask;
            });

            AddAddressCommand = new AsyncRelayCommand(AddAddressAsync);
            RemoveAddressCommand = new AsyncRelayCommand<PeopleAddressItem>(RemoveAddressAsync);
        }

        // ============================
        // CARREGAR DADOS DA PESSOA
        // ============================

        public async Task LoadPeople(int peopleId)
        {
            if (peopleId <= 0)
            {
                People = new PeopleViewItem();
                People.Addresses = new ObservableCollection<PeopleAddressItem>();
                _originalPeopleBackup = People.Clone();
                IsEditingMode = true;
                SelectedAddress = People.Addresses.FirstOrDefault();
                return;
            }

            // Assume que _service.GetPeopleViewByIdAsync retorna PeopleViewItem
            var loadedPeople = await _service.GetPeopleViewByIdAsync(peopleId);

            if (loadedPeople != null)
            {
                People = loadedPeople.Clone();
                _originalPeopleBackup = loadedPeople.Clone();
                IsEditingMode = false;

                SelectedAddress = People.Addresses?.FirstOrDefault();
            }
            else
            {
                MsgBox.Show("Pessoa não encontrada.", "Erro de Carregamento", MessageBoxType.Error);
            }
        }

        // ============================
        // SALVAR DADOS DA PESSOA
        // ============================

        private async Task SavePeopleAsync()
        {
            if (People == null) return;

            var result = MsgBox.Show(
                    $"Deseja salvar as alterações da pessoa:\n\n{People.DisplayName} ({People.TaxId})?",
                    "Salvar Pessoa",
                    MessageBoxType.Warning,
                    MessageBoxButtons.YesNoCancel
                );

            if (result != MessageBoxResultEx.Yes) return;

            await _service.SavePeopleAsync(People);

            IsEditingMode = false;

            SelectedAddress = People.Addresses?.FirstOrDefault();
            PeopleSaved?.Invoke(People);
        }

        // ============================
        // IMPLEMENTAÇÃO DO MÉTODO LoadDetails (IDetailViewModel)
        // ============================

        public async void LoadDetails(object parameter)
        {
            int peopleId = 0;

            if (parameter is PeopleViewItem peopleViewItem)
            {
                peopleId = peopleViewItem.PeopleId;
            }
            else if (parameter is int id)
            {
                peopleId = id;
            }

            await LoadPeople(peopleId);
        }
    }
}