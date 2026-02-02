using Backend.Application.Models.ViewModels.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Features.Subjects.Commands.DeleteSubject
{
    public class DeleteSubjectCommand : IRequest<GeneralResponse>
    {
        public int Id { get; set; }
    }
}
