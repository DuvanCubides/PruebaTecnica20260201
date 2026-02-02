using Backend.Application.Contracts;
using Backend.Application.Features.Home.Queries.GetUsersByParams;
using Backend.Application.Models.Identity;
using Backend.Application.Models.ViewModels;
using Backend.Application.Models.ViewModels.Common;
using Backend.Application.Models.ViewModels.Home;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Backend.API.Controllers
{
    [Route("api/home")]
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    public class HomeController : ControllerBase
    {
        private readonly IMediator _mediator;
        public HomeController(IMediator mediator) => _mediator = mediator;

        [HttpGet]
        [ProducesResponseType(typeof(GeneralResponseData<PaginationVm<DataStudendsVm>>), (int)HttpStatusCode.OK)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<GeneralResponseData<PaginationVm<DataStudendsVm>>>> GetUsersByParamsQuery([FromQuery] GetUsersByParamsQuery request)
            => Ok(await _mediator.Send(request));
    }
}
