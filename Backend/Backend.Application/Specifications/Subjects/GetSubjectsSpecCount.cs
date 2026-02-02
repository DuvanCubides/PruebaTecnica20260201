using Backend.Application.Domain.Models;
using Backend.Application.Models.ViewModels.Subjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Specifications.Subjects
{
    internal class GetSubjectsSpecCount : Specification<Subject>
    {
        public GetSubjectsSpecCount(GeneralParams @params) : base
            (
            c =>
            (!@params.IsActive.HasValue || c.IsActive == @params.IsActive) &&
            (!@params.Id.HasValue || c.Id == @params.Id)
            )
        {

        }
    }
}
