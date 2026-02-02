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

namespace Backend.Application.Features.Classsrooms.Commands.AddClassroom
{
    internal class AddClassroomCommandHandler : IRequestHandler<AddClassroomCommand, GeneralResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public AddClassroomCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<GeneralResponse> Handle(AddClassroomCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var student = await _unitOfWork.Repository<Student>().GetFirstWithSpec(new Specification<Student>(c=> c.UserId == command.StudentId));

                if (student == null)
                    return new GeneralResponse(999, "Error, no se encontro el estudiante");

                var spec = new Specification<Classroom>(c => c.IsActive && c.ClassId == command.ClassId && c.StudentId == student.Id);
                var selectedClass = await _unitOfWork.Repository<Classroom>().GetFirstWithSpec(spec);

                if (selectedClass != null)
                    return new GeneralResponse(999, "Error, ya existe un registro con los mismos parametros");

                var countSpec = new Specification<Classroom>(c =>c.IsActive && c.StudentId == student.Id);
                var totalClasses = await _unitOfWork.Repository<Classroom>().CountAsync(countSpec);

                if (totalClasses >= 3)
                    return new GeneralResponse(999, "El estudiante ya tiene 3 materias registradas");

                var classSpec = new Specification<Classe>(c => c.IsActive && c.Id == command.ClassId);
                var newClass = await _unitOfWork.Repository<Classe>().GetFirstWithSpec(classSpec);
                if (newClass == null)
                    return new GeneralResponse(999, "La clase no existe");

                var teacherId = newClass.TeacherId;

                var teacherSpec = new Specification<Classroom>(c => c.IsActive && c.StudentId == student.Id && c.Class.TeacherId == teacherId);
                var sameTeacher = await _unitOfWork.Repository<Classroom>().GetFirstWithSpec(teacherSpec);

                if (sameTeacher != null)
                    return new GeneralResponse(999, "El estudiante ya tiene una clase con este profesor");

                var classe = new Classroom(student.Id, command.ClassId);
                var newClasse = _mapper.Map<Classroom>(classe);

                await _unitOfWork.Repository<Classroom>().AddAsync(newClasse);
                return new GeneralResponse(1, "Salon creado correctamente");

            }
            catch (Exception ex)
            {
                return new GeneralResponse(999, ex.Message);
            }
        }
    }
}
