using Microsoft.AspNetCore.Mvc;
using AttendanceSystem.DTOs;
using AttendanceSystem.Models;
using AttendanceSystem.Data;
using Microsoft.EntityFrameworkCore;

namespace AttendanceSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeacherController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TeacherController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("create-lecture")]
        public async Task<IActionResult> CreateLecture([FromBody] CreateLectureRequest request)
        {
            try
            {
                var teacher = await _context.Teachers
                    .FirstOrDefaultAsync(t => t.Name == request.DoctorName);

                if (teacher == null)
                {
                    teacher = new Teacher
                    {
                        Name = request.DoctorName,
                        Email = $"{request.DoctorName.ToLower().Replace(" ", "")}@university.edu",
                        Password = "default",
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Teachers.Add(teacher);
                    await _context.SaveChangesAsync();
                }

                var lecture = new Lecture
                {
                    TeacherId = teacher.Id,
                    Title = request.LectureName,
                    Password = request.LecturePass,
                    DurationHours = request.Hours,
                    DurationMinutes = request.Minutes,
                    Latitude = request.Lat,
                    Longitude = request.Lng,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                _context.Lectures.Add(lecture);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Lecture created successfully"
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

        [HttpGet("my-lectures/{teacherEmail}")]
        public async Task<IActionResult> GetMyLectures(string teacherEmail)
        {
            try
            {
                var lectures = await _context.Lectures
                    .Include(l => l.Teacher)
                    .Where(l => l.Teacher.Email == teacherEmail)
                    .OrderByDescending(l => l.CreatedAt)
                    .Select(l => new {
                        l.Id,
                        l.Title,
                        l.Password,
                        l.DurationHours,
                        l.DurationMinutes,
                        l.Latitude,
                        l.Longitude,
                        l.CreatedAt,
                        l.IsActive,
                        AttendanceCount = l.Attendances.Count
                    })
                    .ToListAsync();

                return Ok(new
                {
                    success = true,
                    lectures = lectures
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

        [HttpPost("end-lecture/{lectureId}")]
        public async Task<IActionResult> EndLecture(int lectureId)
        {
            try
            {
                var lecture = await _context.Lectures
                    .FirstOrDefaultAsync(l => l.Id == lectureId);

                if (lecture == null)
                {
                    return Ok(new
                    {
                        success = false,
                        error = "Lecture not found"
                    });
                }

                lecture.IsActive = false;
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Lecture ended successfully"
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

        [HttpGet("lecture-attendances/{lectureId}")]
        public async Task<IActionResult> GetLectureAttendances(int lectureId)
        {
            try
            {
                var attendances = await _context.Attendances
                    .Include(a => a.Student)
                    .Include(a => a.Lecture)
                    .Where(a => a.LectureId == lectureId)
                    .Select(a => new {
                        StudentName = a.Student.Name,
                        StudentCode = a.Student.Code,
                        Group = a.Student.Group,
                        AttendanceTime = a.AttendanceTime,
                        Distance = Math.Round(a.Distance),
                        Location = $"{a.StudentLatitude:F4}, {a.StudentLongitude:F4}"
                    })
                    .OrderByDescending(a => a.AttendanceTime)
                    .ToListAsync();

                var lecture = await _context.Lectures
                    .Include(l => l.Teacher)
                    .FirstOrDefaultAsync(l => l.Id == lectureId);

                return Ok(new
                {
                    success = true,
                    lecture = new
                    {
                        lecture?.Title,
                        DoctorName = lecture?.Teacher.Name,
                        lecture?.CreatedAt
                    },
                    attendances = attendances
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
    }
}