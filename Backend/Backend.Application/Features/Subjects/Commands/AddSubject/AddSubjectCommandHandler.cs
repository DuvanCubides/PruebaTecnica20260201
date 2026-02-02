using AutoMapper;
using Backend.Application.Contracts;
using Backend.Application.Domain.Models;
using Backend.Application.Features.Classsrooms.Commands.AddClassroom;
using Backend.Application.Models.ViewModels.Common;
using Backend.Application.Specifications;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Features.Subjects.Commands.AddSubject
{
    internal class AddSubjectCommandHandler : IRequestHandler<AddSubjectCommand, GeneralResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public AddSubjectCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<GeneralResponse> Handle(AddSubjectCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var spec = new Specification<Subject>(c => c.IsActive && c.Name.ToLower() == command.Name.ToLower());
                var selectedSubject = await _unitOfWork.Repository<Subject>().GetFirstWithSpec(spec);

                if (selectedSubject != null)
                    return new GeneralResponse(999, "Error, ya existe un registro con el mismo nombre");

                var subject = new Subject(command.Name, command.Credits);
                var newSubject = _mapper.Map<Subject>(subject);

                await _unitOfWork.Repository<Subject>().AddAsync(newSubject);
                return new GeneralResponse(1, "Materia creada correctamente");

            }
            catch (Exception ex)
            {
                return new GeneralResponse(999, ex.Message);

            }
        }
    }
}
