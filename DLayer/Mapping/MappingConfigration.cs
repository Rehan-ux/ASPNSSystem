using AutoMapper;
using DLayer.Configuration;

using DLayer.DTOs.GenderDTO;
using DLayer.Entities;

namespace DLayer.Mapping
{

    public class MappingConfigration : AutoMapper.Profile
    {


        public MappingConfigration()
        {
           
            CreateMap<Customer, GenderCreatDto>(MemberList.Source).ReverseMap();
   

            


        }
    }
}
