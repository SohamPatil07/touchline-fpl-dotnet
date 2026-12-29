namespace TouchlineFpl.DTOs;

public class AdminUserViewModel
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? TeamName { get; set; }
}
