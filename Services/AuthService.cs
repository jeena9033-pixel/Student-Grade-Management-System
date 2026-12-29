
using StudentGradeManagementSystem.Models;

namespace StudentGradeManagementSystem.Services;

public class AuthService
{
    private readonly StudentDatabaseService _database;
    private readonly PasswordService _passwordService;

    public AuthService(
        StudentDatabaseService database,
        PasswordService passwordService)
    {
        _database = database;
        _passwordService = passwordService;
    }

    // REGISTER

    public async Task<bool> RegisterAsync(
        string username,
        string password,
        string pin)
    {
        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(pin))
        {
            return false;
        }

        if (password.Length < 8 ||
            pin.Length != 6 ||
            !pin.All(char.IsDigit))
        {
            return false;
        }

        var existingUser =
            await _database.GetUserByUsernameAsync(username.Trim());

        if (existingUser != null)
            return false;

        var passwordData =
            _passwordService.HashPassword(password);

        var pinData =
            _passwordService.HashPassword(pin);

        var user = new UserModel
        {
            Username = username.Trim(),
            PasswordHash = passwordData.Hash,
            PasswordSalt = passwordData.Salt,
            SecurityPinHash = pinData.Hash,
            SecurityPinSalt = pinData.Salt,
            IsActive = true
        };

        await _database.SaveUserAsync(user);

        return true;
    }

    // LOGIN

    public async Task<UserModel?> LoginAsync(
        string username,
        string password)
    {
        var user =
            await _database.GetUserByUsernameAsync(username.Trim());

        if (user == null || !user.IsActive)
            return null;

        bool isValid = _passwordService.VerifyPassword(
            password,
            user.PasswordHash,
            user.PasswordSalt
        );

        return isValid ? user : null;
    }

    // CHANGE PASSWORD

    public async Task<bool> ChangePasswordAsync(
        string username,
        string oldPassword,
        string newPassword)
    {
        if (newPassword.Length < 8)
            return false;

        var user =
            await _database.GetUserByUsernameAsync(username);

        if (user == null)
            return false;

        bool isValid = _passwordService.VerifyPassword(
            oldPassword,
            user.PasswordHash,
            user.PasswordSalt
        );

        if (!isValid)
            return false;

        var passwordData =
            _passwordService.HashPassword(newPassword);

        user.PasswordHash = passwordData.Hash;
        user.PasswordSalt = passwordData.Salt;

        await _database.UpdateUserAsync(user);

        return true;
    }

    // RESET PASSWORD USING SECURITY PIN

    public async Task<bool> ResetPasswordAsync(
        string username,
        string pin,
        string newPassword)
    {
        if (newPassword.Length < 8)
            return false;

        var user =
            await _database.GetUserByUsernameAsync(username);

        if (user == null || !user.IsActive)
            return false;

        bool validPin = _passwordService.VerifyPassword(
            pin,
            user.SecurityPinHash,
            user.SecurityPinSalt
        );

        if (!validPin)
            return false;

        var passwordData =
            _passwordService.HashPassword(newPassword);

        user.PasswordHash = passwordData.Hash;
        user.PasswordSalt = passwordData.Salt;

        await _database.UpdateUserAsync(user);

        return true;
    }
}
