using ASPNCoreWebAPIDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace ASPNCoreWebAPIDemo.DBContext
{
    public class EmpDBContext : DbContext
    {
        public EmpDBContext(DbContextOptions options) : base(options) { }

        DbSet<Employee> Employees
        {
            get;
            set;
        }
    }
}
