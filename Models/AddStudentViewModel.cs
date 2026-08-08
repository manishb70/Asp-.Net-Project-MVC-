using System.ComponentModel.DataAnnotations;

namespace crud_task.Models
{
    public class AddStudentViewModel
    {
        public string FullName { get; set; }

    
        public string Email { get; set; }

    
        public string Password { get; set; }

      
        public string Phone { get; set; }

      
        public string Gender { get; set; }

     
        public string Course { get; set; }

        public DateTime DOB { get; set; }

  
        public string Address { get; set; }

        public bool IsActive { get; set; }

    }
}
