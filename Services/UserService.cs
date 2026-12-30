using TouchlineFpl.DTOs;
using TouchlineFpl.Models;
using TouchlineFpl.Repositories;

namespace TouchlineFpl.Services;

public class UserService
{
    private readonly UserRepository _users;
    private readonly JwtService _jwt;

    public UserService(UserRepository users, JwtService jwt)
    {
        _users = users;
        _jwt = jwt;
    }

    public bool Register(RegisterForm f)
    {
        var email = f.Email.Trim();
        if (_users.FindByEmail(email) != null)
        {
            return false;
        }

        var user = new User
        {
            Name = f.Name.Trim(),
            Email = email,
            Password = BCrypt.Net.BCrypt.HashPassword(f.Password),
            Role = "USER"
        };

        _users.Save(user);
        return true;
    }

    public string? Login(string email, string password)
    {
        var user = _users.FindByEmail(email.Trim());
        if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.Password))
        {
            return null;
        }

        return _jwt.Create(user.Id, user.Email, user.Role);
    }
}