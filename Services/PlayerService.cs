using TouchlineFpl.Models;
using TouchlineFpl.Repositories;

namespace TouchlineFpl.Services;

public class PlayerService
{
    private readonly PlayerRepository _repo;

    public PlayerService(PlayerRepository repo)
    {
        _repo = repo;
    }

    public List<Player> Search(string q, string club, Position? position, string sort)
    {
        return _repo.Search(q, club, position, sort);
    }

    public List<string> GetClubs()
    {
        return _repo.GetClubs();
    }

    public Player Get(long id)
    {
        var player = _repo.GetById(id);
        if (player == null)
        {
            throw new KeyNotFoundException("Player not found.");
        }
        return player;
    }

    public Player Save(long? id, Player player)
    {
        if (id.HasValue)
        {
            // Load the existing player and update its fields
            var existing = Get(id.Value);
            existing.Name = player.Name;
            existing.Club = player.Club;
            existing.Position = player.Position;
            existing.Price = player.Price;
            existing.TotalPoints = player.TotalPoints;
            existing.Available = player.Available;
            return _repo.Save(existing);
        }

        return _repo.Save(player);
    }

    // Returns null if deleted, or an error message if blocked
    public string? Delete(long id)
    {
        var player = Get(id);

        if (_repo.IsInAnyTeam(id))
        {
            return "Player is in a team. Mark as unavailable instead.";
        }

        _repo.Delete(player);
        return null;
    }
}