using AutoMapper;
using Backend.Application.Contracts;
using Backend.Application.Domain.Models;
using Backend.Application.Features.Subjects.Commands.AddSubject;
using Backend.Application.Models.ViewModels.Common;
using Backend.Application.Specifications;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Features.Teachers.Commands.AddTeacher
{
    internal class AddTeacherCommandHandler : IRequestHandler<AddTeacherCommand, GeneralResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public AddTeacherCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<GeneralResponse> Handle(AddTeacherCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var spec = new Specification<Teacher>(
                    c => c.IsActive &&
                    (c.Name.ToLower() == command.Name.ToLower() &&
                    c.LastName.ToLower() == command.LastName.ToLower()) || 
                    c.Email.ToLower() == command.Email.ToLower()
                    );
                var selectedTeacher = await _unitOfWork.Repository<Teacher>().GetFirstWithSpec(spec);

                if (selectedTeacher != null)
                    return new GeneralResponse(999, "Error, ya existe un registro con el mismo nombre o el mismo correo electornico");

                var teacher = new Teacher(command.Name,command.LastName,command.Email,command.Speciality);
                var newTeacher = _mapper.Map<Teacher>(teacher);

                await _unitOfWork.Repository<Teacher>().AddAsync(newTeacher);
                return new GeneralResponse(1, "Profesor creado correctamente");

            }
            catch (Exception ex)
            {
                return new GeneralResponse(999, ex.Message);

            }
        }
    }
}
