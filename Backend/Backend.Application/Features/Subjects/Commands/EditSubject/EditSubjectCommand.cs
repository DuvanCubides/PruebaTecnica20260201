using Backend.Application.Models.ViewModels.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Features.Subjects.Commands.EditSubject
{
    public class EditSubjectCommand : IRequest<GeneralResponse>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Credits { get; set; }
    }
}
