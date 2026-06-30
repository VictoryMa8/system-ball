namespace SystemBall.Api.Models;

/// <summary>
/// One possible "shot" the coach can take in a scenario. Points work like
/// basketball scoring: the best architectural call is a 3-pointer, a decent
/// call is a 2, a weak call is a 1, and a turnover is worth 0.
/// </summary>
public class Choice
{
    public int Id { get; set; }

    public int ScenarioId { get; set; }
    public Scenario? Scenario { get; set; }

    public string Text { get; set; } = string.Empty;

    /// <summary>Points awarded for this choice (0..3).</summary>
    public int Points { get; set; }

    /// <summary>True for the single best answer.</summary>
    public bool IsBest { get; set; }

    /// <summary>Why this choice scores what it scores (the coaching feedback).</summary>
    public string Explanation { get; set; } = string.Empty;
}
