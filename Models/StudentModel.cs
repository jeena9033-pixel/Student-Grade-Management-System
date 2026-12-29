
using SQLite;

namespace StudentGradeManagementSystem.Models;

public class StudentModel
{
    [PrimaryKey]
    public string StudentId { get; set; } = "";

    public string FullName { get; set; } = "";

    public string Email { get; set; } = "";

    public string Programme { get; set; } = "";

    public string Semester { get; set; } = "";
}
