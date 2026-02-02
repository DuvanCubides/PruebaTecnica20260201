using Backend.Application.Models.ViewModels;
using Backend.Application.Models.ViewModels.Common;
using Backend.Application.Models.ViewModels.Subjects;
using Backend.Application.Models.ViewModels.Teachers;
using Backend.Application.Specifications;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Features.Teachers.Queries.GetTeacherByParams
{
    public class GetTeacherByParamsQuery : GeneralParams, IRequest<GeneralResponseData<PaginationVm<TeacherVm>>>
    {
    }
}
