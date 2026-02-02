using Backend.Application.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Specifications.Classes
{
    internal class GetClassesSpecCount : Specification<Classe>
    {
        public GetClassesSpecCount(GeneralParams @params) : base
            (
            c =>
            (!@params.IsActive.HasValue || c.IsActive == @params.IsActive) &&
            (!@params.Id.HasValue || c.Id == @params.Id)
            )
        {

        }
    }
}
