namespace StudentRegistrationApp.Models;

/// <summary>
/// Merepresentasikan satu baris pada tabel dbo.Programs di SQL Server.
/// </summary>
public class ProgramStudy
{
    public int ProgramId { get; set; }
    public string ProgramCode { get; set; } = string.Empty;
    public string ProgramName { get; set; } = string.Empty;
    public string Faculty { get; set; } = string.Empty;
}
