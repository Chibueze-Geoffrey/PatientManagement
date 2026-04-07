using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PatientManagement.Application.Interface;
using PatientManagement.Application.Services;
using PatientManagement.Common.Dtos.PatientDtos.Response;
using PatientManagement.Common.Dtos.PatientDtos;
using PatientManagement.Common.Dtos.Response;
using PatientManagement.Common.Dtos.UserDtos.Response;
using PatientManagement.Common.Dtos.UserDtos.Request;

namespace PatientManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : BaseController
    {
        private readonly IAuthService _authService;
        private readonly ILogService _LogService;

        public AuthController(IAuthService authService, ILogService LogService)
        {
            _authService = authService;
            _LogService = LogService;
        }

        [ProducesResponseType(typeof(ExecutionResult<UserResponseDto>), 200)]
        [HttpPost("RegisterUser")]
        public async Task<IActionResult> RegisterUserAsync([FromBody] RegisterUserRequestDto userDto)
        {
            string MethodName = "RegisterUser";
            var startTime = DateTime.Now;
            IActionResult result = CustomResponse(await _authService.RegisterUserAsync(userDto).ConfigureAwait(false));
            _LogService.LogTypeResponse(userDto, result, MethodName, _LogService.ReturnTimeSpent(startTime));
            return result;
        }

    }
}
