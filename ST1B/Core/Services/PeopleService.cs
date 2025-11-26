using ST1B.Core.Data.Entities;
using ST1B.Core.Interfaces.Data;
using ST1B.Core.Interfaces.Services;
using ST1B.UI.Modules.People.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.ObjectModel; // Adicionado

namespace ST1B.Core.Services
{
    public class PeopleService : IPeopleService
    {
        private readonly IPeopleRepository _repository;

        public PeopleService(IPeopleRepository repository)
        {
            _repository = repository;
        }

        // === MÉTODOS DE SERVIÇO ===

        public async Task<IEnumerable<PeopleViewItem>> GetAllPeopleAsync()
        {
            var peopleEntities = await _repository.GetAllAsync();
            return peopleEntities.Select(MapToViewItem);
        }

        public async Task<PeopleViewItem> GetPeopleViewByIdAsync(int peopleId)
        {
            var peopleEntity = await _repository.GetByIdAsync(peopleId);
            if (peopleEntity == null) return null;
            return MapToViewItem(peopleEntity);
        }

        public async Task<PeopleViewItem> SavePeopleAsync(PeopleViewItem peopleView)
        {
            var peopleEntity = MapToEntity(peopleView);

            People resultEntity;
            if (peopleEntity.PeopleId == 0)
            {
                resultEntity = await _repository.AddAsync(peopleEntity);
            }
            else
            {
                resultEntity = await _repository.UpdateAsync(peopleEntity);
            }

            return MapToViewItem(resultEntity);
        }

        public async Task DeletePeopleAsync(int peopleId)
        {
            await _repository.DeleteAsync(peopleId);
        }

        // === MÉTODOS DE MAPEAMENTO ===

        private PeopleViewItem MapToViewItem(People entity)
        {
            return new PeopleViewItem
            {
                PeopleId = entity.PeopleId,
                LegalName = entity.LegalName,
                TaxId = entity.TaxId,
                PeopleType = entity.PeopleType,
                TradeName = entity.TradeName,
                RecipientName = entity.RecipientName,
                ForeignIdNumber = entity.ForeignIdNumber,
                Contact = entity.Contact,
                Status = entity.Status,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt,
                DisplayName = string.IsNullOrWhiteSpace(entity.TradeName) ? entity.LegalName : entity.TradeName,
                StatusText = entity.Status == 1 ? "Ativo" : "Inativo",

                Addresses = entity.Addresses == null
                    ? new ObservableCollection<PeopleAddressItem>()
                    : new ObservableCollection<PeopleAddressItem>(
                        entity.Addresses.Select(MapAddressToViewItem))
            };
        }

        private People MapToEntity(PeopleViewItem viewItem)
        {
            return new People
            {
                PeopleId = viewItem.PeopleId,
                LegalName = viewItem.LegalName,
                TaxId = viewItem.TaxId,
                PeopleType = viewItem.PeopleType,
                TradeName = viewItem.TradeName,
                RecipientName = viewItem.RecipientName,
                ForeignIdNumber = viewItem.ForeignIdNumber,
                Contact = viewItem.Contact,
                Status = viewItem.Status,
                CreatedAt = viewItem.CreatedAt,
                UpdatedAt = viewItem.UpdatedAt,

                Addresses = viewItem.Addresses == null
                    ? new List<People_Address>()
                    : viewItem.Addresses.Select(MapAddressToEntity).ToList()
            };
        }

        // Mapeamento de Endereços: Entity -> ViewItem (PascalCase People_Address -> snake_case PeopleAddressItem)
        private PeopleAddressItem MapAddressToViewItem(People_Address entity) => new PeopleAddressItem
        {
            // Propriedades do ViewItem (Corrigiremos a classe PeopleAddressItem no passo 3)
            Id = entity.Id, // Assumindo PascalCase na Entidade e no ViewItem
            PeopleId = entity.PeopleId, // Assumindo PascalCase na Entidade e no ViewItem
            PostalCode = entity.PostalCode,
            StreetName = entity.StreetName,
            Number = entity.Number,
            Complement = entity.Complement,
            Neighborhood = entity.Neighborhood,
            CityName = entity.CityName,
            StateAbbr = entity.StateAbbr,
            Country = entity.Country,
            CityCode = entity.CityCode,
            AreaCode = entity.AreaCode
        };

        // Mapeamento de Endereços: ViewItem -> Entity (snake_case PeopleAddressItem -> PascalCase People_Address)
        private People_Address MapAddressToEntity(PeopleAddressItem viewItem) => new People_Address
        {
            // Propriedades da Entidade (Corrigiremos a classe People_Address no passo 2)
            Id = viewItem.Id,
            PeopleId = viewItem.PeopleId,
            PostalCode = viewItem.PostalCode,
            StreetName = viewItem.StreetName,
            Number = viewItem.Number,
            Complement = viewItem.Complement,
            Neighborhood = viewItem.Neighborhood,
            CityName = viewItem.CityName,
            StateAbbr = viewItem.StateAbbr,
            Country = viewItem.Country,
            CityCode = viewItem.CityCode,
            AreaCode = viewItem.AreaCode
        };
    }
}