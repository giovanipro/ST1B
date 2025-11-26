using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ST1B.Core.Entities
{
    public class DiscountInfo
    {
        public string people_type_name { get; set; }
        public decimal discount_percentage { get; set; }

        // Armazenar o SalePrice é necessário para o cálculo
        public decimal sale_price_base { get; set; }

        // Propriedade CALCULADA para o XAML (Resolve o binding)
        public decimal CalculatedDiscountValue => sale_price_base * (discount_percentage / 100M);
    }
}
