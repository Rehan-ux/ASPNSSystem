using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLayer.Entities
{
    public class Employee : BaseDomain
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
        //fK
        public int DepartmentId { get; set; }
        //pk Navigation property
        public Department Department { get; set; }
        


    }
}
