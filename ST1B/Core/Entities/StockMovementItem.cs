using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ST1B.Core.Entities
{
    [Table("stock_movement_item")]
    public class StockMovementItem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("movement_item_id")]
        public int MovementItemId { get; set; } // int AI PK

        // Chaves Estrangeiras (Foreign Keys - FKs)

        [Column("stock_movement_id")]
        public int StockMovementId { get; set; } // int

        [Column("product_id")]
        public int ProductId { get; set; } // int

        [Column("user_id")]
        public int UserId { get; set; } // int

        [Column("people_id")]
        public int PeopleId { get; set; } // int

        // Campos de Detalhe

        [Column("quantity")]
        public decimal Quantity { get; set; } // int

        [Column("unit_price", TypeName = "decimal(15,2)")]
        public decimal UnitPrice { get; set; } // decimal(15,2)

        [Column("total_price", TypeName = "decimal(15,2)")]
        public decimal TotalPrice { get; set; } // decimal(15,2)

        [Column("discount_amount", TypeName = "decimal(15,2)")]
        public decimal DiscountAmount { get; set; } // decimal(15,2)

        // Propriedades de Navegação (Relacionamentos)

        [ForeignKey("StockMovementId")]
        public StockMovement StockMovement { get; set; }
    }
}