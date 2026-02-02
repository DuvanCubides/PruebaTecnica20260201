using Backend.Application.Domain.Models;
using Backend.Application.Models.ViewModels.Teachers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Specifications.Teachers
{
    internal class GetTeachersSpecCount : Specification<Teacher>
    {
        public GetTeachersSpecCount(GeneralParams @params) : base
            (
            c =>
            (!@params.IsActive.HasValue || c.IsActive == @params.IsActive) &&
            (!@params.Id.HasValue || c.Id == @params.Id)
            )
        {

        }
    }
}
