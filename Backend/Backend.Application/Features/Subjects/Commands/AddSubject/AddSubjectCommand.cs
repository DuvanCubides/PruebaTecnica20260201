using Backend.Application.Models.ViewModels.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Features.Subjects.Commands.AddSubject
{
    public class AddSubjectCommand : IRequest<GeneralResponse>
    {
        public string Name { get; set; }
        public int Credits { get; set; }
    }
}
