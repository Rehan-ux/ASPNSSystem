using DLayer.DTOs.SharedDTO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLayer.DTOs.EmployeeDTO
{
    public class EmployeeCreateDto : BaseDomainDTO
    {
        [Required]
        [MinLength(1), MaxLength(50)]
        public string NameAr { get; set; }
        [Required]
        [MinLength(1), MaxLength(50)]
        public string NameEn { get; set; }
        public int DateOfBirth { get; set; }
        [Required]
        public int phoneNumber { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public int DepartmentId { get ; set; }
       
    }
}
