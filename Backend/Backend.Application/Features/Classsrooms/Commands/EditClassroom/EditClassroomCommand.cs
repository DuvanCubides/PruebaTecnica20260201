using Backend.Application.Models.ViewModels.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Features.Classsrooms.Commands.EditClassroom
{
    public class EditClassroomCommand : IRequest<GeneralResponse>
    {
        public int Id { get; set; }
        public int ClassId { get; set; }
        public string StudentId { get; set; }

    }
}
