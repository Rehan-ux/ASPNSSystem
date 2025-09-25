using DLayer.DTOs.SharedDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLayer.DTOs.DepartmentDTo
{
    public class DepartmentQueryPramter : PaginationParameters
    {
        public string? SearchText { get; set; } = null;

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; }
    }
}
