using Backend.Application.Contracts;
using Backend.Application.Domain.Models;
using Backend.Application.Features.Subjects.Commands.DeleteSubject;
using Backend.Application.Features.Subjects.Commands.EditSubject;
using Backend.Application.Models.ViewModels.Common;
using Backend.Application.Specifications;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Features.Teachers.Commands.EditTeacher
{
    internal class EditTeacherCommandHandler : IRequestHandler<EditTeacherCommand, GeneralResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        public EditTeacherCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<GeneralResponse> Handle(EditTeacherCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var spec = new Specification<Teacher>(c => 
                c.IsActive && 
                c.Name.ToLower() == command.Name.ToLower() &&
                c.LastName.ToLower() == command.LastName.ToLower() &&
                c.Email.ToLower() == command.Email.ToLower() &&
                c.Speciality.ToLower() == command.Speciality.ToLower());

                var selectedTeacher = await _unitOfWork.Repository<Teacher>().GetFirstWithSpec(spec);

                if (selectedTeacher != null)
                    return new GeneralResponse(999, "Error, ya existe un registro con los mismos parametros");

                var updateTeacher = await _unitOfWork.Repository<Teacher>().GetByIdAsync(command.Id);

                if (updateTeacher == null)
                    return new GeneralResponse(999, $"Error, no se encontro el registro con id {command.Id}");

                updateTeacher.Name = command.Name;
                updateTeacher.LastName = command.LastName;
                updateTeacher.Email = command.Email;
                updateTeacher.Speciality = command.Speciality;
                updateTeacher.UpdatedDate = DateTime.Today;

                await _unitOfWork.Repository<Teacher>().UpdateAsync(updateTeacher);
                return new GeneralResponse(1, "Profesor actualizado correctamente");

            }
            catch (Exception ex)
            {
                return new GeneralResponse(999, ex.Message);

            }
        }
    }
}
