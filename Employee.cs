using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EmployeeForm.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Name { get; set; }

        [StringLength(200)]
        public string Position { get; set; }    // textbox that visually sits where the dropdown is

        [DataType(DataType.Currency)]
        public decimal Salary { get; set; }

        public virtual ICollection<EmployeeOption> Options { get; set; } = new List<EmployeeOption>();

        public int? MinNumber { get; set; }
        public int? MaxNumber { get; set; }

        public bool RequiredField { get; set; }
        public bool FlatRate { get; set; }
        public bool Percentage { get; set; }

        [StringLength(400)]
        public string ImagePath { get; set; }

        public string Description { get; set; }
    }
}
