using System.ComponentModel.DataAnnotations;

namespace EmployeeForm.Models
{
    public class EmployeeOption
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(200)]
        public string OptionLabel { get; set; }

        // nullable decimal
        public decimal? Price { get; set; }

        // foreign key
        public int EmployeeId { get; set; }
        public virtual Employee Employee { get; set; }
    }
}
