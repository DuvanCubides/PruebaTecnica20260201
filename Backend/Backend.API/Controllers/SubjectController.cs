using Backend.Application.Features.Home.Queries.GetUsersByParams;
using Backend.Application.Features.Subjects.Commands.AddSubject;
using Backend.Application.Features.Subjects.Commands.DeleteSubject;
using Backend.Application.Features.Subjects.Commands.EditSubject;
using Backend.Application.Features.Subjects.Queries.GetSubjectsByParams;
using Backend.Application.Features.Teachers.Commands.AddTeacher;
using Backend.Application.Features.Teachers.Commands.DeleteTeacher;
using Backend.Application.Features.Teachers.Commands.EditTeacher;
using Backend.Application.Models.ViewModels;
using Backend.Application.Models.ViewModels.Common;
using Backend.Application.Models.ViewModels.Home;
using Backend.Application.Models.ViewModels.Subjects;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Backend.API.Controllers
{
    [Route("api/subject")]
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    public class SubjectController : ControllerBase
    {
        private readonly IMediator _mediator;
        public SubjectController(IMediator mediator) => _mediator = mediator;

        [HttpGet]
        [ProducesResponseType(typeof(GeneralResponseData<PaginationVm<SubjectVm>>), (int)HttpStatusCode.OK)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<GeneralResponseData<PaginationVm<SubjectVm>>>> GetSubjects([FromQuery] GetSubjectsByParamsQuery request)
            => Ok(await _mediator.Send(request));
        [HttpPost]
        [ProducesResponseType(typeof(GeneralResponse), (int)HttpStatusCode.OK)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<GeneralResponse>> CreateSubject([FromBody] AddSubjectCommand command)
            => Ok(await _mediator.Send(command));
        [HttpPut]
        [ProducesResponseType(typeof(GeneralResponse), (int)HttpStatusCode.OK)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<GeneralResponse>> UpdateSubject([FromBody] EditSubjectCommand command)
            => Ok(await _mediator.Send(command));
        [HttpDelete]
        [ProducesResponseType(typeof(GeneralResponse), (int)HttpStatusCode.OK)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<GeneralResponse>> DeleteSubject([FromBody] DeleteSubjectCommand command)
            => Ok(await _mediator.Send(command));
    }
}
