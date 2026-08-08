using System.ComponentModel.DataAnnotations;

namespace crud_task.Models
{
    public class StudentAddResponse
    {

        public Guid id { get; set; }
        public string FullName { get; set; }


        public string Email { get; set; }


        public string Phone { get; set; }



        public string Gender { get; set; }


        public string Course { get; set; }

        public DateTime DOB { get; set; }


        public string Address { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
