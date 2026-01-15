using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EmployeeForm.Models
{
    public class SaveEmployeeRequest
    {
      public EmployeeDto Employee { get; set; }
      public List<OptionDto> Options { get; set; }
    }

    public class EmployeeDto
    {
       public string Name { get; set; }
       public string Position { get; set; }
       public string Salary { get; set; }
        public int? Min { get; set; }
        public int? Max { get; set; }
        public bool Required { get; set; }
        public bool FlatRate { get; set; }
        public bool Percentage { get; set; }
        public string Description { get; set; }
        public string ImagePath { get; set; }
    }

    public class OptionDto
    {
        public string Name { get; set; }
        public string Price { get; set; }
    }
}
