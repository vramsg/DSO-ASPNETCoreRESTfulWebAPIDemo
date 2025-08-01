using ASPNCoreWebAPIDemo.Models;
using ASPNCoreWebAPIDemo.ViewModels;
using ASPNCoreWebAPIDemo.DBContext;

namespace ASPNCoreWebAPIDemo.Services
{
    public class EmployeeService : IEmployeeService
    {
        private EmpDBContext _dbContext;
        public EmployeeService(EmpDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// get list of all employees
        /// </summary>
        /// <returns></returns>
        public List<Employee> GetEmployeesList()
        {
            List<Employee> _employeeFromDBList;
            try
            {
                _employeeFromDBList = _dbContext.Set<Employee>().ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return _employeeFromDBList;
        }


        /// <summary>
        /// get employee details by employee id
        /// </summary>
        /// <param name="employeeId"></param>
        /// <returns></returns>
        public Employee GetEmployeeDetailsById(int employeeId)
        {
            Employee _employeeFromDB;
            try
            {
                _employeeFromDB = _dbContext.Find<Employee>(employeeId);
            }
            catch (Exception)
            {
                throw;
            }
            return _employeeFromDB;
        }


        /// <summary>
        ///  add / edit employee
        /// </summary>
        /// <param name="employeeModel"></param>
        /// <returns></returns>
        public ResponseModel SaveEmployee(Employee employeeModel)
        {
            ResponseModel model = new ResponseModel();
            try
            {
                Employee _employeeFromDB = GetEmployeeDetailsById(employeeModel.EmployeeId);
                if (_employeeFromDB != null)
                {
                    _employeeFromDB.Designation = employeeModel.Designation;
                    _employeeFromDB.EmployeeFirstName = employeeModel.EmployeeFirstName;
                    _employeeFromDB.EmployeeLastName = employeeModel.EmployeeLastName;
                    _employeeFromDB.Salary = employeeModel.Salary;

                    _dbContext.Update<Employee>(_employeeFromDB);

                    model.Messsage = "Employee Updated Successfully";
                }
                else
                {

                    _dbContext.Add<Employee>(employeeModel);

                    model.Messsage = "Employee Inserted Successfully";
                }

                _dbContext.SaveChanges();

                model.IsSuccess = true;
            }
            catch (Exception ex)
            {
                model.IsSuccess = false;
                model.Messsage = "Error : " + ex.Message;
            }
            return model;
        }


        /// <summary>
        ///  edit employee
        /// </summary>
        /// <param name="employeeModel"></param>
        /// <returns></returns>
        public ResponseModel UpdateEmployee(Employee employeeModel)
        {
            ResponseModel model = new ResponseModel();
            try
            {
                Employee _employeeFromDB = GetEmployeeDetailsById(employeeModel.EmployeeId);
                if (_employeeFromDB != null)
                {
                    _employeeFromDB.Designation = employeeModel.Designation;
                    _employeeFromDB.EmployeeFirstName = employeeModel.EmployeeFirstName;
                    _employeeFromDB.EmployeeLastName = employeeModel.EmployeeLastName;
                    _employeeFromDB.Salary = employeeModel.Salary;

                    _dbContext.Update<Employee>(_employeeFromDB);

                    model.Messsage = "Employee Updated Successfully";
                }
                else
                {
                    model.IsSuccess = false;
                    model.Messsage = "Employee Not Found";
                }

                _dbContext.SaveChanges();

                model.IsSuccess = true;
            }
            catch (Exception ex)
            {
                model.IsSuccess = false;
                model.Messsage = "Error : " + ex.Message;
            }
            return model;
        }

        /// <summary>
        /// delete employee by employee id
        /// </summary>
        /// <param name="employeeId"></param>
        /// <returns></returns>
        public ResponseModel DeleteEmployee(int employeeId)
        {
            ResponseModel model = new ResponseModel();
            try
            {
                Employee _employeeFromDB = GetEmployeeDetailsById(employeeId);
                if (_employeeFromDB != null)
                {
                    _dbContext.Remove<Employee>(_employeeFromDB);
                    _dbContext.SaveChanges();

                    model.IsSuccess = true;
                    model.Messsage = "Employee Deleted Successfully";
                }
                else
                {
                    model.IsSuccess = false;
                    model.Messsage = "Employee Not Found";
                }

            }
            catch (Exception ex)
            {
                model.IsSuccess = false;
                model.Messsage = "Error : " + ex.Message;
            }
            return model;
        }

    }
}

