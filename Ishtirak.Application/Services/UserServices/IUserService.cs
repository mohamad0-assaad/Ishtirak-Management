
using Ishtirak.Application.Models.DTOs.UserDtos;
using Ishtirak.Application.Models.InputModels.UserInputModels;

namespace Ishtirak.Application.Services.UserServices
{
    public interface IUserService
    {
        Task<UserLoginDto?> Login(
            UserLoginInputModel userLoginInputModel,
            CancellationToken cancellationToken);


        Task<UserRegisterDto> Register(
            UserRegisterInputModel model,
            CancellationToken cancellationToken);

    }
}
