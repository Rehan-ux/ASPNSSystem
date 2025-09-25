using BLayer.Infrastructure;
using DLayer.DBContext;
using DLayer.DTOs.CustomerDto;
using DLayer.DTOs.GenderDTO;
using DLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLayer.Repositories
{
    public interface ICustomerRepository
    {
        IQueryable<Customer> GetAllCustomer(CustomerQueryPramter CustomerParameters);
    }
    public class CustomerRepository : Repository<Customer> , ICustomerRepository
    {
        public CustomerRepository(AppDBContext ctx) : base(ctx)
        {
        }

        public IQueryable<Customer> GetAllCustomer(CustomerQueryPramter CustomerParameters)
        {
            IQueryable<Customer> Customer = GetAll().Where(i => i.IsDeleted == false && i.IsActive == true);

             
            PublicSearchParametres(ref Customer, CustomerParameters);
            return Customer;
        }

      
      
      
        private void PublicSearchParametres(ref IQueryable<Customer> Customer, CustomerQueryPramter CustomerParameters)
        {
            if (Customer.Any())
            {


                if (!string.IsNullOrWhiteSpace(CustomerParameters.SearchText))
                {
                    Customer = Customer.Where(o => o.FName.Contains(CustomerParameters.SearchText.Trim())
                    || o.LName.Contains(CustomerParameters.SearchText.Trim())


                    );



                }
            }
        }

       

     
    }
}
