using Microsoft.AspNetCore.Mvc;
using AttendanceSystem.Models;
using AttendanceSystem.Data;
using Microsoft.EntityFrameworkCore;

namespace AttendanceSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendanceController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AttendanceController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("current-attendances")]
        public async Task<IActionResult> GetCurrentAttendances()
        {
            try
            {
                var currentLecture = await _context.Lectures
                    .Include(l => l.Teacher)
                    .Where(l => l.IsActive)
                    .OrderByDescending(l => l.CreatedAt)
                    .FirstOrDefaultAsync();

                if (currentLecture == null)
                {
                    return Ok(new
                    {
                        success = false,
                        error = "No active lecture found"
                    });
                }

                var attendances = await _context.Attendances
                    .Include(a => a.Student)
                    .Where(a => a.LectureId == currentLecture.Id)
                    .Select(a => new {
                        StudentName = a.Student.Name,
                        StudentCode = a.Student.Code,
                        Group = a.Student.Group,
                        AttendanceTime = a.AttendanceTime,
                        Distance = Math.Round(a.Distance)
                    })
                    .OrderBy(a => a.AttendanceTime)
                    .ToListAsync();

                return Ok(new
                {
                    success = true,
                    lecture = new
                    {
                        currentLecture.Title,
                        DoctorName = currentLecture.Teacher.Name,
                        currentLecture.DurationHours,
                        currentLecture.DurationMinutes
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

        [HttpGet("all-attendances")]
        public async Task<IActionResult> GetAllAttendances()
        {
            try
            {
                var attendances = await _context.Attendances
                    .Include(a => a.Student)
                    .Include(a => a.Lecture)
                    .ThenInclude(l => l.Teacher)
                    .OrderByDescending(a => a.AttendanceTime)
                    .Select(a => new {
                        StudentName = a.Student.Name,
                        StudentCode = a.Student.Code,
                        Group = a.Student.Group,
                        LectureName = a.Lecture.Title,
                        DoctorName = a.Lecture.Teacher.Name,
                        AttendanceTime = a.AttendanceTime,
                        Distance = Math.Round(a.Distance)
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

        [HttpGet("stats")]
        public async Task<IActionResult> GetAttendanceStats()
        {
            try
            {
                var totalStudents = await _context.Students.CountAsync();
                var totalTeachers = await _context.Teachers.CountAsync();
                var totalLectures = await _context.Lectures.CountAsync();
                var totalAttendances = await _context.Attendances.CountAsync();
                var activeLectures = await _context.Lectures.CountAsync(l => l.IsActive);

                return Ok(new
                {
                    success = true,
                    stats = new
                    {
                        TotalStudents = totalStudents,
                        TotalTeachers = totalTeachers,
                        TotalLectures = totalLectures,
                        TotalAttendances = totalAttendances,
                        ActiveLectures = activeLectures
                    }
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