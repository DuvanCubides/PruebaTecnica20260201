using Backend.Application.Models.ViewModels;
using Backend.Application.Models.ViewModels.Common;
using Backend.Application.Models.ViewModels.Home;
using Backend.Application.Specifications;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Features.Home.Queries.GetUsersByParams
{
    public class GetUsersByParamsQuery: PaginationParams, IRequest<GeneralResponseData<PaginationVm<DataStudendsVm>>>
    {
        public string? UserId { get; set; }
    }
}
