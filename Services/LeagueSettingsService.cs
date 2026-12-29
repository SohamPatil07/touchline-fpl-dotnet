using TouchlineFpl.Models;
using TouchlineFpl.Repositories;

namespace TouchlineFpl.Services;

public class LeagueSettingsService
{
    private const long DefaultSettingsId = 1L;
    private readonly LeagueSettingsRepository _repo;

    public LeagueSettingsService(LeagueSettingsRepository repo)
    {
        _repo = repo;
    }

    public LeagueSettings Get()
    {
        return _repo.GetById(DefaultSettingsId)
            ?? _repo.Save(new LeagueSettings { Id = DefaultSettingsId });
    }

    // Validates and saves league settings, returning null on success or an error message.
    public string? Save(LeagueSettings s)
    {
        if (s.MinDef > s.MaxDef) return "Min DEF cannot exceed Max DEF.";
        if (s.MinMid > s.MaxMid) return "Min MID cannot exceed Max MID.";
        if (s.MinFwd > s.MaxFwd) return "Min FWD cannot exceed Max FWD.";
        if (s.MinDef + s.MinMid + s.MinFwd > 10)
            return "Minimum DEF + MID + FWD cannot exceed 10 (1 spot is reserved for GK).";
        if (s.MaxDef + s.MaxMid + s.MaxFwd < 10)
            return "Maximum DEF + MID + FWD must be at least 10 to form an 11-player squad.";

        s.Id = DefaultSettingsId;
        _repo.Save(s);
        return null;
    }
}
