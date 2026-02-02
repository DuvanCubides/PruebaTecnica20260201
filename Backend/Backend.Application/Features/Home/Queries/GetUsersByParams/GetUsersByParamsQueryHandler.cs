using AutoMapper;
using Backend.Application.Contracts;
using Backend.Application.Domain.Models;
using Backend.Application.Features.Subjects.Commands.AddSubject;
using Backend.Application.Helpers;
using Backend.Application.Models.ViewModels;
using Backend.Application.Models.ViewModels.Common;
using Backend.Application.Models.ViewModels.Home;
using Backend.Application.Specifications;
using Backend.Application.Specifications.Home;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace Backend.Application.Features.Home.Queries.GetUsersByParams
{
    internal class GetUsersByParamsQueryHandler : IRequestHandler<GetUsersByParamsQuery, GeneralResponseData<PaginationVm<DataStudendsVm>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationHelper _paginationHelper;
        public GetUsersByParamsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _paginationHelper = new PaginationHelper(mapper);
        }
        public async Task<GeneralResponseData<PaginationVm<DataStudendsVm>>> Handle(GetUsersByParamsQuery query, CancellationToken cancellationToken)
        {
            try
            {
                var spec = new GetUserByParamsSpec(query);
                var users = await _unitOfWork.Repository<Student>().GetAllWithSpec(spec);
                var specCount = new GetUserByParamsSpecCount();
                var total = await _unitOfWork.Repository<Student>().CountAsync(specCount);
                var userSelected = await _unitOfWork.Repository<Student>().GetFirstWithSpec(new Specification<Student>(c => c.IsActive && (string.IsNullOrEmpty(query.UserId) || c.UserId == query.UserId)));
                var userResult = users.Select((x, index) =>
                {
                    bool shareClassroom = userSelected != null && x.Classrooms.Any(c => c.IsActive && userSelected.Classrooms.Any(uc =>  uc.IsActive && uc.ClassId == c.ClassId));
                    return new DataStudendsVm
                    {
                        Name = shareClassroom ? $"{x.User.Name} {x.User.LastName}" : $"Usuario_{index}",
                        Subject = $"({string.Join(',', x.Classrooms.Where(x=> x.IsActive).Select(c => c.Class.Subject.Name).ToList())})",
                        Date = x.CreatedDate.ToString("dd/MM/yyyy HH:mm:ss")
                    };
                }).ToList();
                var data = _paginationHelper.PaginateClass(userResult, total, query.PageSize, query.PageIndex);
                return new GeneralResponseData<PaginationVm<DataStudendsVm>>(1, "Datos obtenidos correctamente", data);
            }
            catch (Exception ex)
            {
                return new GeneralResponseData<PaginationVm<DataStudendsVm>>(999, ex.Message, null);
            }
        }
    }
}
