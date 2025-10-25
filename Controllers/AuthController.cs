using Microsoft.AspNetCore.Mvc;
using AttendanceSystem.DTOs;
using AttendanceSystem.Models;
using AttendanceSystem.Data;
using AttendanceSystem.Services;
using Microsoft.EntityFrameworkCore;

namespace AttendanceSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            try
            {
                if (request.UserType == "teacher")
                {
                    var existingTeacher = await _context.Teachers
                        .FirstOrDefaultAsync(t => t.Email == request.Email);

                    if (existingTeacher != null)
                    {
                        return Ok(new
                        {
                            success = false,
                            error = "Teacher with this email already exists"
                        });
                    }

                    var teacher = new Teacher
                    {
                        Name = request.Name,
                        Email = request.Email,
                        Password = PasswordService.HashPassword(request.Password),
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.Teachers.Add(teacher);
                    await _context.SaveChangesAsync();

                    return Ok(new
                    {
                        success = true,
                        message = "Teacher registered successfully",
                        user = new
                        {
                            Id = teacher.Id,
                            Name = teacher.Name,
                            Email = teacher.Email,
                            UserType = "teacher"
                        }
                    });
                }
                else if (request.UserType == "student")
                {
                    var existingStudent = await _context.Students
                        .FirstOrDefaultAsync(s => s.Code == request.Code);

                    if (existingStudent != null)
                    {
                        return Ok(new
                        {
                            success = false,
                            error = "Student with this code already exists"
                        });
                    }

                    var student = new Student
                    {
                        Name = request.Name,
                        Email = request.Email,
                        Code = request.Code!,
                        Group = request.Group!,
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.Students.Add(student);
                    await _context.SaveChangesAsync();

                    return Ok(new
                    {
                        success = true,
                        message = "Student registered successfully",
                        user = new
                        {
                            Id = student.Id,
                            Name = student.Name,
                            Email = student.Email,
                            Code = student.Code,
                            Group = student.Group,
                            UserType = "student"
                        }
                    });
                }
                else
                {
                    return Ok(new
                    {
                        success = false,
                        error = "Invalid user type. Must be 'teacher' or 'student'"
                    });
                }
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                if (request.UserType == "teacher")
                {
                    var teacher = await _context.Teachers
                        .FirstOrDefaultAsync(t => t.Email == request.Email);

                    if (teacher == null)
                    {
                        return Ok(new
                        {
                            success = false,
                            error = "Teacher not found with this email"
                        });
                    }

                    if (!PasswordService.VerifyPassword(request.Password, teacher.Password))
                    {
                        return Ok(new
                        {
                            success = false,
                            error = "Invalid password"
                        });
                    }

                    return Ok(new
                    {
                        success = true,
                        message = "Teacher login successful",
                        user = new
                        {
                            Id = teacher.Id,
                            Name = teacher.Name,
                            Email = teacher.Email,
                            UserType = "teacher"
                        }
                    });
                }
                else if (request.UserType == "student")
                {
                    const string STUDENT_GLOBAL_PASSWORD = "student123"; 

                    if (request.Password != STUDENT_GLOBAL_PASSWORD)
                    {
                        return Ok(new
                        {
                            success = false,
                            error = "Invalid password"
                        });
                    }

                    var student = await _context.Students
                        .FirstOrDefaultAsync(s => s.Code == request.Code);

                    if (student == null)
                    {
                        return Ok(new
                        {
                            success = false,
                            error = "Student code not found"
                        });
                    }

                    return Ok(new
                    {
                        success = true,
                        message = "Student login successful",
                        user = new
                        {
                            Id = student.Id,
                            Name = student.Name,
                            Email = student.Email,
                            Code = student.Code,
                            Group = student.Group,
                            UserType = "student"
                        }
                    });
                }
                else
                {
                    return Ok(new
                    {
                        success = false,
                        error = "Invalid user type. Must be 'teacher' or 'student'"
                    });
                }
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }

        [HttpGet("check-email/{email}")]
        public async Task<IActionResult> CheckEmailExists(string email)
        {
            try
            {
                var teacherExists = await _context.Teachers.AnyAsync(t => t.Email == email);
                var studentExists = await _context.Students.AnyAsync(s => s.Email == email);

                return Ok(new
                {
                    exists = teacherExists || studentExists,
                    message = teacherExists || studentExists ? "Email already exists" : "Email available"
                });
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }

        [HttpGet("check-code/{code}")]
        public async Task<IActionResult> CheckCodeExists(string code)
        {
            try
            {
                var studentExists = await _context.Students.AnyAsync(s => s.Code == code);

                return Ok(new
                {
                    exists = studentExists,
                    message = studentExists ? "Student code already exists" : "Code available"
                });
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }

        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            try
            {
                if (request.UserType == "teacher")
                {
                    var teacher = await _context.Teachers
                        .FirstOrDefaultAsync(t => t.Email == request.Email);

                    if (teacher == null)
                    {
                        return Ok(new
                        {
                            success = false,
                            error = "Teacher not found"
                        });
                    }

                    if (!PasswordService.VerifyPassword(request.OldPassword, teacher.Password))
                    {
                        return Ok(new
                        {
                            success = false,
                            error = "Current password is incorrect"
                        });
                    }

                    teacher.Password = PasswordService.HashPassword(request.NewPassword);
                    await _context.SaveChangesAsync();

                    return Ok(new
                    {
                        success = true,
                        message = "Password changed successfully"
                    });
                }
                else
                {
                    return Ok(new
                    {
                        success = false,
                        error = "Password change is only available for teachers"
                    });
                }
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }
    }
}