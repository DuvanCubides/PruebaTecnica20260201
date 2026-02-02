using Backend.Application.Models.ViewModels;
using Backend.Application.Models.ViewModels.Classes;
using Backend.Application.Models.ViewModels.Classrooms;
using Backend.Application.Models.ViewModels.Common;
using Backend.Application.Specifications;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Features.Classsrooms.Queries.GetClassroomByParams
{
    public class GetClassroomByParamsQuery : GeneralParams, IRequest<GeneralResponseData<PaginationVm<ClassroomVm>>>
    {
        public string UserId { get; set; }
    }
}
