using MVCEmployeeCRUD.Models;

namespace MVCEmployeeCRUD.Services
{
    public interface IEmployee
    {
        //1.Get Employee all
        IEnumerable<Employee> GetEmployees();
        //2.Get by ID
        Employee GetEmployeeById(int id);
        //3.Add Employee
        void AddEmployee(Employee employee);
        //4.Delete Employee
        void DeleteEmployee(int id);
        //5.Update Employee
        void UpdateEmployee(Employee employee);
    }
}
