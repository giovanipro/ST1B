using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ST1B.Core.Entities
{
    // Exemplo: Criar ou modificar um arquivo Batch.cs
    [Table("batch")]
    public class Batch
    {
        [Key]
        [Column("batch_id")]
        public int batch_id { get; set; }

        [Column("product_id")]
        public int product_id { get; set; }

        [Column("batch_code")]
        public string batch_code { get; set; }

        [Column("entry_date")]
        public DateTime entry_date { get; set; }

        [Column("expiration_date")]
        public DateTime expiration_date { get; set; }

        [Column("quantity")]
        public decimal quantity { get; set; }

        [Column("status")]
        public int status { get; set; }

        [Column("created_at")]
        public DateTime created_at { get; set; }

        [Column("updated_at")]
        public DateTime updated_at { get; set; }

        // Propriedade de navegação para o relacionamento (opcional, mas recomendado)
        [ForeignKey("product_id")]
        public Product product { get; set; }
    }
}
