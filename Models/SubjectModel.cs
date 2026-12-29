using SQLite;

namespace StudentGradeManagementSystem.Models;

public class SubjectModel
{
    [PrimaryKey]
    public string SubjectCode { get; set; } = "";

    public string SubjectName { get; set; } = "";

    public string Programme { get; set; } = "";

    public string Semester { get; set; } = "";

    public int CreditHours { get; set; } = 3;
}