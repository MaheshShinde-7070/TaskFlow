using Microsoft.AspNetCore.Identity;
using TaskFlow.Application.Interfaces;

namespace TaskFlow.Infrastructure.Security;

public class PasswordService : IPasswordService
{
    private readonly PasswordHasher<string> _passwordHasher = new();

    public string HashPassword(string password)
    {
        return _passwordHasher.HashPassword("TaskFlow", password);
    }

    public bool VerifyPassword(string password, string passwordHash)
    {
        var result = _passwordHasher.VerifyHashedPassword(
            "TaskFlow",
            passwordHash,
            password);

        return result != PasswordVerificationResult.Failed;
    }
}