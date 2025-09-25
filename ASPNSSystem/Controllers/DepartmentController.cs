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
using DLayer.DTOs.DepartmentDTo;

namespace ASPNSSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("MyPolicy")]
    public class DepartmentController : BaseController
    {
        private readonly IUnitOfWork _uow;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly IMapper _mapper;
        public DepartmentController(IUnitOfWork uow, IHostingEnvironment hostingEnvironment, IMapper mapper)
        {
            _uow = uow;
            _hostingEnvironment = hostingEnvironment;
            _mapper = mapper;
        }
        //GetAllDepartment
        [HttpGet, Route("GetAllDepartment")]
        public IActionResult GetAllDepartment([FromQuery] DepartmentQueryPramter DepartmentQueryPramter)
        {
            try
            {

                var Departmentdata = _uow.DepartmentRepository.GetAllDepartment(DepartmentQueryPramter);
                int totalRecords = Departmentdata.Count();
                var validFilter = new PaginationFilter(DepartmentQueryPramter.PageNumber, DepartmentQueryPramter.PageSize, totalRecords);
                var Filtered = Departmentdata.Skip((validFilter.PageNumber - 1) * validFilter.PageSize).Take(validFilter.PageSize).ToList();
                var pagedReponse = PaginationHelper.CreatePagedReponse<Department>(Filtered, validFilter, totalRecords);
                return Ok(pagedReponse);

            }
            catch (Exception ex)
            {
                return CustomResult(" Internal server error" + " " + ex.Message, HttpStatusCode.BadRequest);

            }


        }


        //GetDepartmentbyId
        [HttpGet, Route("GetDepartment")]
        public IActionResult GetDepartment(int id)
        {
            try
            {
                var GetDepartment = _uow.DepartmentRepository.GetById(id);

                if (GetDepartment == null)
                {
                    return CustomResult("Data Not Found", System.Net.HttpStatusCode.NotFound);

                }

                return CustomResult("Data  Found", GetDepartment);

            }
            catch (System.Exception ex)
            {

                return CustomResult(" Internal server error" + " " + ex.Message, HttpStatusCode.BadRequest);
            }
        }
        //add Department
        [HttpPost, Route("AddDepartment")]
        public IActionResult AddDepartment(DepartmentCreateDto DepartmentDTO)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var DepartmentDTOm = _mapper.Map<Department>(DepartmentDTO);
                    //GenderDTO.CreatedBy =this.User.Identity.Name));//**
                    DepartmentDTO.CreatedOn = DateTime.Now;
                    _uow.DepartmentRepository.Add(DepartmentDTOm);
                    _uow.Save();
                    return CustomResult("Data has been Created", DepartmentDTO, HttpStatusCode.OK);
                }
                catch (Exception ex)
                {

                    return CustomResult(" Internal server error" + " " + ex.Message, HttpStatusCode.BadRequest);
                }


            }
            return CustomResult(" Internal server error" + " " + ModelState, HttpStatusCode.BadRequest);
        }
        //Delete Department
        [HttpDelete, Route("DeleteDepartment")]
        public IActionResult DeleteDepartment(int id)
        {
            var DeleteDepartment = _uow.DepartmentRepository.GetById(id);
            if (DeleteDepartment != null)
            {
                DeleteDepartment.IsDeleted = true;
                DeleteDepartment.CreatedBy = DeleteDepartment.CreatedBy;
                DeleteDepartment.CreatedOn = DeleteDepartment.CreatedOn;
                //Gender.UpdatedBy =this.User.Identity.Name));//**
                DeleteDepartment.UpdatedOn = DateTime.Now;//***
                _uow.DepartmentRepository.Update(DeleteDepartment);
                _uow.Save();
                return CustomResult("Data has been soft  deleted succesfully", DeleteDepartment, HttpStatusCode.OK);
            }
            return CustomResult("Data Not found", HttpStatusCode.BadRequest);
        }
        //UpdateDepartment
        [HttpPut, Route("UpdateDepartment")]
        public IActionResult UpdateDepartment(int Id, DepartmentCreateDto DepartmentDTO)
        {

            try
            {
                if (DepartmentDTO == null)
                {

                    return CustomResult("Data Not Found", System.Net.HttpStatusCode.BadRequest);

                }
                if (!ModelState.IsValid)
                {
                    return CustomResult("Invalid model object", HttpStatusCode.BadRequest);

                }
                var DepartmentDTOEntity = _uow.GenderRepository.GetById(Id);
                if (DepartmentDTOEntity == null)
                {
                    return CustomResult("Not Found", HttpStatusCode.BadRequest);
                }
                DepartmentDTO.CreatedBy = DepartmentDTOEntity.CreatedBy;
                DepartmentDTO.CreatedOn = DepartmentDTOEntity.CreatedOn;
                DepartmentDTO.UpdatedOn = DateTime.Now;//***
                _mapper.Map(DepartmentDTO, DepartmentDTOEntity);
                _uow.GenderRepository.Update(DepartmentDTOEntity);
                _uow.Save();

                return CustomResult("Data have Modified Succesfully", DepartmentDTOEntity, HttpStatusCode.OK);

            }
            catch (Exception ex)
            {

                return CustomResult("Internal server error", HttpStatusCode.BadRequest);

            }
        }





    }
}
