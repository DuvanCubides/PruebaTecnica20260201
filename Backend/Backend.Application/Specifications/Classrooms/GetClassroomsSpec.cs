using Backend.Application.Domain.Models;
using Backend.Application.Features.Classsrooms.Queries.GetClassroomByParams;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Specifications.Classrooms
{
    internal class GetClassroomsSpec : Specification<Classroom>
    {
        public GetClassroomsSpec(GetClassroomByParamsQuery @params) : base
            (
            c => 
            c.Student.UserId == @params.UserId &&
            (!@params.IsActive.HasValue || c.IsActive == @params.IsActive) &&
            (!@params.Id.HasValue || c.Id == @params.Id) 
            )
        {
            AddInclude(c => c.Class);
            AddInclude(c => c.Student);
            AddInclude(c => c.Student.User);
            AddInclude(c => c.Class.Subject);
            AddInclude(c => c.Class.Teacher);
            AddOrderByDescending(c => c.CreatedDate!);
            if (@params.Pagination)
                ApplyPaging(@params.PageSize * (@params.PageIndex - 1), @params.PageSize);

        }
    }
}
