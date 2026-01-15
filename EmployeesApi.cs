using System;
using System.Linq;
using System.Web.Http;
using System.Data.Entity;
using EmployeeForm.Models;

namespace EmployeeForm.Controllers
{
    [RoutePrefix("api/employeesapi")]
    public class EmployeesApiController : ApiController
    {
        private readonly AppDbContext db = new AppDbContext();

        // GET: api/employeesapi
        [HttpGet, Route("")]
        public IHttpActionResult GetAll()
        {
            var employees = db.Employees
                .Include(e => e.Options)
                .Select(e => new
                {
                    e.Id,
                    e.Name,
                    e.Position,
                    e.Salary,
                    e.MinNumber,
                    e.MaxNumber,
                    e.RequiredField,
                    e.FlatRate,
                    e.Percentage,
                    e.Description,
                    e.ImagePath,
                    Options = e.Options.Select(o => new
                    {
                        o.Id,
                        o.OptionLabel,
                        o.Price
                    })
                })
                .ToList();

            return Ok(employees);
        }

        // POST: api/employeesapi
        [HttpPost, Route("")]
        public IHttpActionResult Save([FromBody] SaveEmployeeRequest request)
        {
            if (request == null || request.Employee == null)
                return BadRequest("Invalid data");

            var dto = request.Employee;

            // Convert salary (string → decimal)
            decimal salaryValue = 0;
            if (!string.IsNullOrWhiteSpace(dto.Salary))
            {
                decimal.TryParse(dto.Salary, out salaryValue);
            }

            // create employee object
            var employee = new Employee
            {
                Name = dto.Name,
                Position = dto.Position,
                Salary = salaryValue,         // decimal now correct
                MinNumber = dto.Min ?? 0,
                MaxNumber = dto.Max ?? 0,
                RequiredField = dto.Required,
                FlatRate = dto.FlatRate,
                Percentage = dto.Percentage,
                Description = dto.Description,
                ImagePath = dto.ImagePath
            };

            // add options with price conversion
            if (request.Options != null)
            {
                foreach (var opt in request.Options)
                {
                    decimal? validPrice = null;

                    if (!string.IsNullOrWhiteSpace(opt.Price) &&
                        decimal.TryParse(opt.Price, out decimal priceNum))
                    {
                        validPrice = priceNum;    // converted value
                    }

                    employee.Options.Add(new EmployeeOption
                    {
                        OptionLabel = opt.Name,
                        Price = validPrice  // nullable decimal
                    });
                }
            }

            db.Employees.Add(employee);
            db.SaveChanges();

            return Ok(new { message = "Saved", id = employee.Id });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
