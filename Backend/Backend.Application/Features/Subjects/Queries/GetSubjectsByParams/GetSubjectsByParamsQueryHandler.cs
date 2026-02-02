using AutoMapper;
using Backend.Application.Contracts;
using Backend.Application.Domain.Models;
using Backend.Application.Features.Classsrooms.Queries.GetClassroomByParams;
using Backend.Application.Helpers;
using Backend.Application.Models.ViewModels;
using Backend.Application.Models.ViewModels.Classrooms;
using Backend.Application.Models.ViewModels.Common;
using Backend.Application.Models.ViewModels.Subjects;
using Backend.Application.Specifications.Classrooms;
using Backend.Application.Specifications.Subjects;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Features.Subjects.Queries.GetSubjectsByParams
{
    internal class GetSubjectsByParamsQueryHandler : IRequestHandler<GetSubjectsByParamsQuery, GeneralResponseData<PaginationVm<SubjectVm>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationHelper _paginationHelper;
        public GetSubjectsByParamsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _paginationHelper = new PaginationHelper(mapper);
        }
        public async Task<GeneralResponseData<PaginationVm<SubjectVm>>> Handle(GetSubjectsByParamsQuery query, CancellationToken cancellationToken)
        {
            try
            {
                var spec = new GetSubjectsSpec(query);
                var result = await _unitOfWork.Repository<Subject>().GetAllWithSpec(spec);
                var specCount = new GetSubjectsSpecCount(query);
                var total = await _unitOfWork.Repository<Subject>().CountAsync(specCount);
                var data = _paginationHelper.Paginate<Subject, SubjectVm>(result, total, query.PageSize, query.PageIndex);
                return new GeneralResponseData<PaginationVm<SubjectVm>>(1, "Datos obtenidos correctamente", data);
            }
            catch (Exception ex)
            {
                return new GeneralResponseData<PaginationVm<SubjectVm>>(999, ex.Message, null);
            }
        }
    }
}
