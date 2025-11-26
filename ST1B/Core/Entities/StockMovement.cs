using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;

namespace ST1B.Core.Entities
{
    [Table("stock_movement")]
    public class StockMovement
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("movement_id")]
        public int MovementId { get; set; } // int AI PK

        [Column("movement_type")]
        [MaxLength(20)]
        public string MovementType { get; set; } // varchar(20)

        [Column("movement_date", TypeName = "date")]
        public DateTime MovementDate { get; set; } // date

        [Column("movement_time", TypeName = "time")]
        public TimeSpan MovementTime { get; set; } // time

        [Column("discount_amount", TypeName = "decimal(15,2)")]
        public decimal DiscountAmount { get; set; } // decimal(15,2)

        [Column("total_amount", TypeName = "decimal(15,2)")]
        public decimal TotalAmount { get; set; } // decimal(15,2)

        [Column("subtotal_amount", TypeName = "decimal(15,2)")]
        public decimal SubtotalAmount { get; set; } // decimal(15,2)

        // Propriedade de Navegação para os Itens (Para relacionamento 1:N)
        public ICollection<StockMovementItem> Items { get; set; }
    }
}