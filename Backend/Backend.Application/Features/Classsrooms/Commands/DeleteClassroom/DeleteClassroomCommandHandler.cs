using Backend.Application.Contracts;
using Backend.Application.Domain.Models;
using Backend.Application.Features.Class.Commands.DeleteClass;
using Backend.Application.Models.ViewModels.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Features.Classsrooms.Commands.DeleteClassroom
{
    internal class DeleteClassroomCommandHandler : IRequestHandler<DeleteClassroomCommand, GeneralResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        public DeleteClassroomCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<GeneralResponse> Handle(DeleteClassroomCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var selectedClassroom = await _unitOfWork.Repository<Classroom>().GetByIdAsync(command.Id);

                if (selectedClassroom == null)
                    return new GeneralResponse(999, $"Error, no se encontro el registro con id {command.Id}");

                if (!selectedClassroom.IsActive)
                    return new GeneralResponse(999, "Error, el registro ya se encuentra deshabilitado");

                selectedClassroom.IsActive = false;

                await _unitOfWork.Repository<Classroom>().UpdateAsync(selectedClassroom);
                return new GeneralResponse(1, "Salon actualizado correctamente");

            }
            catch (Exception ex)
            {
                return new GeneralResponse(999, ex.Message);

            }
        }
    }
}
