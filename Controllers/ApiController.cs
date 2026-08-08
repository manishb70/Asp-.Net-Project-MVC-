using Microsoft.AspNetCore.Mvc;
using crud_task.Models;
using crud_task.Models.Entities;
using Microsoft.EntityFrameworkCore;
using crud_task.data;


namespace crud_task.Controllers
{

    [ApiController]
    [Route("api")]
    public class ApiController : ControllerBase
    {

        private readonly ApplicationDbContext DbContext;



        public ApiController(ApplicationDbContext dbContext)
        {
            this.DbContext = dbContext;
        }


        [HttpGet("Api")]
        public IActionResult Index()
        {
            return Ok("Api is working");
        }


        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
           
            var userId = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new
                {
                    message = "Please login first."
                });
            }

            var student = await DbContext.Students
                .Where(s => s.id == Guid.Parse(userId))
                .Select(s => new
                {
                    s.id,
                    s.FullName,
                    s.Email,
                    s.Phone,
                    s.Gender,
                    s.Course,
                    s.DOB,
                    s.Address,
                    s.IsActive,
                    s.CreatedAt
                })
                .FirstOrDefaultAsync();

            if (student == null)
            {
                return NotFound(new
                {
                    message = "Student not found."
                });
            }

            return Ok(student);
        }



        [HttpGet("student/{id}")]
        public async Task<IActionResult> student(Guid id)
        {


            var studentResult = await DbContext.Students.Select(s => new StudentAddResponse
            {
                id = s.id,
                FullName = s.FullName,
                Phone = s.Phone,
                Gender = s.Gender,
                Course = s.Course,
                Email = s.Email,
                DOB = s.DOB,
                Address = s.Address,
                IsActive = s.IsActive,
                CreatedAt = s.CreatedAt



            }).Where(s => s.id == id).FirstOrDefaultAsync();

            if (studentResult == null)
            {
                return NotFound();
            }


            return Ok(studentResult);




        }


        [HttpPost("login")]
        public async Task<IActionResult> login(LoginViewModel viewModel)
        {
            var student = await DbContext.Students
       .FirstOrDefaultAsync(s => s.Email == viewModel.Email);

            if (student == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid Email or Password",
                    viewModel.Email
                });

            }
            bool verify = BCrypt.Net.BCrypt.Verify(
    viewModel.Password,
    student.Password
);

            if (!verify)
            {
                return Unauthorized(new
                {
                    message = "Invalid Email or Password"
                });
            }


            if (student.IsActive == false)
            {
                return Unauthorized(new
                {
                    message = "User is not active. Please contact the administrator."
                });
            }
            else
            {


                HttpContext.Session.SetString("UserId", student.id.ToString());
                HttpContext.Session.SetString("UserName", student.FullName);
                HttpContext.Session.SetString("Email", student.Email);



                return Ok(new
                {
                    success = true,
                    message = "Login Successful",
                    userId = HttpContext.Session.GetString("UserId"),
                    data = new StudentAddResponse
                    {
                        id = student.id,
                        FullName = student.FullName,
                        Phone = student.Phone,
                        Gender = student.Gender,
                        Course = student.Course,
                        DOB = student.DOB,
                        Address = student.Address,
                        IsActive = student.IsActive,
                        CreatedAt = student.CreatedAt
                    }
                });
            }


        }






        [HttpGet("Students")]
        public async Task<IActionResult> Students()
        {

            var data = await DbContext.Students.Select(s => new StudentAddResponse
            {
                id = s.id,
                FullName = s.FullName,
                Phone = s.Phone,
                Gender = s.Gender,
                Course = s.Course,
                Email = s.Email,
                DOB = s.DOB,
                Address = s.Address,
                IsActive = s.IsActive,
                CreatedAt = s.CreatedAt

            }).ToListAsync();



            return Ok(data);

        }


        [HttpPost("Student")]
        public async Task<IActionResult> Student(AddStudentViewModel viewModel)
        {


            if (await DbContext.Students.AnyAsync(s => s.Email == viewModel.Email))
            {


                return BadRequest("Email is ALready Exist ");


            }


            if (await DbContext.Students.AnyAsync(s => s.Phone == viewModel.Phone))
            {


                return BadRequest("Phone is ALready Exist ");


            }





            var student = new Student
            {
                FullName = viewModel.FullName,
                Email = viewModel.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(viewModel.Password),
                Phone = viewModel.Phone,
                Gender = viewModel.Gender,
                Course = viewModel.Course,
                DOB = viewModel.DOB,
                Address = viewModel.Address,
                IsActive = true

            };



            await DbContext.Students.AddAsync(student);
            await DbContext.SaveChangesAsync();


            return Ok(new StudentAddResponse
            {
                id = student.id,
                FullName = student.FullName,
                Phone = student.Phone,
                Gender = student.Gender,
                Email = student.Email,
                Course = student.Course,
                DOB = student.DOB,
                Address = student.Address,
                IsActive = student.IsActive,
                CreatedAt = student.CreatedAt
            });

        }





        [HttpGet("profile/edit")]
        public async Task<IActionResult> EditProfile()
        {
            var userId = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new
                {
                    message = "Please login first."
                });
            }

            var student = await DbContext.Students
                .Where(s => s.id == Guid.Parse(userId))
                .Select(s => new
                {
                    s.FullName,
                    s.Email,
                    s.Phone,
                    s.Gender,
                    s.Course,
                    s.DOB,
                    s.Address
                })
                .FirstOrDefaultAsync();

            if (student == null)
            {
                return NotFound(new
                {
                    message = "Student not found."
                });
            }

            return Ok(student);
        }


        [HttpPut("student/{id}")]
        public async Task<IActionResult> UpdateStudent(Guid id, [FromBody] AddStudentViewModel viewModel)
        {
            var student = await DbContext.Students.FindAsync(id);

            if (student == null)
            {
                return NotFound(new
                {
                    message = "Student not found."
                });
            }

            // Check if email already exists for another student
            if (await DbContext.Students.AnyAsync(s =>
                s.Email == viewModel.Email && s.id != id))
            {
                return BadRequest(new
                {
                    message = "Email already exists."
                });
            }

            // Check if phone already exists for another student
            if (await DbContext.Students.AnyAsync(s =>
                s.Phone == viewModel.Phone && s.id != id))
            {
                return BadRequest(new
                {
                    message = "Phone number already exists."
                });
            }

            // Update student
            student.FullName = viewModel.FullName;
            student.Email = viewModel.Email;
            student.Phone = viewModel.Phone;
            student.Gender = viewModel.Gender;
            student.Course = viewModel.Course;
            student.DOB = viewModel.DOB;
            student.Address = viewModel.Address;
            student.IsActive = viewModel.IsActive;
            // Update password only if provided
            if (!string.IsNullOrWhiteSpace(viewModel.Password))
            {
                student.Password = viewModel.Password;
            }

            await DbContext.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Student updated successfully."
            });
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] AddStudentViewModel viewModel)
        {
            var userId = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new
                {
                    message = "Please login first."
                });
            }

            var student = await DbContext.Students.FindAsync(Guid.Parse(userId));

            if (student == null)
            {
                return NotFound(new
                {
                    message = "Student not found."
                });
            }

            // Check duplicate email
            var emailExists = await DbContext.Students.AnyAsync(s =>
                s.Email == viewModel.Email &&
                s.id != student.id);

            if (emailExists)
            {
                return BadRequest(new
                {
                    message = "Email already exists."
                });
            }

            // Check duplicate phone
            var phoneExists = await DbContext.Students.AnyAsync(s =>
                s.Phone == viewModel.Phone &&
                s.id != student.id);

            if (phoneExists)
            {
                return BadRequest(new
                {
                    message = "Phone already exists."
                });
            }

         
            student.FullName = viewModel.FullName;
            student.Email = viewModel.Email;
            student.Phone = viewModel.Phone;
            student.Gender = viewModel.Gender;
            student.Course = viewModel.Course;
            student.DOB = viewModel.DOB;
            student.Address = viewModel.Address;



            
            if (!string.IsNullOrWhiteSpace(viewModel.Password))
            {
                student.Password = viewModel.Password;
            }

            await DbContext.SaveChangesAsync();

           
            HttpContext.Session.SetString("UserName", student.FullName);
            HttpContext.Session.SetString("Email", student.Email);

            return Ok(new
            {
                message = "Profile updated successfully."
            });
        }



        [HttpDelete("student/{id}")]
        public async Task<IActionResult> Student(Guid id)
        {





            var student = await DbContext.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            DbContext.Students.Remove(student);
            await DbContext.SaveChangesAsync();
            return NoContent();
        }



        [HttpPost("admin/login")]
        public async Task<IActionResult> AdminLogin([FromBody] AdminLoginViewModel viewModel)
        {
            var admin = await DbContext.Admins.FirstOrDefaultAsync(a =>
                a.Username == viewModel.Username &&
                a.Password == viewModel.Password);

            if (admin == null)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Invalid Username or Password"
                });
            }

            if (!admin.IsActive)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Admin account is inactive."
                });
            }

            
            HttpContext.Session.SetString("AdminId", admin.Id.ToString());
            HttpContext.Session.SetString("AdminName", admin.FullName);
            HttpContext.Session.SetString("AdminUsername", admin.Username);

            return Ok(new
            {
                success = true,
                message = "Admin Login Successful",
                data = new
                {
                    admin.Id,
                    admin.FullName,
                    admin.Username,
                    admin.Email
                }
            });
        }







    }


}
