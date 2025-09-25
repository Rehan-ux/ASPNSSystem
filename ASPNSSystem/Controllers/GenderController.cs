using AutoMapper;
using BLayer.Infrastructure;

using DLayer.DTOs.GenderDTO;
using DLayer.DTOs.SharedDTO;
using DLayer.Entities;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Security.Claims;
using CoreApiResponse;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;
using AutoMapper.Configuration.Annotations;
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
    public class GenderController : BaseController
    {
        private readonly IUnitOfWork _uow;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly IMapper _mapper;
        public GenderController(IUnitOfWork uow, IHostingEnvironment hostingEnvironment, IMapper mapper)
        {
            _uow = uow;
            _hostingEnvironment = hostingEnvironment;
            _mapper = mapper;
        }

        [HttpGet, Route("GetAllGender")]
        public IActionResult GetAllGender([FromQuery] GenderQueryPramter GenderQueryPramter)
        {
            try
            {

                var Genderdata = _uow.GenderRepository.GetAllCustomer(GenderQueryPramter);
                var totalRecords = Genderdata.Count();
                var validFilter = new PaginationFilter(GenderQueryPramter.PageNumber, GenderQueryPramter.PageSize, totalRecords);
                var Filtered = Genderdata.Skip((validFilter.PageNumber - 1) * validFilter.PageSize).Take(validFilter.PageSize).ToList();
                var pagedReponse = PaginationHelper.CreatePagedReponse<Gender>(Filtered, validFilter, totalRecords);
                return Ok(pagedReponse);

            }
            catch (Exception ex)
            {
                return CustomResult(" Internal server error" + " " + ex.Message, HttpStatusCode.BadRequest);

            }
        }
        [HttpGet, Route("GetGender")]

        public IActionResult GetGender(int id)
        {
            try
            {
                var GetGender = _uow.GenderRepository.GetById(id);

                if (GetGender == null)
                {
                    return CustomResult("Data Not Found", System.Net.HttpStatusCode.NotFound);

                }

                return CustomResult("Data  Found", GetGender);

            }
            catch (System.Exception ex)
            {

                return CustomResult(" Internal server error" + " " + ex.Message, HttpStatusCode.BadRequest);
            }
        }
        [HttpPost, Route("AddGender")]

        public IActionResult AddGender(GenderCreatDto GenderDTO)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var GenderDTOm = _mapper.Map<Gender>(GenderDTO);
                    //GenderDTO.CreatedBy =this.User.Identity.Name));//**
                    GenderDTO.CreatedOn = DateTime.Now;
                    _uow.GenderRepository.Add(GenderDTOm);
                    _uow.Save();
                    return CustomResult("Data has been Created", GenderDTO, HttpStatusCode.OK);
                }
                catch (Exception ex)
                {

                    return CustomResult(" Internal server error" + " " + ex.Message, HttpStatusCode.BadRequest);
                }


            }
            return CustomResult(" Internal server error" + " " + ModelState, HttpStatusCode.BadRequest);

        }
        [HttpDelete, Route("DeleteGender")]

        public IActionResult DeleteGender(int id)
        {
            var DeleteGender = _uow.GenderRepository.GetById(id);
            if (DeleteGender != null)
            {
                DeleteGender.IsDeleted = true;
                DeleteGender.CreatedBy = DeleteGender.CreatedBy;
                DeleteGender.CreatedOn = DeleteGender.CreatedOn;
                //Gender.UpdatedBy =this.User.Identity.Name));//**
                DeleteGender.UpdatedOn = DateTime.Now;//***
                _uow.GenderRepository.Update(DeleteGender);
                _uow.Save();
                return CustomResult("Data has been soft  deleted succesfully", DeleteGender, HttpStatusCode.OK);
            }
            return CustomResult("Data Not found", HttpStatusCode.BadRequest);
        }
        [HttpPut, Route("UpdateGender")]

        public IActionResult UpdateGender(int Id, GenderCreatDto GenderDTO)
        {

            try
            {
                if (GenderDTO == null)
                {

                    return CustomResult("Data Not Found", System.Net.HttpStatusCode.BadRequest);

                }
                if (!ModelState.IsValid)
                {
                    return CustomResult("Invalid model object", HttpStatusCode.BadRequest);

                }
                var GenderDTOEntity = _uow.GenderRepository.GetById(Id);
                if (GenderDTOEntity == null)
                {
                    return CustomResult("Not Found", HttpStatusCode.BadRequest);
                }
                GenderDTO.CreatedBy = GenderDTOEntity.CreatedBy;
                GenderDTO.CreatedOn = GenderDTOEntity.CreatedOn;
                GenderDTO.UpdatedOn = DateTime.Now;//***
                _mapper.Map(GenderDTO, GenderDTOEntity);
                _uow.GenderRepository.Update(GenderDTOEntity);
                _uow.Save();

                return CustomResult("Data have Modified Succesfully", GenderDTOEntity, HttpStatusCode.OK);

            }
            catch (Exception ex)
            {

                return CustomResult("Internal server error", HttpStatusCode.BadRequest);

            }
        }
    }
}
