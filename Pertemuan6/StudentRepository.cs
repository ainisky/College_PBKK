using Microsoft.Data.SqlClient;
using StudentRegistrationApp.Models;

namespace StudentRegistrationApp.Repositories;

/// <summary>
/// Lapisan Repository yang mengakses SQL Server menggunakan ADO.NET
/// (SqlConnection, SqlCommand, dan SqlDataReader) serta memetakan hasilnya
/// menjadi objek Student.
/// </summary>
public class StudentRepository
{
    private readonly string _connectionString;

    public StudentRepository() : this(DatabaseConfig.GetConnectionString())
    {
    }

    public StudentRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public string ConnectionString => _connectionString;

    /// <summary>
    /// Mengambil seluruh data mahasiswa beserta informasi program studinya
    /// menggunakan SqlConnection, SqlCommand, dan SqlDataReader.
    /// </summary>
    public async Task<List<Student>> GetAllStudentsAsync()
    {
        var students = new List<Student>();

        const string sql = @"
            SELECT
                s.StudentId,
                s.StudentNumber,
                s.FullName,
                s.Email,
                s.EnrollmentYear,
                s.ProgramId,
                p.ProgramCode,
                p.ProgramName,
                p.Faculty,
                s.RegisteredAt
            FROM dbo.Students AS s
            INNER JOIN dbo.Programs AS p
                ON s.ProgramId = p.ProgramId
            ORDER BY s.StudentNumber ASC;";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);

        await connection.OpenAsync();
        await using SqlDataReader reader = await command.ExecuteReaderAsync();

        int ordStudentId = reader.GetOrdinal("StudentId");
        int ordStudentNumber = reader.GetOrdinal("StudentNumber");
        int ordFullName = reader.GetOrdinal("FullName");
        int ordEmail = reader.GetOrdinal("Email");
        int ordEnrollmentYear = reader.GetOrdinal("EnrollmentYear");
        int ordProgramId = reader.GetOrdinal("ProgramId");
        int ordProgramCode = reader.GetOrdinal("ProgramCode");
        int ordProgramName = reader.GetOrdinal("ProgramName");
        int ordFaculty = reader.GetOrdinal("Faculty");
        int ordRegisteredAt = reader.GetOrdinal("RegisteredAt");

        while (await reader.ReadAsync())
        {
            var student = new Student
            {
                StudentId = reader.GetInt32(ordStudentId),
                StudentNumber = reader.GetString(ordStudentNumber),
                FullName = reader.GetString(ordFullName),
                Email = reader.GetString(ordEmail),
                EnrollmentYear = reader.GetInt32(ordEnrollmentYear),
                ProgramId = reader.GetInt32(ordProgramId),
                ProgramCode = reader.GetString(ordProgramCode),
                ProgramName = reader.GetString(ordProgramName),
                Faculty = reader.GetString(ordFaculty),
                RegisteredAt = reader.GetDateTime(ordRegisteredAt)
            };

            students.Add(student);
        }

        return students;
    }

    /// <summary>
    /// Menghitung total mahasiswa langsung dari database dengan ExecuteScalarAsync.
    /// </summary>
    public async Task<int> GetTotalStudentsCountAsync()
    {
        const string sql = "SELECT COUNT(*) FROM dbo.Students;";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);

        await connection.OpenAsync();
        object? result = await command.ExecuteScalarAsync();
        return result is int count ? count : Convert.ToInt32(result);
    }
}
