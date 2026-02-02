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

namespace Backend.Application.Features.Class.Commands.EditClass
{
    internal class EditClassCommandHandler : IRequestHandler<EditClassCommand, GeneralResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        public EditClassCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
        
        public async Task<GeneralResponse> Handle(EditClassCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var spec = new Specification<Classe>(c => c.IsActive && c.SubjectId == command.SubjectId && c.TeacherId == command.TeacherId && c.Id != command.Id);
                var selectedClass = await _unitOfWork.Repository<Classe>().GetFirstWithSpec(spec);

                if (selectedClass != null)
                    return new GeneralResponse(999, "Error, ya existe un registro con los mismos parametros");

                var notPermittedSpec = new Specification<Classe>(c => c.IsActive && c.TeacherId == command.TeacherId && c.Id != command.Id);
                var count = await _unitOfWork.Repository<Classe>().CountAsync(notPermittedSpec);

                if (count >= 2)
                    return new GeneralResponse(999, "Error, el profesor ya cuenta con dos materias registradas");

                var updateClass = await _unitOfWork.Repository<Classe>().GetByIdAsync(command.Id);

                if (updateClass == null)
                    return new GeneralResponse(999, $"Error no se encontro el registro con id {command.Id}");

                updateClass.TeacherId = command.TeacherId;
                updateClass.SubjectId = command.SubjectId;
                updateClass.UpdatedDate = DateTime.Today;

                await _unitOfWork.Repository<Classe>().UpdateAsync(updateClass);
                return new GeneralResponse(1, "Clase creada correctamente");

            }
            catch (Exception ex)
            {
                return new GeneralResponse(999, ex.Message);
            }
        }
 
    }
}
