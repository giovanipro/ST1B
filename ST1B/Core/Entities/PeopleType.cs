using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ST1B.Core.Entities
{
    [Table("people_type")]
    public class PeopleType
    {
        [Key]
        [Column("people_type_id")]
        public int people_type_id { get; set; }
        [Column("people_type_name")]
        public string people_type_name { get; set; }

        public List<Discounts> discounts { get; set; }  // Lista de descontos para este tipo de pessoa
    }
}