using ST1B.UI.Core.ViewModels;
using System;
using System.Collections.ObjectModel;
using System.Reflection; // Necessário para a cópia
using System.Linq;

namespace ST1B.UI.Modules.People.Items
{
    /// <summary>
    /// Item de visualização para a lista de Pessoas (DataGrid).
    /// Contém campos de People e campos agregados de PeopleAddress.
    /// </summary>
    public class PeopleViewItem : ViewModelBase
    {
        // ============================
        // CAMPOS DA TABELA PEOPLE
        // ============================
        public int PeopleId { get; set; }
        public string DisplayName { get; set; }
        public string TradeName { get; set; }
        public string RecipientName { get; set; }
        public string TaxId { get; set; } // CPF/CNPJ
        public string LegalName { get; set; }
        public string Contact { get; set; }

        private string _PeopleType;
        public string PeopleType
        {
            get => _PeopleType;
            set
            {
                if (_PeopleType == value) return;
                _PeopleType = value;
                OnPropertyChanged();
            }
        }

        // Status (0=Inativo, 1=Ativo)
        private int _status;
        public int Status
        {
            get => _status;
            set
            {
                if (_status == value) return;
                _status = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(StatusDisplay));
            }
        }

        public string StatusDisplay => Status == 1 ? "Ativo" : "Inativo";

        // Outros campos de metadados
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // ============================
        // 🛑 CAMPOS DETALHADOS DO ENDEREÇO (NECESSÁRIOS PARA A DETAILS VIEW)
        // ============================
        // Estes campos são necessários para o mapeamento bi-direcional na PeopleDetailsViewModel
        public string StreetName { get; set; }
        public string Number { get; set; }
        public string Complement { get; set; }
        public string Neighborhood { get; set; }
        public string CityName { get; set; }
        public string StateAbbr { get; set; }
        public string PostalCode { get; set; }
        public string Country { get; set; }

        public string ForeignIdNumber { get; set; }
        // Campo Agregado (Apenas para a DataGrid)
        public string FullAddress { get; set; } // Ex: Rua A, 123 - Bairro B

        public ObservableCollection<PeopleAddressItem> Addresses { get; set; } = new ObservableCollection<PeopleAddressItem>();

        public string StatusText
        {
            get => Status == 1 ? "Ativo" : "Inativo";
            set
            {
                if (value == "Ativo")
                    Status = 1;
                else if (value == "Inativo")
                    Status = 0;
                // OnPropertyChanged para Status já dispara o OnPropertyChanged para StatusDisplay
            }
        }

        // ============================
        // 🛑 MÉTODO CLONE (NECESSÁRIO PARA O BACKUP DA EDIÇÃO)
        // ============================
        /// <summary>
        /// Cria uma cópia profunda (Deep Copy) do objeto para a edição e backup.
        /// </summary>
        public PeopleViewItem Clone()
        {
            var clone = (PeopleViewItem)MemberwiseClone(); // Cópia superficial inicial

            // 🛑 1. Trata a lista de Endereços (Deep Copy da coleção e seus itens)
            // Se a coleção original não for nula, crie uma nova coleção
            if (Addresses != null)
            {
                clone.Addresses = new ObservableCollection<PeopleAddressItem>(
                    Addresses.Select(a => a.Clone()) // 🚨 Requer que PeopleAddressItem tenha um método Clone()
                );
            }
            // Se o Addresses for nulo, a linha acima garante que o clone.Addresses será null, 
            // ou use 'new ObservableCollection<PeopleAddressItem>()' para garantir que nunca seja nulo.

            return clone;
        }

        /// <summary>
        /// Atualiza as propriedades deste objeto a partir de outro (útil após operações de salvar/atualizar).
        /// </summary>
        public void UpdateFrom(PeopleViewItem updatedItem)
        {
            if (updatedItem == null) return;

            // ... (A lógica original de UpdateFrom está correta)

            // Atualiza propriedades (auto-implementadas ou com lógica de setter)
            DisplayName = updatedItem.DisplayName;
            TradeName = updatedItem.TradeName;
            RecipientName = updatedItem.RecipientName;
            TaxId = updatedItem.TaxId;
            LegalName = updatedItem.LegalName;

            // PeopleType e Status usam o setter com OnPropertyChanged()
            PeopleType = updatedItem.PeopleType;
            Status = updatedItem.Status;

            Contact = updatedItem.Contact;
            FullAddress = updatedItem.FullAddress;
            UpdatedAt = updatedItem.UpdatedAt;

            // 🛑 ADICIONE O ENDEREÇO DETALHADO AQUI
            StreetName = updatedItem.StreetName;
            Number = updatedItem.Number;
            Complement = updatedItem.Complement;
            Neighborhood = updatedItem.Neighborhood;
            CityName = updatedItem.CityName;
            StateAbbr = updatedItem.StateAbbr;
            PostalCode = updatedItem.PostalCode;
            Country = updatedItem.Country;

            // Força a notificação das propriedades auto-implementadas
            OnPropertyChanged(nameof(DisplayName));
            OnPropertyChanged(nameof(TradeName));
            OnPropertyChanged(nameof(RecipientName));
            OnPropertyChanged(nameof(TaxId));
            OnPropertyChanged(nameof(LegalName));
            OnPropertyChanged(nameof(Contact));
            OnPropertyChanged(nameof(FullAddress));
            OnPropertyChanged(nameof(UpdatedAt));
            // Notificações para os novos campos
            OnPropertyChanged(nameof(StreetName));
            OnPropertyChanged(nameof(Number));
            OnPropertyChanged(nameof(Complement));
            OnPropertyChanged(nameof(Neighborhood));
            OnPropertyChanged(nameof(CityName));
            OnPropertyChanged(nameof(StateAbbr));
            OnPropertyChanged(nameof(PostalCode));
            OnPropertyChanged(nameof(Country));
        }
    }
}