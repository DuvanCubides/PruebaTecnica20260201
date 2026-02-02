using Backend.Application.Models.ViewModels.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Features.Teachers.Commands.AddTeacher
{
    public class AddTeacherCommand : IRequest<GeneralResponse>
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Speciality { get; set; }
    }
}
