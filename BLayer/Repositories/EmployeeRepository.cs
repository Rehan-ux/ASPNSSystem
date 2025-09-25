using BLayer.Infrastructure;
using DLayer.DBContext;

using DLayer.DTOs.EmployeeDTO;
using DLayer.DTOs.GenderDTO;
using DLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLayer.Repositories
{
    public interface IEmployeeRepository
    {
        IQueryable<Employee> GetAllEmployee(EmployeeQueryPramter EmployeeParameters);
    }
    public class EmployeeRepository : Repository<Employee> , IEmployeeRepository
    {
        public EmployeeRepository(AppDBContext ctx) : base(ctx)
        {
        }

        public IQueryable<Employee> GetAllEmployee(EmployeeQueryPramter EmployeeParameters)
        {
            IQueryable<Employee> Employee = GetAll().Where(i => i.IsDeleted == false && i.IsActive == true);

             
            PublicSearchParametres(ref Employee, EmployeeParameters);
            return Employee;
        }

      
      
      
        private void PublicSearchParametres(ref IQueryable<Employee> Employee, EmployeeQueryPramter EmployeeParameters)
        {
            if (Employee.Any())
            {


                if (!string.IsNullOrWhiteSpace(EmployeeParameters.SearchText))
                {
                    Employee = Employee.Where(o => o.NameAr.Contains(EmployeeParameters.SearchText.Trim())
                    || o.NameAr.Contains(EmployeeParameters.SearchText.Trim())


                    );



                }
            }
        }

       

     
    }
}
