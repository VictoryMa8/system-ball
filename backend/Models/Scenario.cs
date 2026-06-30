namespace SystemBall.Api.Models;

/// <summary>
/// A single "game" on the road to the championship. Each scenario teaches one
/// core system-design concept, framed as a basketball situation the coach must
/// solve by picking the best architectural play.
/// </summary>
public class Scenario
{
    public int Id { get; set; }

    /// <summary>URL-friendly identifier, e.g. "playoff-traffic".</summary>
    public string Slug { get; set; } = string.Empty;

    /// <summary>Order in the season (1 = season opener).</summary>
    public int Round { get; set; }

    public string Title { get; set; } = string.Empty;

    /// <summary>The system-design concept being taught, e.g. "Load Balancing".</summary>
    public string Concept { get; set; } = string.Empty;

    /// <summary>The opponent team for flavor, e.g. "The Traffic Spikes".</summary>
    public string OpponentTeam { get; set; } = string.Empty;

    /// <summary>Difficulty label: Preseason, Regular Season, Playoffs, Finals.</summary>
    public string Stage { get; set; } = string.Empty;

    /// <summary>The basketball-flavored setup of the problem.</summary>
    public string Situation { get; set; } = string.Empty;

    /// <summary>The question put to the coach.</summary>
    public string Prompt { get; set; } = string.Empty;

    /// <summary>The teaching payoff revealed after answering.</summary>
    public string LearnMore { get; set; } = string.Empty;

    public List<Choice> Choices { get; set; } = new();
}
