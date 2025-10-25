namespace AttendanceSystem.Models
{
    public class Lecture
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public int DurationHours { get; set; }
        public int DurationMinutes { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;

        public int TeacherId { get; set; }
        public Teacher Teacher { get; set; } = null!;

        public List<Attendance> Attendances { get; set; } = new List<Attendance>();
    }
}