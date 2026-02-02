using Backend.Application.Contracts;
using Backend.Application.Domain.Models;
using Backend.Application.Features.Classsrooms.Commands.EditClassroom;
using Backend.Application.Models.ViewModels.Common;
using Backend.Application.Specifications;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Features.Subjects.Commands.EditSubject
{
    internal class EditSubjectCommandHandler : IRequestHandler<EditSubjectCommand, GeneralResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        public EditSubjectCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<GeneralResponse> Handle(EditSubjectCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var spec = new Specification<Subject>(c => c.IsActive && c.Name.ToLower() == command.Name.ToLower() && c.Credits == command.Credits);
                var selectedSubject = await _unitOfWork.Repository<Subject>().GetFirstWithSpec(spec);

                if (selectedSubject != null)
                    return new GeneralResponse(999, "Error, ya existe un registro con los mismos parametros");

                var updaterSubject = await _unitOfWork.Repository<Subject>().GetByIdAsync(command.Id);

                if (updaterSubject == null)
                    return new GeneralResponse(999, $"Error, no se encontro el registro con id {command.Id}");

                updaterSubject.Name = command.Name;
                updaterSubject.Credits = command.Credits;
                updaterSubject.UpdatedDate = DateTime.Today;

                await _unitOfWork.Repository<Subject>().UpdateAsync(updaterSubject);
                return new GeneralResponse(1, "Materia actualizada correctamente");

            }
            catch (Exception ex)
            {
                return new GeneralResponse(999, ex.Message);

            }
        }
    }
}
