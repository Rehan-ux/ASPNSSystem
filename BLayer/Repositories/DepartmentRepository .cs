using BLayer.Infrastructure;
using DLayer.DBContext;
using DLayer.DTOs.DepartmentDTo;
using DLayer.DTOs.GenderDTO;
using DLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLayer.Repositories
{
    public interface IDepartmentRepository
    {
        IQueryable<Department> GetAllDepartment(DepartmentQueryPramter DepartmentParameters);
    }
    public class DepartmentRepository : Repository<Department> , IDepartmentRepository
    {
        public DepartmentRepository(AppDBContext ctx) : base(ctx)
        {
        }

        public IQueryable<Department> GetAllDepartment(DepartmentQueryPramter DepartmentParameters)
        {
            IQueryable<Department> Department = GetAll().Where(i => i.IsDeleted == false && i.IsActive == true);

             
            PublicSearchParametres(ref Department, DepartmentParameters);
            return Department;
        }

      
      
      
        private void PublicSearchParametres(ref IQueryable<Department> Department, DepartmentQueryPramter DepartmentParameters)
        {
            if (Department.Any())
            {


                if (!string.IsNullOrWhiteSpace(DepartmentParameters.SearchText))
                {
                    Department = Department.Where(o => o.NameAr.Contains(DepartmentParameters.SearchText.Trim())
                    || o.NameAr.Contains(DepartmentParameters.SearchText.Trim())


                    );



                }
            }
        }

       

     
    }
}
