namespace AttendanceSystem.Models
{
    public class Attendance
    {
        public int Id { get; set; }
        public DateTime AttendanceTime { get; set; } = DateTime.UtcNow;
        public double StudentLatitude { get; set; }
        public double StudentLongitude { get; set; }
        public double Distance { get; set; }

        public int LectureId { get; set; }
        public Lecture Lecture { get; set; } = null!;

        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;
    }
}