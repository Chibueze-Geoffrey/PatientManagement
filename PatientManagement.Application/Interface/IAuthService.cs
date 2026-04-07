using PatientManagement.Common.Dtos.Response;
using PatientManagement.Common.Dtos.UserDtos.Request;
using PatientManagement.Common.Dtos.UserDtos.Response;

namespace PatientManagement.Application.Interface
{
    public interface IAuthService
    {
        Task<ExecutionResult<UserResponseDto>> RegisterUserAsync (RegisterUserRequestDto userDto);
    }
}
