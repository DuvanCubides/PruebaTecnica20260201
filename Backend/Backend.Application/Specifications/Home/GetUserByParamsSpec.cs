using Backend.Application.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Specifications.Home
{
    internal class GetUserByParamsSpec:Specification<Student>
    {
        public GetUserByParamsSpec(PaginationParams @params) : base 
            (
            c=>c.IsActive
            )
        {
            AddInclude(c => c.User);
            AddInclude(c => c.Classrooms);
            IncludeString.AddRange(new[] { "Classrooms.Class", "Classrooms.Class.Subject" });
            AddOrderByDescending(c => c.CreatedDate!);
            if (@params.Pagination)
                ApplyPaging(@params.PageSize * (@params.PageIndex - 1), @params.PageSize);

        }
    }
}
