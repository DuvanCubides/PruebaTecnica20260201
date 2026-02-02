using Backend.Application.Contracts;
using Backend.Application.Domain.Models;
using Backend.Application.Features.Teachers.Commands.EditTeacher;
using Backend.Application.Models.ViewModels.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Features.Teachers.Commands.DeleteTeacher
{
    internal class DeleteTeacherCommandHandler : IRequestHandler<DeleteTeacherCommand, GeneralResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        public DeleteTeacherCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<GeneralResponse> Handle(DeleteTeacherCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var selectedTeacher = await _unitOfWork.Repository<Teacher>().GetByIdAsync(command.Id);

                if (selectedTeacher == null)
                    return new GeneralResponse(999, $"Error, no se encontro el registro con id {command.Id}");

                if (!selectedTeacher.IsActive)
                    return new GeneralResponse(999, "Error, el registro ya se encuentra deshabilitado");

                selectedTeacher.IsActive = false;

                await _unitOfWork.Repository<Teacher>().UpdateAsync(selectedTeacher);
                return new GeneralResponse(1, "Profesor actualizado correctamente");

            }
            catch (Exception ex)
            {
                return new GeneralResponse(999, ex.Message);
            }
        }
    }
}
