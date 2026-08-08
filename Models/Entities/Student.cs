using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace crud_task.Models.Entities
{

    [Index(nameof(Email), IsUnique = true)]
    [Index(nameof(Phone), IsUnique = true)]
    public class Student
    {


        public Guid id { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; }

        [Required]
        [MaxLength(255)] // Store the password hash
        public string Password { get; set; }

        [MaxLength(15)]

        public string Phone { get; set; }

        [MaxLength(10)]
        public string Gender { get; set; }

        [MaxLength(100)]
        public string Course { get; set; }

        public DateTime DOB { get; set; }

        [MaxLength(250)]
        public string Address { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

    }
}
