using Backend.Application.Models.ViewModels;
using Backend.Application.Models.ViewModels.Classes;
using Backend.Application.Models.ViewModels.Common;
using Backend.Application.Specifications;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Features.Class.Queries.GetClassByParams
{
    public class GetClassByParamsQuery:GeneralParams, IRequest<GeneralResponseData<PaginationVm<ClasseVm>>>
    {
    }
}
