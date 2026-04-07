using AutoMapper;
using Microsoft.Extensions.Logging;
using PatientManagement.Application.Interface;
using PatientManagement.Common.Dtos.PatientDtos.Response;
using PatientManagement.Common.Dtos.PatientDtos;
using PatientManagement.Common.Dtos.Response;
using PatientManagement.Common.Dtos.UserDtos.Request;
using PatientManagement.Common.Dtos.UserDtos.Response;
using PatientManagement.Domain.Models;
using PatientManagement.Infrastructure.Interface;
using System.ComponentModel.DataAnnotations;

namespace PatientManagement.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<AuthService> _logger;

        public AuthService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<AuthService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<ExecutionResult<UserResponseDto>> RegisterUserAsync(RegisterUserRequestDto userDto)
        {
            try
            {
                var userExists = await _unitOfWork.UserRepository
                    .GetAllAsync();
                if (userExists != null)
                {
                   return ExecutionResult<UserResponseDto>
                   .Failed("Email already exists", ResponseCode.ValidationError);
                }

                var user = _mapper.Map<User>(userDto); 
                //user.PasswordHash = HashPassword(userDto.Password);
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(userDto.Password);
                user.Status = "Active";
                user.Role = userDto.Role;
    
                await _unitOfWork.UserRepository.AddAsync(user);
                await _unitOfWork.CommitAsync();

                _logger.LogInformation($"User created successfully with ID: {user.Id}");
                return ExecutionResult<UserResponseDto>.Success(_mapper.Map<UserResponseDto>(user), "User registered successfully.");
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning($"Validation error: {ex.Message}");
                return ExecutionResult<UserResponseDto>.Failed(ex.Message, ResponseCode.ValidationError);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating User: {ex.Message}");
                return ExecutionResult<UserResponseDto>.Failed("An error occurred while registering a user.");
            }
        }
    }
}
    

