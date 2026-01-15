

using System;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using EmployeeForm.Models;


namespace EmployeeForm.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly AppDbContext db = new AppDbContext();

        // GET: Employees
        public ActionResult Index()
        {
            var employees = db.Employees.Include(e => e.Options).ToList();
            return View(employees);
        }

        // GET: Employees/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var employee = db.Employees.Include(e => e.Options)
                                       .FirstOrDefault(e => e.Id == id);
            if (employee == null) return HttpNotFound();

            return View(employee);
        }

        // GET: Employees/Create
        public ActionResult Create()
        {
            var model = new Employee();
            // two empty options shown initially by the view if none exist
            return View(model);
        }

        // POST: Employees/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Employee employee, string[] OptionLabel, decimal?[] OptionPrice, HttpPostedFileBase ImageFile)
        {
            RebuildOptions(employee, OptionLabel, OptionPrice);

            if (ImageFile != null && ImageFile.ContentLength > 0)
                employee.ImagePath = SaveUpload(ImageFile);

            if (ModelState.IsValid)
            {
                db.Employees.Add(employee);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(employee);
        }

        // GET: Employees/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var employee = db.Employees.Include(e => e.Options)
                                       .FirstOrDefault(e => e.Id == id);
            if (employee == null) return HttpNotFound();

            return View(employee);
        }

        // POST: Employees/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Employee formModel, string[] OptionLabel, decimal?[] OptionPrice, HttpPostedFileBase ImageFile)
        {
            var employee = db.Employees.Include(e => e.Options).FirstOrDefault(e => e.Id == id);
            if (employee == null) return HttpNotFound();

            // Update scalar fields
            if (TryUpdateModel(employee, new[] {
                "Name","Position","Salary","MinNumber","MaxNumber",
                "RequiredField","FlatRate","Percentage","Description"
            }))
            {
                if (ImageFile != null && ImageFile.ContentLength > 0)
                    employee.ImagePath = SaveUpload(ImageFile);

                // Replace options
                employee.Options.Clear();
                RebuildOptions(employee, OptionLabel, OptionPrice);

                db.Entry(employee).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(employee);
        }

        // GET: Employees/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var employee = db.Employees.Include(e => e.Options)
                                       .FirstOrDefault(e => e.Id == id);
            if (employee == null) return HttpNotFound();

            return View(employee);
        }

        // POST: Employees/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var employee = db.Employees.Include(e => e.Options).FirstOrDefault(e => e.Id == id);
            if (employee != null)
            {
                // remove children first
                db.EmployeeOptions.RemoveRange(employee.Options.ToList());
                db.Employees.Remove(employee);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }

     
        private void RebuildOptions(Employee employee, string[] labels, decimal?[] prices)
        {
            if (labels == null || prices == null) return;

            for (int i = 0; i < labels.Length; i++)
            {
                var lbl = (labels[i] ?? "").Trim();
                var price = (i < prices.Length) ? prices[i] : null;

                // ignore fully empty rows
                if (string.IsNullOrWhiteSpace(lbl) && price == null) continue;

                employee.Options.Add(new EmployeeOption
                {
                    OptionLabel = lbl,
                    Price = price
                });
            }
        }

        private string SaveUpload(HttpPostedFileBase file)
        {
            var uploads = Server.MapPath("~/Uploads");
            if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

            var ext = Path.GetExtension(file.FileName);
            var name = Guid.NewGuid().ToString("N") + ext;
            var path = Path.Combine(uploads, name);
            file.SaveAs(path);
            return "/Uploads/" + name;
        }
    }
}
