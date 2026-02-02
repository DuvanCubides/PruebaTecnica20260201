using AutoMapper;
using Backend.Application.Contracts;
using Backend.Application.Domain.Models;
using Backend.Application.Features.Home.Queries.GetUsersByParams;
using Backend.Application.Helpers;
using Backend.Application.Models.ViewModels;
using Backend.Application.Models.ViewModels.Classes;
using Backend.Application.Models.ViewModels.Common;
using Backend.Application.Models.ViewModels.Home;
using Backend.Application.Specifications;
using Backend.Application.Specifications.Classes;
using Backend.Application.Specifications.Home;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Features.Class.Queries.GetClassByParams
{
    internal class GetClassByParamsQueryHandler : IRequestHandler<GetClassByParamsQuery, GeneralResponseData<PaginationVm<ClasseVm>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationHelper _paginationHelper;
        public GetClassByParamsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _paginationHelper = new PaginationHelper(mapper);
        }
        public async Task<GeneralResponseData<PaginationVm<ClasseVm>>> Handle(GetClassByParamsQuery query, CancellationToken cancellationToken)
        {
            try
            {
                var spec = new GetClassesSpec(query);
                var result = await _unitOfWork.Repository<Classe>().GetAllWithSpec(spec);
                var specCount = new GetClassesSpecCount(query);
                var total = await _unitOfWork.Repository<Classe>().CountAsync(specCount);
                var data = _paginationHelper.Paginate<Classe,ClasseVm>(result, total, query.PageSize, query.PageIndex);
                return new GeneralResponseData<PaginationVm<ClasseVm>>(1, "Datos obtenidos correctamente", data);
            }
            catch (Exception ex)
            {
                return new GeneralResponseData<PaginationVm<ClasseVm>>(999, ex.Message, null);
            }
        }
    }
}
