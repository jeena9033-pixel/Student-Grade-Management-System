
using SQLite;
using StudentGradeManagementSystem.Models;

namespace StudentGradeManagementSystem.Services;

public class StudentDatabaseService
{
    private readonly SQLiteAsyncConnection _database;

    public StudentDatabaseService()
    {
        string databasePath = Path.Combine(
            FileSystem.AppDataDirectory,
            "StudentGradeManagement.db3"
        );

        _database = new SQLiteAsyncConnection(databasePath);
    }

    public async Task InitializeAsync()
    {
        await _database.CreateTableAsync<StudentModel>();
        await _database.CreateTableAsync<SubjectModel>();
        await _database.CreateTableAsync<AssessmentModel>();
        await _database.CreateTableAsync<UserModel>();
    }

    // STUDENT OPERATIONS

    public async Task<List<StudentModel>> GetStudentsAsync()
    {
        await InitializeAsync();
        return await _database.Table<StudentModel>().ToListAsync();
    }

    public async Task<StudentModel?> GetStudentAsync(string id)
    {
        await InitializeAsync();

        return await _database.Table<StudentModel>()
            .Where(s => s.StudentId == id)
            .FirstOrDefaultAsync();
    }

    public async Task<int> SaveStudentAsync(StudentModel student)
    {
        await InitializeAsync();

        var existing = await GetStudentAsync(student.StudentId);

        if (existing == null)
            return await _database.InsertAsync(student);

        return await _database.UpdateAsync(student);
    }

    public async Task<int> DeleteStudentAsync(StudentModel student)
    {
        await InitializeAsync();
        return await _database.DeleteAsync(student);
    }

    // SUBJECT OPERATIONS

    public async Task<List<SubjectModel>> GetSubjectsAsync()
    {
        await InitializeAsync();
        return await _database.Table<SubjectModel>().ToListAsync();
    }

    public async Task<SubjectModel?> GetSubjectAsync(string code)
    {
        await InitializeAsync();

        return await _database.Table<SubjectModel>()
            .Where(s => s.SubjectCode == code)
            .FirstOrDefaultAsync();
    }

    public async Task<int> SaveSubjectAsync(SubjectModel subject)
    {
        await InitializeAsync();

        var existing = await GetSubjectAsync(subject.SubjectCode);

        if (existing == null)
            return await _database.InsertAsync(subject);

        return await _database.UpdateAsync(subject);
    }

    public async Task<int> DeleteSubjectAsync(SubjectModel subject)
    {
        await InitializeAsync();
        return await _database.DeleteAsync(subject);
    }

    // ASSESSMENT OPERATIONS

    public async Task<List<AssessmentModel>> GetAssessmentsAsync()
    {
        await InitializeAsync();
        return await _database.Table<AssessmentModel>().ToListAsync();
    }

    public async Task<AssessmentModel?> GetAssessmentAsync(int id)
    {
        await InitializeAsync();

        return await _database.Table<AssessmentModel>()
            .Where(a => a.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<int> SaveAssessmentAsync(AssessmentModel assessment)
    {
        await InitializeAsync();

        if (assessment.Id == 0)
            return await _database.InsertAsync(assessment);

        return await _database.UpdateAsync(assessment);
    }

    public async Task<int> DeleteAssessmentAsync(AssessmentModel assessment)
    {
        await InitializeAsync();
        return await _database.DeleteAsync(assessment);
    }

    // USER AUTHENTICATION DATABASE OPERATIONS

    public async Task<UserModel?> GetUserByUsernameAsync(string username)
    {
        await InitializeAsync();

        return await _database.Table<UserModel>()
            .Where(u => u.Username == username)
            .FirstOrDefaultAsync();
    }

    public async Task<int> SaveUserAsync(UserModel user)
    {
        await InitializeAsync();

        if (user.Id == 0)
            return await _database.InsertAsync(user);

        return await _database.UpdateAsync(user);
    }

    public async Task<int> UpdateUserAsync(UserModel user)
    {
        await InitializeAsync();
        return await _database.UpdateAsync(user);
    }
}
