namespace SystemBall.Api.Models;

/// <summary>
/// A lightweight local profile (no real auth). Identified by a unique handle
/// the player types in. Progress is tied to this profile.
/// </summary>
public class Profile
{
    public int Id { get; set; }

    /// <summary>Unique player handle, e.g. "coach_steph".</summary>
    public string Handle { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Attempt> Attempts { get; set; } = new();
}
