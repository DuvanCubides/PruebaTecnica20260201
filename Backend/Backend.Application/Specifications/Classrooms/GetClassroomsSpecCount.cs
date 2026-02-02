using Backend.Application.Domain.Models;
using Backend.Application.Features.Classsrooms.Queries.GetClassroomByParams;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Specifications.Classrooms
{
    internal class GetClassroomsSpecCount : Specification<Classroom>
    {
        public GetClassroomsSpecCount(GetClassroomByParamsQuery @params) : base
            (
            c =>
            c.Student.UserId == @params.UserId &&
            (!@params.IsActive.HasValue || c.IsActive == @params.IsActive) &&
            (!@params.Id.HasValue || c.Id == @params.Id)
            )
        {

        }
    }
}
