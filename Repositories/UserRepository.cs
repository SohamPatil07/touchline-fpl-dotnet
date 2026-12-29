using Microsoft.EntityFrameworkCore;
using TouchlineFpl.Data;
using TouchlineFpl.Models;

namespace TouchlineFpl.Repositories;

// Temporary clean repository for PageController until feature/auth merges
public class UserRepository
{
    private readonly AppDbContext _db;

    public UserRepository(AppDbContext db)
    {
        _db = db;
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
