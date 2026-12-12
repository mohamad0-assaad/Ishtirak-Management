
namespace Ishtirak.Application.Models.DTOs.UserDtos
{
    public class UserLoginDto
    {
        public long ID { get; init; }

        public string Name { get; init; } = string.Empty;

        public string Email { get; init; } = string.Empty;

        public TokenGeneratorModel TokenData { get; init; }
            = new TokenGeneratorModel();
    }
}
