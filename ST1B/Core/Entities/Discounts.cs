using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ST1B.Core.Entities
{
    [Table("discounts")]
    public class Discounts
    {
        // ===================================
        // PROPRIEDADES DE MAPEAMENTO (BANCO DE DADOS)
        // ===================================

        [Key]
        [Column("discount_id")]
        public int discount_id { get; set; }

        [Column("product_id")]
        public int product_id { get; set; }

        [Column("people_type_id")]
        public int people_type_id { get; set; }

        [Column("discount_percentage")]
        public decimal discount_percentage { get; set; }

        // ===================================
        // PROPRIEDADES DE NAVEGAÇÃO (RELACIONAMENTOS)
        // ===================================

        /// <summary>
        /// Relacionamento 1:N com Product. Permite o acesso ao objeto Product pai.
        /// Essencial para o cálculo do valor do desconto (acessa o preço de venda via Product.detail).
        /// </summary>
        [ForeignKey("product_id")]
        public Product product { get; set; }

        /// <summary>
        /// Relacionamento N:1 com PeopleType. Permite o acesso ao nome do tipo de pessoa.
        /// Usado no binding XAML como: {Binding People_type.name}
        /// </summary>
        [ForeignKey("people_type_id")]
        public PeopleType people_type { get; set; }

        // ===================================
        // PROPRIEDADE CALCULADA (APENAS PARA A TELA - WPF BINDING)
        // ===================================

        /// <summary>
        /// Calcula o valor do desconto em moeda (R$), usando o preço de venda do ProductDetail.
        /// O atributo [NotMapped] garante que o Entity Framework Core não tente salvar esta coluna no banco.
        /// </summary>
        [NotMapped]
        public decimal CalculatedDiscountValue
        {
            get
            {
                // Verifica se a navegação inversa (product) e o detalhe (product.detail) foram carregados.
                if (product?.detail == null || product.detail.sale_price == 0)
                {
                    return 0;
                }

                // Cálculo: Preço de Venda * (Porcentagem / 100)
                // O sufixo 'M' garante que a divisão seja feita com precisão decimal.
                return product.detail.sale_price * (this.discount_percentage / 100M);
            }
        }
    }
}