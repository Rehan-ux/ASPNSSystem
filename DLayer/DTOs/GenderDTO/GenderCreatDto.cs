using DLayer.DTOs.SharedDTO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DLayer.DTOs.GenderDTO
{
   public class GenderCreatDto : BaseDomainDTO
    {
        [Required]
        public string NameAr { get; set; }
        [Required]
        public string NameEn { get; set; }
    }
}
