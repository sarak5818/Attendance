public class AttendanceRequest
{
    public string StudentName { get; set; } = string.Empty;
    public string StudentCode { get; set; } = string.Empty;
    public string LecturePass { get; set; } = string.Empty;
    public string StudentGroup { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}