using Backend.Application.Models.ViewModels.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Features.Teachers.Commands.DeleteTeacher
{
    public class DeleteTeacherCommand : IRequest<GeneralResponse>
    {
        public int Id { get; set; }
    }
}
