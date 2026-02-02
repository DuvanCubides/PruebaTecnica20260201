using Backend.Application.Models.ViewModels.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Features.Classsrooms.Commands.DeleteClassroom
{
    public class DeleteClassroomCommand : IRequest<GeneralResponse>
    {
        public int Id { get; set; }
    }
}
