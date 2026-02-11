using MVCEmployeeCRUD.Models;

namespace MVCEmployeeCRUD.Services
{
    public class EmployeeService : IEmployee
    {
        private static List<Employee> _employees = new List<Employee>()
        {
            new Employee { Id = 1, Name="Jon", Age=24, Email="Jon@gmail.com", City="Pune" },
            new Employee { Id = 2, Name="Paul", Age=24, Email="Paul@gmail.com", City="Mumbai" },
            new Employee { Id = 3, Name="Steve", Age=24, Email="Steve@gmail.com", City="Pune" },
            new Employee { Id = 4, Name="Kelly", Age=25, Email="Kelly@gmail.com", City="Pune" }
        };
        public IEnumerable<Employee> GetEmployees()
        {
            return _employees;
        }

        public Employee GetEmployeeById(int id)
        {
            return _employees.FirstOrDefault(x => x.Id == id);
        }

        public void AddEmployee(Employee employee)
        {
            if (employee == null)
            {
                throw new ArgumentNullException("Not Found");
            }
            employee.Id = _employees.Max(x => x.Id)+1;
            _employees.Add(employee);
        }

        public void UpdateEmployee(Employee employee)
        {
            var oldemp = _employees.Find(x => x.Id == employee.Id);
            if (oldemp != null)
            {
                oldemp.Id = employee.Id;
                oldemp.Name = employee.Name;
                oldemp.Age = employee.Age;
                oldemp.Email = employee.Email;
                oldemp.City = employee.City;
            }
        }

        public void DeleteEmployee(int id)
        {
            var emp = _employees.FirstOrDefault(x => x.Id == id);
            if (emp != null)
            {
                _employees.Remove(emp); 
            }
        }
    }
}
