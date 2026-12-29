using StudentGradeManagementSystem.Models;

namespace StudentGradeManagementSystem.Services;

public class AuthState
{
    public UserModel? CurrentUser { get; private set; }

    public bool IsLoggedIn => CurrentUser != null;

    public void Login(UserModel user)
    {
        CurrentUser = user;
    }

    public void Logout()
    {
        CurrentUser = null;
    }
}