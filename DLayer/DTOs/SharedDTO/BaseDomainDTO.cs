using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLayer.DTOs.SharedDTO
{
    public class BaseDomainDTO
    {
        public DateTime? CreatedOn { get; set; } = null;
       
        public bool? IsActive { get; set; } = true;
     
        public DateTime? UpdatedOn { get; set; } = null;
   
        public int? CreatedBy { get; set; }
      
        public int? UpdatedBy { get; set; }

        public bool? IsDeleted { get; set; } = false;

    }
}
