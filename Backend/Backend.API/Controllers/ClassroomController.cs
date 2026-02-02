using Backend.Application.Features.Classsrooms.Commands.AddClassroom;
using Backend.Application.Features.Classsrooms.Commands.DeleteClassroom;
using Backend.Application.Features.Classsrooms.Commands.EditClassroom;
using Backend.Application.Features.Classsrooms.Queries.GetClassroomByParams;
using Backend.Application.Features.Subjects.Commands.AddSubject;
using Backend.Application.Features.Subjects.Commands.DeleteSubject;
using Backend.Application.Features.Subjects.Commands.EditSubject;
using Backend.Application.Features.Subjects.Queries.GetSubjectsByParams;
using Backend.Application.Models.ViewModels;
using Backend.Application.Models.ViewModels.Classrooms;
using Backend.Application.Models.ViewModels.Common;
using Backend.Application.Models.ViewModels.Subjects;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Backend.API.Controllers
{
    [Route("api/classroom")]
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    public class ClassroomController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ClassroomController(IMediator mediator) => _mediator = mediator;

        [HttpGet]
        [ProducesResponseType(typeof(GeneralResponseData<PaginationVm<ClassroomVm>>), (int)HttpStatusCode.OK)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<GeneralResponseData<PaginationVm<ClassroomVm>>>> GetClassroom([FromQuery] GetClassroomByParamsQuery request)
            => Ok(await _mediator.Send(request));
        [HttpPost]
        [ProducesResponseType(typeof(GeneralResponse), (int)HttpStatusCode.OK)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<GeneralResponse>> AddClassroom([FromBody] AddClassroomCommand command)
            => Ok(await _mediator.Send(command));
        [HttpPut]
        [ProducesResponseType(typeof(GeneralResponse), (int)HttpStatusCode.OK)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<GeneralResponse>> UpdateClassroom([FromBody] EditClassroomCommand command)
            => Ok(await _mediator.Send(command));
        [HttpDelete]
        [ProducesResponseType(typeof(GeneralResponse), (int)HttpStatusCode.OK)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<GeneralResponse>> DeleteClassroom([FromBody] DeleteClassroomCommand command)
            => Ok(await _mediator.Send(command));
    }
}
