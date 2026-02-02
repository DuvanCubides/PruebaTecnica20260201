using Backend.Application.Contracts;
using Backend.Application.Domain.Models;
using Backend.Application.Features.Classsrooms.Commands.DeleteClassroom;
using Backend.Application.Models.ViewModels.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Features.Subjects.Commands.DeleteSubject
{
    internal class DeleteSubjectCommandHandler : IRequestHandler<DeleteSubjectCommand, GeneralResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        public DeleteSubjectCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<GeneralResponse> Handle(DeleteSubjectCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var selectedSubject = await _unitOfWork.Repository<Subject>().GetByIdAsync(command.Id);

                if (selectedSubject == null)
                    return new GeneralResponse(999, $"Error, no se encontro el registro con id {command.Id}");

                if (!selectedSubject.IsActive)
                    return new GeneralResponse(999, "Error, el registro ya se encuentra deshabilitado");

                selectedSubject.IsActive = false;

                await _unitOfWork.Repository<Subject>().UpdateAsync(selectedSubject);
                return new GeneralResponse(1, "Materia actualizada correctamente");

            }
            catch (Exception ex)
            {
                return new GeneralResponse(999, ex.Message);
            }
        }
    }
}
