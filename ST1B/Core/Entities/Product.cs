using ST1B.Core.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ST1B.Core.Entities
{

    [Table("product")]
    public class Product
    {
        [Key]
        [Column("product_id")]
        public int product_id { get; set; }

        [Column("barcode")]
        public string barcode { get; set; }

        [Column("full_name")]
        public string full_name { get; set; }

        [Column("common_name")]
        public string common_name { get; set; }

        [Column("ncm_code")]
        public string ncm_code { get; set; }

        // Relacionamento 1:1 com ProductDetail
        [ForeignKey("product_id")]
        public ProductDetail detail { get; set; }

        // Relacionamento com Discounts
        public List<Discounts> discounts { get; set; }

        // 💡 NOVO: Relacionamento 1:N com Batches (Lotes)
        public ICollection<Batch> batches { get; set; }
    }
}