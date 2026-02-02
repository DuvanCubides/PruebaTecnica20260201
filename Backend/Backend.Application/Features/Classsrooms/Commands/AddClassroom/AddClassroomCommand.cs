using Backend.Application.Models.ViewModels.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Features.Classsrooms.Commands.AddClassroom
{
    public class AddClassroomCommand : IRequest<GeneralResponse>
    {
        public int ClassId { get; set; }
        public string StudentId { get; set; }

    }
}
