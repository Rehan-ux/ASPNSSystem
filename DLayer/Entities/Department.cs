using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLayer.Entities
{
    public class Department: BaseDomain
    {
        [Required]
        [MinLength(1), MaxLength(50)]
        public string NameAr { get; set; }
        [Required]
        [MinLength(1), MaxLength(50)]
        public string NameEn { get; set; }
        //Navigation proparty
       // public ICollection<Employee> Employees { get; set; }
    }
}
