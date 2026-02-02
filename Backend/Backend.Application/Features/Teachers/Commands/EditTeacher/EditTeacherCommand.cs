using Backend.Application.Models.ViewModels.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Features.Teachers.Commands.EditTeacher
{
    public class EditTeacherCommand : IRequest<GeneralResponse>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Speciality { get; set; }
    }
}
