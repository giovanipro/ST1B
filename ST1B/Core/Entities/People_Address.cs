// Local sugerido: ST1B.Core.Data.Entities
using System;

namespace ST1B.Core.Data.Entities
{
    public class People_Address
    {
        // Chaves (PascalCase)
        public int Id { get; set; }
        public int PeopleId { get; set; } // FK

        // Detalhes do Endereço (PascalCase para Entidade EF Core)
        public string? PostalCode { get; set; } // Pode ser nulo?
        public string StreetName { get; set; }
        public string? Number { get; set; } // O número é sempre obrigatório? Se não, 'string?'
        public string? Complement { get; set; } // Geralmente nulo
        public string Neighborhood { get; set; }
        public string CityName { get; set; }
        public string StateAbbr { get; set; }
        public string Country { get; set; }

        // Campos Opcionais/Extras
        public string? CityCode { get; set; }
        public string? AreaCode { get; set; }

        public People People { get; set; }
    }
}