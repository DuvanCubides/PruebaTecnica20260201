using AutoMapper;
using Backend.Application.Contracts;
using Backend.Application.Domain.Models;
using Backend.Application.Models.ViewModels.Common;
using Backend.Application.Specifications;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Features.Class.Commands.AddClass
{
    internal class AddClassCommandHandler : IRequestHandler<AddClassCommand, GeneralResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public AddClassCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<GeneralResponse> Handle(AddClassCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var spec = new Specification<Classe>(c => c.IsActive && c.SubjectId == command.SubjectId && c.TeacherId == command.TeacherId );
                var selectedClass = await _unitOfWork.Repository<Classe>().GetFirstWithSpec(spec);

                if (selectedClass != null)
                    return new GeneralResponse(999, "Error, ya existe un registro con los mismos parametros");

                var notPermittedSpec = new Specification<Classe>(c => c.IsActive && c.TeacherId == command.TeacherId);
                var count = await _unitOfWork.Repository<Classe>().CountAsync(notPermittedSpec);

                if (count>= 2)
                    return new GeneralResponse(999, "Error, el profesor ya cuenta con dos materias registradas");

                var classe = new Classe(command.TeacherId, command.SubjectId);
                var newClasse = _mapper.Map<Classe>(classe);

                await _unitOfWork.Repository<Classe>().AddAsync(newClasse);
                return new GeneralResponse(1, "Clase creada correctamente");

            }
            catch (Exception ex)
            {
                return new GeneralResponse(999, ex.Message);

            }
        }
    }
}
