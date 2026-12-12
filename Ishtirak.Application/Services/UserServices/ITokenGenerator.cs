
using Ishtirak.Application.Models;
using Ishtirak.Domains.Entities;

namespace Ishtirak.Application.Services.UserServices
{
    public interface ITokenGenerator
    {
        TokenGeneratorModel GenerateToken(User user);
    }
}
