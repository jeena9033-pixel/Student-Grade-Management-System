
using SQLite;

namespace StudentGradeManagementSystem.Models;

public class AssessmentModel
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string AssessmentName { get; set; } = "";

    public string SubjectCode { get; set; } = "";

    public string AssessmentType { get; set; } = "";

    public int Weighting { get; set; }

    public int TotalMarks { get; set; }
}
