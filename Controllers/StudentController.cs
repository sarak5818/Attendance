using Microsoft.AspNetCore.Mvc;
using AttendanceSystem.DTOs;
using AttendanceSystem.Models;
using AttendanceSystem.Data;
using Microsoft.EntityFrameworkCore;

namespace AttendanceSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("register-attendance")]
        public async Task<IActionResult> RegisterAttendance([FromBody] AttendanceRequest request)
        {
            try
            {
                var lecture = await _context.Lectures
                    .FirstOrDefaultAsync(l => l.Password == request.LecturePass && l.IsActive);

                if (lecture == null)
                {
                    return Ok(new
                    {
                        success = false,
                        error = "Lecture password is incorrect or lecture is not active"
                    });
                }

                var distance = CalculateDistance(
                    lecture.Latitude, lecture.Longitude,
                    request.Latitude, request.Longitude
                );

                const double RADIUS_METERS = 150;
                if (distance > RADIUS_METERS)
                {
                    return Ok(new
                    {
                        success = false,
                        error = $"You are too far from lecture location ({Math.Round(distance)}m)"
                    });
                }

                var student = await _context.Students
                    .FirstOrDefaultAsync(s => s.Code == request.StudentCode);

                if (student == null)
                {
                    student = new Student
                    {
                        Name = request.StudentName,
                        Email = $"{request.StudentCode}@student.university.edu",
                        Code = request.StudentCode,
                        Group = request.StudentGroup,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Students.Add(student);
                    await _context.SaveChangesAsync();
                }

                var existingAttendance = await _context.Attendances
                    .FirstOrDefaultAsync(a => a.LectureId == lecture.Id && a.StudentId == student.Id);

                if (existingAttendance != null)
                {
                    return Ok(new
                    {
                        success = false,
                        error = "You have already registered attendance for this lecture"
                    });
                }

                var attendance = new Attendance
                {
                    LectureId = lecture.Id,
                    StudentId = student.Id,
                    AttendanceTime = DateTime.UtcNow,
                    StudentLatitude = request.Latitude,
                    StudentLongitude = request.Longitude,
                    Distance = distance
                };

                _context.Attendances.Add(attendance);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Attendance registered successfully",
                    distance = Math.Round(distance)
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

        [HttpGet("my-attendances/{studentCode}")]
        public async Task<IActionResult> GetMyAttendances(string studentCode)
        {
            try
            {
                var attendances = await _context.Attendances
                    .Include(a => a.Lecture)
                    .ThenInclude(l => l.Teacher)
                    .Include(a => a.Student)
                    .Where(a => a.Student.Code == studentCode)
                    .OrderByDescending(a => a.AttendanceTime)
                    .Select(a => new {
                        LectureName = a.Lecture.Title,
                        DoctorName = a.Lecture.Teacher.Name,
                        AttendanceTime = a.AttendanceTime,
                        Distance = Math.Round(a.Distance),
                        Status = "Present"
                    })
                    .ToListAsync();

                return Ok(new
                {
                    success = true,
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

        [HttpGet("active-lectures")]
        public async Task<IActionResult> GetActiveLectures()
        {
            try
            {
                var activeLectures = await _context.Lectures
                    .Include(l => l.Teacher)
                    .Where(l => l.IsActive)
                    .Select(l => new {
                        l.Id,
                        l.Title,
                        DoctorName = l.Teacher.Name,
                        l.DurationHours,
                        l.DurationMinutes,
                        l.CreatedAt
                    })
                    .ToListAsync();

                return Ok(new
                {
                    success = true,
                    lectures = activeLectures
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

        private double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371000; 
            var dLat = (lat2 - lat1) * Math.PI / 180;
            var dLon = (lon2 - lon1) * Math.PI / 180;
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }
    }
}