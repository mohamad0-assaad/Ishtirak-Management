
namespace Ishtirak.Application.Configurations
{
    public class JWTConfigurations
    {
        public string TokenIssuer { get; set; } = string.Empty;

        public string TokenAudience { get; set; } = string.Empty;

        public string TokenSecret { get; set; } = string.Empty;

        public int DurationInDays { get; set; }
    }
}
