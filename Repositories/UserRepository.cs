using Microsoft.EntityFrameworkCore;
using TouchlineFpl.Data;
using TouchlineFpl.Models;

namespace TouchlineFpl.Repositories;

public class UserRepository
{
    private readonly AppDbContext _db;

    public UserRepository(AppDbContext db)
    {
        _db = db;
    }

    public User? FindByEmail(string email)
    {
        return _db.Users.FirstOrDefault(u => u.Email == email);
    }

    public User Save(User user)
    {
        _db.Users.Add(user);
        _db.SaveChanges();
        return user;
    }

    public List<User> GetAll()
    {
        return _db.Users
            .AsNoTracking()
            .OrderBy(u => u.Id)
            .ToList();
    }

    public User? GetById(long id)
    {
        return _db.Users.Find(id);
    }

    public void Delete(User user)
    {
        _db.Users.Remove(user);
        _db.SaveChanges();
    }
}