using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Specifications
{
    public class GeneralParams : PaginationParams
    {
        public int? Id { get; set; }
        public bool? IsActive { get; set; }
    }
}
