using Backend.Application.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Specifications.Home
{
    internal class GetUserByParamsSpecCount : Specification<Student>
    {
        public GetUserByParamsSpecCount() : base
            (
            c => c.IsActive
            )
        {
        }
    }
}
