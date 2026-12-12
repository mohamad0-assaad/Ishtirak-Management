
namespace Ishtirak.Application.Models
{
    public class TokenGeneratorModel
    {
        public string Token { get; set; } = string.Empty;

        public DateTime Expiration { get; set; }
    }
}

