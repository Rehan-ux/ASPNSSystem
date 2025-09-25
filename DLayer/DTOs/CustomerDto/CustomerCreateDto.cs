using DLayer.DTOs.SharedDTO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLayer.DTOs.CustomerDto
{
    public class CustomerCreateDto : BaseDomainDTO
    {
        [Required]
        public string FName { get; set; }
        [Required]
        public string LName { get; set; }
        public int Age { get; set; }
        public string address { get; set; }
    }
}
