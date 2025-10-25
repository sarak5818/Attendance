namespace AttendanceSystem.DTOs
{
    public class RegisterRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? Code { get; set; } 
        public string? Group { get; set; }
        public string UserType { get; set; } = string.Empty;
    }
}