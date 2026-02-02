using Backend.Application.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Specifications.Teachers
{
    internal class GetTeachersSpec : Specification<Teacher>
    {
        public GetTeachersSpec(GeneralParams @params) : base
            (
            c => 
            (!@params.IsActive.HasValue || c.IsActive == @params.IsActive) &&
            (!@params.Id.HasValue || c.Id == @params.Id) 
            )
        {
            AddOrderByDescending(c => c.CreatedDate!);
            if (@params.Pagination)
                ApplyPaging(@params.PageSize * (@params.PageIndex - 1), @params.PageSize);

        }
    }
}
