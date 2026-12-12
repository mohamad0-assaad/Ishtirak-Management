
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ishtirak.Domains.Entities.Base
{
    public abstract class BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }

        [Required]
        public DateTimeOffset CreatedAt { get; set; }
            = DateTimeOffset.UtcNow;

        [Required]
        public bool IsDeleted { get; set; } = false;
    }
}
