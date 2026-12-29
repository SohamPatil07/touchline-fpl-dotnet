using TouchlineFpl.Data;
using TouchlineFpl.Models;

namespace TouchlineFpl.Repositories;

public class LeagueSettingsRepository
{
    private readonly AppDbContext _db;

    public LeagueSettingsRepository(AppDbContext db)
    {
        _db = db;
    }

    public LeagueSettings? GetById(long id)
    {
        return _db.LeagueSettings.Find(id);
    }

    public LeagueSettings Save(LeagueSettings settings)
    {
        var existing = _db.LeagueSettings.Find(settings.Id);
        if (existing == null)
        {
            _db.LeagueSettings.Add(settings);
        }
        else
        {
            existing.Budget = settings.Budget;
            existing.MinDef = settings.MinDef;
            existing.MaxDef = settings.MaxDef;
            existing.MinMid = settings.MinMid;
            existing.MaxMid = settings.MaxMid;
            existing.MinFwd = settings.MinFwd;
            existing.MaxFwd = settings.MaxFwd;
            existing.MaxPerClub = settings.MaxPerClub;
        }

        _db.SaveChanges();
        return existing ?? settings;
    }
}
