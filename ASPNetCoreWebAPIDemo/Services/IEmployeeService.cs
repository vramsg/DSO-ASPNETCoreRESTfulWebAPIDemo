using ASPNCoreWebAPIDemo.Models;
using ASPNCoreWebAPIDemo.ViewModels;

namespace ASPNCoreWebAPIDemo.Services
{
    public interface IEmployeeService
    {
        /// <summary>
        /// get list of all employees
        /// </summary>
        /// <returns></returns>
        List<Employee> GetEmployeesList();

        /// <summary>
        /// get employee details by employee id
        /// </summary>
        /// <param name="employeeId"></param>
        /// <returns></returns>
        Employee GetEmployeeDetailsById(int employeeId);

        /// <summary>
        ///  add / edit employee
        /// </summary>
        /// <param name="employeeModel"></param>
        /// <returns></returns>
        ResponseModel SaveEmployee(Employee employeeModel);

        /// <summary>
        ///  edit employee
        /// </summary>
        /// <param name="employeeModel"></param>
        /// <returns></returns>
        ResponseModel UpdateEmployee(Employee employeeModel);

        /// <summary>
        /// delete employee by employee id
        /// </summary>
        /// <param name="employeeId"></param>
        /// <returns></returns>
        ResponseModel DeleteEmployee(int employeeId);
    }
}
