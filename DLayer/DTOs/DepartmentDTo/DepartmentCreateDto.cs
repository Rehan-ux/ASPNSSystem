using DLayer.DTOs.SharedDTO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLayer.DTOs.DepartmentDTo
{
    public class DepartmentCreateDto : BaseDomainDTO
    {
        [Required]
        [MinLength(1), MaxLength(50)]
        public string NameAr { get; set; }
        [Required]
        [MinLength(1), MaxLength(50)]
        public string NameEn { get; set; }
    }
}
