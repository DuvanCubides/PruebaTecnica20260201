using Backend.Application.Models.ViewModels.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Features.Class.Commands.AddClass
{
    public class AddClassCommand : IRequest<GeneralResponse>
    {
        public int SubjectId { get; set; }
        public int TeacherId { get; set; }

    }
}
