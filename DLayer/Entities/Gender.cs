using DLayer.Entities;
using DLayer.DTOs.SharedDTO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLayer.Entities
{
    public class Gender : BaseDomain
    {

        /// <summary>
        /// User Nae
        /// </summary>
        [Required]
        [MinLength(1), MaxLength(50)]
        public string NameAr { get; set; }
        [Required]
        [MinLength(1), MaxLength(50)]
        public string NameEn { get; set; }

       

    }


}

