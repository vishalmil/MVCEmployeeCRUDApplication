using MVCEmployeeCRUD.Models;
using MVCEmployeeCRUD.Services;
using Microsoft.AspNetCore.Mvc;

namespace MVCEmployeeCRUD.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployee _Iemployee;
        public EmployeeController(IEmployee employee)
        {
            _Iemployee = employee;
        }
        public IActionResult Index()
        {
            var emp = _Iemployee.GetEmployees();
            return View(emp);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var emp = _Iemployee.GetEmployeeById(id);
            return View(emp);
        }

        [HttpGet]
        public IActionResult Create(int id)
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _Iemployee.AddEmployee(employee);
                return RedirectToAction("Index");
            }

            return View(employee);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var emp = _Iemployee.GetEmployeeById(id);
            if (emp == null)
            {
                return View("Error");
            }
            return View(emp);
        }

        [HttpPost]
        public IActionResult Edit(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _Iemployee.UpdateEmployee(employee);
                return RedirectToAction("Index");
            }
            return View(employee);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var emp = _Iemployee.GetEmployeeById(id);
            if (emp == null)
            {
                return View("Error");
            }

            return View(emp);
        }

        [HttpPost]
        public IActionResult Delete(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _Iemployee.DeleteEmployee(employee.Id);
                return RedirectToAction("Index");
            }
            return View(employee);
        }

        [HttpGet]
        public IActionResult Search(string searchString)
        {
            var employee = _Iemployee.GetEmployees();
            var emp = employee;
            int num;

            //Filter search
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                string term = searchString.Trim().ToLower();
                emp = employee.Where(p => p.Name.ToLower().Contains(term) || p.Email.ToLower().Contains(term) || p.City.ToLower().Contains(term));
                if (!emp.Any() && int.TryParse(term, out num))
                {
                    emp = employee.Where(p => p.Age == int.Parse(term));
                }
                
            }

            return View(emp.ToList());
        }

    }
}
