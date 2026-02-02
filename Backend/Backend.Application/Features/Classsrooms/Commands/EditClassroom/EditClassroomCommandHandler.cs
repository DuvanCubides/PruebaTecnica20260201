using Backend.Application.Contracts;
using Backend.Application.Domain.Models;
using Backend.Application.Features.Class.Commands.EditClass;
using Backend.Application.Models.ViewModels.Common;
using Backend.Application.Specifications;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Features.Classsrooms.Commands.EditClassroom
{
    internal class EditClassroomCommandHandler : IRequestHandler<EditClassroomCommand, GeneralResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        public EditClassroomCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<GeneralResponse> Handle(EditClassroomCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var student = await _unitOfWork.Repository<Student>().GetFirstWithSpec(new Specification<Student>(c => c.UserId == command.StudentId));

                if (student == null)
                    return new GeneralResponse(999, "No se encontró el estudiante");

                var classSpec = new Specification<Classe>(c => c.Id == command.ClassId);
                var newClass = await _unitOfWork.Repository<Classe>().GetFirstWithSpec(classSpec);

                if (newClass == null)
                    return new GeneralResponse(999, "La clase no existe");

                var teacherId = newClass.TeacherId;

                var existSpec = new Specification<Classroom>(c => c.IsActive && c.StudentId == student.Id && c.ClassId == command.ClassId && c.Id != command.Id);
                var exist = await _unitOfWork.Repository<Classroom>().GetFirstWithSpec(existSpec);

                if (exist != null)
                    return new GeneralResponse(999, "El estudiante ya está inscrito en esta clase");

                var countSpec = new Specification<Classroom>(c => c.IsActive && c.StudentId == student.Id && c.Id != command.Id);
                var totalClasses = await _unitOfWork.Repository<Classroom>().CountAsync(countSpec);

                if (totalClasses >= 3)
                    return new GeneralResponse(999, "El estudiante ya tiene 3 materias registradas");

                var teacherSpec = new Specification<Classroom>(c => c.IsActive && c.StudentId == student.Id && c.Class.TeacherId == teacherId && c.Id != command.Id);
                var sameTeacher = await _unitOfWork.Repository<Classroom>().GetFirstWithSpec(teacherSpec);

                if (sameTeacher != null)
                    return new GeneralResponse(999, "El estudiante ya tiene una clase con este profesor");

                var updateClassroom = await _unitOfWork.Repository<Classroom>().GetByIdAsync(command.Id);

                if (updateClassroom == null)
                    return new GeneralResponse(999, $"Error, no se encontro el registro con id {command.Id}");

                updateClassroom.StudentId = student.Id;
                updateClassroom.ClassId = command.ClassId;
                updateClassroom.UpdatedDate = DateTime.Today;

                await _unitOfWork.Repository<Classroom>().UpdateAsync(updateClassroom);
                return new GeneralResponse(1, "Salon actualizado correctamente");

            }
            catch (Exception ex)
            {
                return new GeneralResponse(999, ex.Message);
            }

        }
    }
}
