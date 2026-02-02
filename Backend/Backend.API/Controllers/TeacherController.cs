using Backend.Application.Features.Home.Queries.GetUsersByParams;
using Backend.Application.Features.Teachers.Commands.AddTeacher;
using Backend.Application.Features.Teachers.Commands.DeleteTeacher;
using Backend.Application.Features.Teachers.Commands.EditTeacher;
using Backend.Application.Features.Teachers.Queries.GetTeacherByParams;
using Backend.Application.Models.ViewModels;
using Backend.Application.Models.ViewModels.Common;
using Backend.Application.Models.ViewModels.Home;
using Backend.Application.Models.ViewModels.Teachers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Backend.API.Controllers
{
    [Route("api/teacher")]
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    public class TeacherController : ControllerBase
    {
        private readonly IMediator _mediator;
        public TeacherController(IMediator mediator) => _mediator = mediator;

        [HttpGet]
        [ProducesResponseType(typeof(GeneralResponseData<PaginationVm<TeacherVm>>), (int)HttpStatusCode.OK)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<GeneralResponseData<PaginationVm<TeacherVm>>>> GetTeachers([FromQuery] GetTeacherByParamsQuery request)
            => Ok(await _mediator.Send(request));
        [HttpPost]
        [ProducesResponseType(typeof(GeneralResponse), (int)HttpStatusCode.OK)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<GeneralResponse>> CreateTeacher([FromBody] AddTeacherCommand command)
            => Ok(await _mediator.Send(command));
        [HttpPut]
        [ProducesResponseType(typeof(GeneralResponse), (int)HttpStatusCode.OK)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<GeneralResponse>> UpdateTeacher([FromBody] EditTeacherCommand command)
            => Ok(await _mediator.Send(command));
        [HttpDelete]
        [ProducesResponseType(typeof(GeneralResponse), (int)HttpStatusCode.OK)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<GeneralResponse>> DeleteTeacher([FromBody] DeleteTeacherCommand command)
            => Ok(await _mediator.Send(command));
    }
}
