namespace StudentRegistrationApp.Models;

/// <summary>
/// Merepresentasikan entitas mahasiswa hasil pemetaan dari tabel dbo.Students
/// yang di-JOIN dengan tabel dbo.Programs melalui ADO.NET.
/// </summary>
public class Student
{
    public int StudentId { get; set; }
    public string StudentNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int EnrollmentYear { get; set; }
    public int ProgramId { get; set; }
    public string ProgramCode { get; set; } = string.Empty;
    public string ProgramName { get; set; } = string.Empty;
    public string Faculty { get; set; } = string.Empty;
    public DateTime RegisteredAt { get; set; }
}
