// Local sugerido: ST1B.Core.Data.Entities
using System;
using System.Collections.Generic; // Necessário para a propriedade de navegação

namespace ST1B.Core.Data.Entities
{
    public class People
    {
        // 🛑 Chave Primária (PK) e Auto Incremento (AI)
        public int PeopleId { get; set; }

        // Campos Principais
        public string? LegalName { get; set; } // OK: Aceita NULL do DB
        public string? TaxId { get; set; }
        public string? PeopleType { get; set; } // Tipo de Pessoa (Física/Jurídica)

        // Campos Secundários
        public string? TradeName { get; set; }
        public string? RecipientName { get; set; }
        public string? ForeignIdNumber { get; set; }
        public string? Contact { get; set; }

        // Controle de Registro
        public int Status { get; set; } // tinyint(1)
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; } // Pode ser nulo

        // 🛑 Propriedade de Navegação para Endereços
        // Relacionamento 1:N (Uma Pessoa tem N Endereços)
        public ICollection<People_Address> Addresses { get; set; }

        // O campo address_id (int) na sua tabela People sugere uma PK/FK para o endereço principal.
        // Se for o caso, mantenha: public int? AddressId { get; set; }
        // Mas para simplificar o relacionamento 1:N, o AddressId na People é opcional.
    }
}