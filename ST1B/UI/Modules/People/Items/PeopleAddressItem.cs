// ST1B.UI.Modules.People.Items/PeopleAddressItem.cs

using ST1B.UI.Core.ViewModels;
using System.Collections.ObjectModel;

namespace ST1B.UI.Modules.People.Items
{
    // Herda de ViewModelBase para notificação de mudanças
    public class PeopleAddressItem : ViewModelBase
    {
        // 🚨 Note que os nomes das propriedades devem corresponder aos bindings do XAML (ex: postal_code, street_name)

        public int Id { get; set; }        // PK (Chave primária do Endereço)
        public int PeopleId { get; set; }  // FK (Chave estrangeira para Pessoa)

        private string _postalCode;
        public string PostalCode // 💡 Renomeado para PascalCase
        {
            get => _postalCode;
            set { _postalCode = value; OnPropertyChanged(); }
        }

        private string _streetName;
        public string StreetName // 💡 Renomeado para PascalCase
        {
            get => _streetName;
            set { _streetName = value; OnPropertyChanged(); }
        }

        private string _number;
        public string Number
        {
            get => _number;
            set { _number = value; OnPropertyChanged(); }
        }

        private string _complement;
        public string Complement
        {
            get => _complement;
            set { _complement = value; OnPropertyChanged(); }
        }

        private string _neighborhood;
        public string Neighborhood
        {
            get => _neighborhood;
            set { _neighborhood = value; OnPropertyChanged(); }
        }

        private string _cityName;
        public string CityName
        {
            get => _cityName;
            set { _cityName = value; OnPropertyChanged(); }
        }

        private string _stateAbbr;
        public string StateAbbr
        {
            get => _stateAbbr;
            set { _stateAbbr = value; OnPropertyChanged(); }
        }

        private string _country;
        public string Country
        {
            get => _country;
            set { _country = value; OnPropertyChanged(); }
        }

        private string _cityCode;
        public string CityCode
        {
            get => _cityCode;
            set { _cityCode = value; OnPropertyChanged(); }
        }

        private string _areaCode;
        public string AreaCode // 💡 Renomeado para PascalCase
        {
            get => _areaCode;
            set { _areaCode = value; OnPropertyChanged(); }
        }

        public PeopleAddressItem Clone()
        {
            // MemberwiseClone é seguro aqui, pois PeopleAddressItem não tem outras referências complexas.
            return (PeopleAddressItem)this.MemberwiseClone();
        }
    }
}