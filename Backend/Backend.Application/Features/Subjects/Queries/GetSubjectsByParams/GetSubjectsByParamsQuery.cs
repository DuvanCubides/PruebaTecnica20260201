using Backend.Application.Models.ViewModels;
using Backend.Application.Models.ViewModels.Classrooms;
using Backend.Application.Models.ViewModels.Common;
using Backend.Application.Models.ViewModels.Subjects;
using Backend.Application.Specifications;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Features.Subjects.Queries.GetSubjectsByParams
{
    public class GetSubjectsByParamsQuery : GeneralParams, IRequest<GeneralResponseData<PaginationVm<SubjectVm>>>
    {
    }
}
