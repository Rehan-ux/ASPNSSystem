
using BLayer.Helpers;
using BLayer.Infrastructure;
using DLayer.DBContext;
using DLayer.DTOs.CustomerDto;
using DLayer.DTOs.GenderDTO;
using DLayer.DTOs.SharedDTO;
using DLayer.Entities;
using System.Collections.Generic;
using System.Linq;

namespace BLayer.Repositories
{
    public interface IGenderRepository
    {
        IQueryable<Gender> GetAllCustomer(GenderQueryPramter GenderParameters);

    }
    public class GenderRepository : Repository<Gender>, IGenderRepository
    {
        public GenderRepository(AppDBContext ctx) : base(ctx)
        { }

        public IQueryable<Gender> GetAllCustomer(GenderQueryPramter GenderParameters)
        {
            //var validFilter = new PaginationFilter(GenderParameters.PageNumber, GenderParameters.PageSize);
            IQueryable<Gender> Gender = GetAll().Where(i => i.IsDeleted == false &&i.IsActive==true)

                ;
            PublicSearchParametres(ref Gender, GenderParameters);
            return Gender;

        }

        public object GetAllCustomer(CustomerQueryPramter customerQueryPramter)
        {
            throw new NotImplementedException();
        }

        private void PublicSearchParametres(ref IQueryable<Gender> Gender, GenderQueryPramter GenderParameters)
        {


            if (Gender.Any())
            {


                if (!string.IsNullOrWhiteSpace(GenderParameters.SearchText))
                {
                    Gender = Gender.Where(o => o.NameAr.Contains(GenderParameters.SearchText.Trim()) 
                    || o.NameEn.Contains(GenderParameters.SearchText.Trim())
                    
                
                    );



                }
            }
        }


    }
}
