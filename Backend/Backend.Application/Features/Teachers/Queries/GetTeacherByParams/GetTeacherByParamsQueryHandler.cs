using AutoMapper;
using Backend.Application.Contracts;
using Backend.Application.Domain.Models;
using Backend.Application.Features.Subjects.Queries.GetSubjectsByParams;
using Backend.Application.Helpers;
using Backend.Application.Models.ViewModels;
using Backend.Application.Models.ViewModels.Common;
using Backend.Application.Models.ViewModels.Subjects;
using Backend.Application.Models.ViewModels.Teachers;
using Backend.Application.Specifications.Subjects;
using Backend.Application.Specifications.Teachers;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Features.Teachers.Queries.GetTeacherByParams
{
    internal class GetTeacherByParamsQueryHandler : IRequestHandler<GetTeacherByParamsQuery, GeneralResponseData<PaginationVm<TeacherVm>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationHelper _paginationHelper;
        public GetTeacherByParamsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _paginationHelper = new PaginationHelper(mapper);
        }
        public async Task<GeneralResponseData<PaginationVm<TeacherVm>>> Handle(GetTeacherByParamsQuery query, CancellationToken cancellationToken)
        {
            try
            {
                var spec = new GetTeachersSpec(query);
                var result = await _unitOfWork.Repository<Teacher>().GetAllWithSpec(spec);
                var specCount = new GetTeachersSpecCount(query);
                var total = await _unitOfWork.Repository<Teacher>().CountAsync(specCount);
                var data = _paginationHelper.Paginate<Teacher, TeacherVm>(result, total, query.PageSize, query.PageIndex);
                return new GeneralResponseData<PaginationVm<TeacherVm>>(1, "Datos obtenidos correctamente", data);
            }
            catch (Exception ex)
            {
                return new GeneralResponseData<PaginationVm<TeacherVm>>(999, ex.Message, null);
            }
        }
    }
}
