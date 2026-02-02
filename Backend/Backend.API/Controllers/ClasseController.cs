using Backend.Application.Features.Class.Commands.AddClass;
using Backend.Application.Features.Class.Commands.DeleteClass;
using Backend.Application.Features.Class.Commands.EditClass;
using Backend.Application.Features.Class.Queries.GetClassByParams;
using Backend.Application.Features.Classsrooms.Commands.AddClassroom;
using Backend.Application.Features.Classsrooms.Commands.DeleteClassroom;
using Backend.Application.Features.Classsrooms.Commands.EditClassroom;
using Backend.Application.Features.Classsrooms.Queries.GetClassroomByParams;
using Backend.Application.Models.ViewModels;
using Backend.Application.Models.ViewModels.Classes;
using Backend.Application.Models.ViewModels.Classrooms;
using Backend.Application.Models.ViewModels.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Backend.API.Controllers
{
    [Route("api/class")]
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    public class ClasseController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ClasseController(IMediator mediator) => _mediator = mediator;

        [HttpGet]
        [ProducesResponseType(typeof(GeneralResponseData<PaginationVm<ClasseVm>>), (int)HttpStatusCode.OK)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<GeneralResponseData<PaginationVm<ClasseVm>>>> GetClasse([FromQuery] GetClassByParamsQuery request)
            => Ok(await _mediator.Send(request));
        [HttpPost]
        [ProducesResponseType(typeof(GeneralResponse), (int)HttpStatusCode.OK)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<GeneralResponse>> AddClasse([FromBody] AddClassCommand command)
            => Ok(await _mediator.Send(command));
        [HttpPut]
        [ProducesResponseType(typeof(GeneralResponse), (int)HttpStatusCode.OK)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<GeneralResponse>> UpdateClasse([FromBody] EditClassCommand command)
            => Ok(await _mediator.Send(command));
        [HttpDelete]
        [ProducesResponseType(typeof(GeneralResponse), (int)HttpStatusCode.OK)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<GeneralResponse>> DeleteClasse([FromBody] DeleteClassCommand command)
            => Ok(await _mediator.Send(command));
    }
}
