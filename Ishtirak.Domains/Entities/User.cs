
using Ishtirak.Domains.Entities.Base;

namespace Ishtirak.Domains.Entities
{
    public class User : BaseEntity
    {
        public User()
        {
            UserRoles = new HashSet<UserRole>();
        }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public ICollection<UserRole> UserRoles { get; set; }
    }
}
