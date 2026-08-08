using System.ComponentModel.DataAnnotations;

namespace crud_task.Models.Entities
{
    namespace crud_task.Models.Entities
    {
        public class Admin
        {
            [Key]
            public Guid Id { get; set; } = Guid.NewGuid();

            [Required]
            public string FullName { get; set; }

            [Required]
            public string Username { get; set; }

            [Required]
            public string Email { get; set; }

            [Required]
            public string Password { get; set; }

            public bool IsActive { get; set; } = true;

            public DateTime CreatedAt { get; set; } = DateTime.Now;
        }
    }
}
