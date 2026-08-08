using System.ComponentModel.DataAnnotations;

namespace crud_task.Models
{
    public class AddAdminViewModel
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}