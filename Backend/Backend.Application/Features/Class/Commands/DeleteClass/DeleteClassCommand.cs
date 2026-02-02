using Backend.Application.Models.ViewModels.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Features.Class.Commands.DeleteClass
{
    public class DeleteClassCommand : IRequest<GeneralResponse>
    {
        public int Id { get; set; }
    }
}
