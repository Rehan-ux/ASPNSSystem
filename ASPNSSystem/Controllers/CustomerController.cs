using AutoMapper;
using BLayer.Infrastructure;
using CoreApiResponse;
using DLayer.DTOs.CustomerDto;
using DLayer.DTOs.GenderDTO;
using DLayer.Entities;
using DLayer.Helper.Wrapper;
using Helper;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;
using CoreApiResponse;
using System.Net;
using DLayer.DTOs.GenderDTO;
using DLayer.Helper.Wrapper;
using Helper;
using HELPER;

namespace ASPNSSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("MyPolicy")]
    public class CustomerController : BaseController
    {
        private readonly IUnitOfWork _uow;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly IMapper _mapper;
        public CustomerController(IUnitOfWork uow, IHostingEnvironment hostingEnvironment, IMapper mapper)
        {
            _uow = uow;
            _hostingEnvironment = hostingEnvironment;
            _mapper = mapper;
        }
        //GetAllcustomer
        [HttpGet, Route("GetAllCustomer")]
        public IActionResult GetAllCustomer([FromQuery] CustomerQueryPramter CustomerQueryPramter)
        {
            try
            {

                var Customerdata = _uow.CustomerRepository.GetAllCustomer(CustomerQueryPramter);
                int totalRecords = Customerdata.Count();
                var validFilter = new PaginationFilter(CustomerQueryPramter.PageNumber, CustomerQueryPramter.PageSize, totalRecords);
                var Filtered = Customerdata.Skip((validFilter.PageNumber - 1) * validFilter.PageSize).Take(validFilter.PageSize).ToList();
                var pagedReponse = PaginationHelper.CreatePagedReponse<Customer>(Filtered, validFilter, totalRecords);
                return Ok(pagedReponse);

            }
            catch (Exception ex)
            {
                return CustomResult(" Internal server error" + " " + ex.Message, HttpStatusCode.BadRequest);

            }


        }


        //GetCustomerbyId
        [HttpGet, Route("GetCustomer")]
        public IActionResult GetCustomer(int id)
        {
            try
            {
                var GetCustomer = _uow.CustomerRepository.GetById(id);

                if (GetCustomer == null)
                {
                    return CustomResult("Data Not Found", System.Net.HttpStatusCode.NotFound);

                }

                return CustomResult("Data  Found", GetCustomer);

            }
            catch (System.Exception ex)
            {

                return CustomResult(" Internal server error" + " " + ex.Message, HttpStatusCode.BadRequest);
            }
        }
        //add Customer
        [HttpPost, Route("AddCustomer")]
        public IActionResult AddCustomer(CustomerCreateDto CustomerDTO)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var CustomerDTOm = _mapper.Map<Customer>(CustomerDTO);
                    //GenderDTO.CreatedBy =this.User.Identity.Name));//**
                    CustomerDTO.CreatedOn = DateTime.Now;
                    _uow.CustomerRepository.Add(CustomerDTOm);
                    _uow.Save();
                    return CustomResult("Data has been Created", CustomerDTO, HttpStatusCode.OK);
                }
                catch (Exception ex)
                {

                    return CustomResult(" Internal server error" + " " + ex.Message, HttpStatusCode.BadRequest);
                }


            }
            return CustomResult(" Internal server error" + " " + ModelState, HttpStatusCode.BadRequest);
        }
        //Delete Customer
        [HttpDelete, Route("DeleteCustomer")]
        public IActionResult DeleteCustomer(int id)
        {
            var DeleteCustomer = _uow.CustomerRepository.GetById(id);
            if (DeleteCustomer != null)
            {
                DeleteCustomer.IsDeleted = true;
                DeleteCustomer.CreatedBy = DeleteCustomer.CreatedBy;
                DeleteCustomer.CreatedOn = DeleteCustomer.CreatedOn;
                //Gender.UpdatedBy =this.User.Identity.Name));//**
                DeleteCustomer.UpdatedOn = DateTime.Now;//***
                _uow.CustomerRepository.Update(DeleteCustomer);
                _uow.Save();
                return CustomResult("Data has been soft  deleted succesfully", DeleteCustomer, HttpStatusCode.OK);
            }
            return CustomResult("Data Not found", HttpStatusCode.BadRequest);
        }
        //Updatecustomer
        [HttpPut, Route("UpdateCustomer")]
        public IActionResult UpdateCustomer(int Id, CustomerCreateDto CustomerDTO)
        {

            try
            {
                if (CustomerDTO == null)
                {

                    return CustomResult("Data Not Found", System.Net.HttpStatusCode.BadRequest);

                }
                if (!ModelState.IsValid)
                {
                    return CustomResult("Invalid model object", HttpStatusCode.BadRequest);

                }
                var CustomerDTOEntity = _uow.GenderRepository.GetById(Id);
                if (CustomerDTOEntity == null)
                {
                    return CustomResult("Not Found", HttpStatusCode.BadRequest);
                }
                CustomerDTO.CreatedBy = CustomerDTOEntity.CreatedBy;
                CustomerDTO.CreatedOn = CustomerDTOEntity.CreatedOn;
                CustomerDTO.UpdatedOn = DateTime.Now;//***
                _mapper.Map(CustomerDTO, CustomerDTOEntity);
                _uow.GenderRepository.Update(CustomerDTOEntity);
                _uow.Save();

                return CustomResult("Data have Modified Succesfully", CustomerDTOEntity, HttpStatusCode.OK);

            }
            catch (Exception ex)
            {

                return CustomResult("Internal server error", HttpStatusCode.BadRequest);

            }
        }





    }
}
