using ST1B.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ST1B.Core.Entities
{
    public class ProductDetail
    {
        [Key]
        [Column("product_detail_id")]
        public int product_detail_id { get; set; }

        [ForeignKey("product_id")]
        public int product_id { get; set; }  // Relacionamento com Product

        [Column("cost_price")]
        public decimal cost_price { get; set; }

        [Column("sale_price")]
        public decimal sale_price { get; set; }

        [Column("packaging_id")] // <--- Certifique-se de que o nome da coluna no DB é este
        public int? packaging_id { get; set; }

        public bool status { get; set; }

        [Column("created_at")]
        public DateTime created_at { get; set; }

        [Column("updated_at")]
        public DateTime updated_at { get; set; }
        public ST1B.Core.Entities.Packaging packaging { get; set; }
    }
}