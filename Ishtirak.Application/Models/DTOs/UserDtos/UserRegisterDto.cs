
namespace Ishtirak.Application.Models.DTOs.UserDtos
{
    public class UserRegisterDto
    {
        public long ID { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;
    }
}
