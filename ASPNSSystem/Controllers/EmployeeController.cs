using AutoMapper;
using BLayer.Infrastructure;
using CoreApiResponse;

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
using DLayer.DTOs.EmployeeDTO;

namespace ASPNSSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("MyPolicy")]
    public class EmployeeController : BaseController
    {
        private readonly IUnitOfWork _uow;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly IMapper _mapper;
        public EmployeeController(IUnitOfWork uow, IHostingEnvironment hostingEnvironment, IMapper mapper)
        {
            _uow = uow;
            _hostingEnvironment = hostingEnvironment;
            _mapper = mapper;
        }
        //GetAllEmployee
        [HttpGet, Route("GetAllEmployee")]
        public IActionResult GetAllEmployee([FromQuery] EmployeeQueryPramter EmployeeQueryPramter)
        {
            try
            {

                var Employeedata = _uow.EmployeeRepository.GetAllEmployee(EmployeeQueryPramter);
                int totalRecords = Employeedata.Count();
                var validFilter = new PaginationFilter(EmployeeQueryPramter.PageNumber, EmployeeQueryPramter.PageSize, totalRecords);
                var Filtered = Employeedata.Skip((validFilter.PageNumber - 1) * validFilter.PageSize).Take(validFilter.PageSize).ToList();
                var pagedReponse = PaginationHelper.CreatePagedReponse<Employee>(Filtered, validFilter, totalRecords);
                return Ok(pagedReponse);

            }
            catch (Exception ex)
            {
                return CustomResult(" Internal server error" + " " + ex.Message, HttpStatusCode.BadRequest);

            }


        }


        //GetEmployeebyId
        [HttpGet, Route("GetEmployee")]
        public IActionResult GetEmployee(int id)
        {
            try
            {
                var GetEmployee = _uow.EmployeeRepository.GetById(id);

                if (GetEmployee == null)
                {
                    return CustomResult("Data Not Found", System.Net.HttpStatusCode.NotFound);

                }

                return CustomResult("Data  Found", GetEmployee);

            }
            catch (System.Exception ex)
            {

                return CustomResult(" Internal server error" + " " + ex.Message, HttpStatusCode.BadRequest);
            }
        }
        //add Employee
        [HttpPost, Route("AddEmployee")]
        public IActionResult AddEmployee(EmployeeCreateDto EmployeeDTO)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var EmployeeDTOm = _mapper.Map<Employee>(EmployeeDTO);
                    //GenderDTO.CreatedBy =this.User.Identity.Name));//**
                    EmployeeDTO.CreatedOn = DateTime.Now;
                    _uow.EmployeeRepository.Add(EmployeeDTOm);
                    _uow.Save();
                    return CustomResult("Data has been Created", EmployeeDTO, HttpStatusCode.OK);
                }
                catch (Exception ex)
                {

                    return CustomResult(" Internal server error" + " " + ex.Message, HttpStatusCode.BadRequest);
                }


            }
            return CustomResult(" Internal server error" + " " + ModelState, HttpStatusCode.BadRequest);
        }
        //Delete Employee
        [HttpDelete, Route("DeleteEmployee")]
        public IActionResult DeleteEmployee(int id)
        {
            var DeleteEmployee = _uow.EmployeeRepository.GetById(id);
            if (DeleteEmployee != null)
            {
                DeleteEmployee.IsDeleted = true;
                DeleteEmployee.CreatedBy = DeleteEmployee.CreatedBy;
                DeleteEmployee.CreatedOn = DeleteEmployee.CreatedOn;
                //Gender.UpdatedBy =this.User.Identity.Name));//**
                DeleteEmployee.UpdatedOn = DateTime.Now;//***
                _uow.EmployeeRepository.Update(DeleteEmployee);
                _uow.Save();
                return CustomResult("Data has been soft  deleted succesfully", DeleteEmployee, HttpStatusCode.OK);
            }
            return CustomResult("Data Not found", HttpStatusCode.BadRequest);
        }
        //UpdateEmployee
        [HttpPut, Route("UpdateEmployee")]
        public IActionResult UpdateEmployee(int Id, EmployeeCreateDto EmployeeDTO)
        {

            try
            {
                if (EmployeeDTO == null)
                {

                    return CustomResult("Data Not Found", System.Net.HttpStatusCode.BadRequest);

                }
                if (!ModelState.IsValid)
                {
                    return CustomResult("Invalid model object", HttpStatusCode.BadRequest);

                }
                var EmployeeDTOEntity = _uow.GenderRepository.GetById(Id);
                if (EmployeeDTOEntity == null)
                {
                    return CustomResult("Not Found", HttpStatusCode.BadRequest);
                }
                EmployeeDTO.CreatedBy = EmployeeDTOEntity.CreatedBy;
                EmployeeDTO.CreatedOn = EmployeeDTOEntity.CreatedOn;
                EmployeeDTO.UpdatedOn = DateTime.Now;//***
                _mapper.Map(EmployeeDTO, EmployeeDTOEntity);
                _uow.GenderRepository.Update(EmployeeDTOEntity);
                _uow.Save();

                return CustomResult("Data have Modified Succesfully", EmployeeDTOEntity, HttpStatusCode.OK);

            }
            catch (Exception ex)
            {

                return CustomResult("Internal server error", HttpStatusCode.BadRequest);

            }
        }





    }
}
