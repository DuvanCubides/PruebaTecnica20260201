using AutoMapper;
using Backend.Application.Contracts;
using Backend.Application.Domain.Models;
using Backend.Application.Features.Class.Queries.GetClassByParams;
using Backend.Application.Helpers;
using Backend.Application.Models.ViewModels;
using Backend.Application.Models.ViewModels.Classes;
using Backend.Application.Models.ViewModels.Classrooms;
using Backend.Application.Models.ViewModels.Common;
using Backend.Application.Specifications.Classes;
using Backend.Application.Specifications.Classrooms;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Features.Classsrooms.Queries.GetClassroomByParams
{
    internal class GetClassroomByParamsQueryHandler : IRequestHandler<GetClassroomByParamsQuery, GeneralResponseData<PaginationVm<ClassroomVm>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationHelper _paginationHelper;
        public GetClassroomByParamsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _paginationHelper = new PaginationHelper(mapper);
        }
        public async Task<GeneralResponseData<PaginationVm<ClassroomVm>>> Handle(GetClassroomByParamsQuery query, CancellationToken cancellationToken)
        {
            try
            {
                var spec = new GetClassroomsSpec(query);
                var result = await _unitOfWork.Repository<Classroom>().GetAllWithSpec(spec);
                var specCount = new GetClassroomsSpecCount(query);
                var total = await _unitOfWork.Repository<Classroom>().CountAsync(specCount);
                var data = _paginationHelper.Paginate<Classroom, ClassroomVm>(result, total, query.PageSize, query.PageIndex);
                return new GeneralResponseData<PaginationVm<ClassroomVm>>(1, "Datos obtenidos correctamente", data);
            }
            catch (Exception ex)
            {
                return new GeneralResponseData<PaginationVm<ClassroomVm>>(999, ex.Message, null);
            }
        }
    }
}
