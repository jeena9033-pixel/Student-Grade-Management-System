
using SQLite;

namespace StudentGradeManagementSystem.Models;

public class UserModel
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Unique]
    public string Username { get; set; } = "";

    public string PasswordHash { get; set; } = "";

    public string PasswordSalt { get; set; } = "";

    public string SecurityPinHash { get; set; } = "";

    public string SecurityPinSalt { get; set; } = "";

    public bool IsActive { get; set; } = true;
}
