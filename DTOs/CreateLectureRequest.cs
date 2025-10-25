public class CreateLectureRequest
{
    public string DoctorName { get; set; } = string.Empty; 
    public string LectureName { get; set; } = string.Empty;
    public string LecturePass { get; set; } = string.Empty;
    public int Hours { get; set; }
    public int Minutes { get; set; }
    public double Lat { get; set; }
    public double Lng { get; set; }
}