using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ST1B.Core.Entities
{
    // Mapeia para a tabela 'packaging' no banco de dados
    [Table("packaging_table")]
    public class Packaging
    {
        // Coluna: packaging_id (int AI PK)
        [Key] // Define como Chave Primária
        [Column("packaging_id")]
        public int packaging_id { get; set; }

        // Coluna: description (varchar(50))
        [Column("description")]
        [MaxLength(50)] // Limite de 50 caracteres (opcional, mas recomendado)
        public string description { get; set; } = string.Empty;

        // Propriedades de Navegação (Opcional, mas útil se ProductDetail referenciar Packaging)
        // public ICollection<ProductDetail> ProductDetails { get; set; }
    }
}