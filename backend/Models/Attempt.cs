namespace SystemBall.Api.Models;

/// <summary>
/// A record of a player answering a scenario. One attempt per profile+scenario
/// (the latest choice is kept). Drives the win/loss record and total points.
/// </summary>
public class Attempt
{
    public int Id { get; set; }

    public int ProfileId { get; set; }
    public Profile? Profile { get; set; }

    public int ScenarioId { get; set; }
    public Scenario? Scenario { get; set; }

    public int ChoiceId { get; set; }
    public Choice? Choice { get; set; }

    /// <summary>Points earned on this attempt (mirrors the chosen Choice.Points).</summary>
    public int PointsEarned { get; set; }

    /// <summary>A scenario counts as a Win when the player scores 2+ points.</summary>
    public bool IsWin { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
