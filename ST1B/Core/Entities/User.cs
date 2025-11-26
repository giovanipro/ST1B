using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ST1B.Core.Entities
{
    [Table("user")]
    public class User
    {
        [Key]
        public int user_id { get; set; }

        public string username { get; set; }
        public string password_hash { get; set; }
        public string access_level { get; set; }
        // public string Name { get; set; }
        // public string LastName { get; set; }
        // public string Email { get; set; }
    }
}
