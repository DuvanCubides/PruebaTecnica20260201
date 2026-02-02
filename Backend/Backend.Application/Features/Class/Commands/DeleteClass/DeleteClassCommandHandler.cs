using AutoMapper;
using Backend.Application.Contracts;
using Backend.Application.Domain.Models;
using Backend.Application.Features.Class.Commands.AddClass;
using Backend.Application.Models.ViewModels.Common;
using Backend.Application.Specifications;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Features.Class.Commands.DeleteClass
{
    internal class DeleteClassCommandHandler : IRequestHandler<DeleteClassCommand, GeneralResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        public DeleteClassCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
        
        public async Task<GeneralResponse> Handle(DeleteClassCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var selectedClass = await _unitOfWork.Repository<Classe>().GetByIdAsync(command.Id);

                if (selectedClass == null)
                    return new GeneralResponse(999, $"Error, no se encontro el registro con id {command.Id}");

                if (!selectedClass.IsActive)
                    return new GeneralResponse(999, "Error, el registro ya se encuentra deshabilitado");

                selectedClass.IsActive = false;

                await _unitOfWork.Repository<Classe>().UpdateAsync(selectedClass);
                return new GeneralResponse(1, "Clase actualizada correctamente");

            }
            catch (Exception ex)
            {
                return new GeneralResponse(999, ex.Message);

            }
        }
    }
}
