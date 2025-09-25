using DLayer.DTOs.SharedDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLayer.DTOs.CustomerDto
{
    public class CustomerQueryPramter : PaginationParameters
    {
        //searching 
        public string? SearchText { get; set; } = null;

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; }
    }
}
