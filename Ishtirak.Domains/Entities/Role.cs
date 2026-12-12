
using Ishtirak.Domains.Entities.Base;

namespace Ishtirak.Domains.Entities
{
    public class Role : BaseEntity
    {
        public Role()
        {
            UserRoles = new HashSet<UserRole>();
        }

        public string Name { get; set; } = string.Empty;

        public ICollection<UserRole> UserRoles { get; set; }
    }
}
