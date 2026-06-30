namespace SystemBall.Api.Dtos;

// ---- Profiles ----

public record CreateProfileRequest(string Handle);

public record ProfileDto(
    string Handle,
    int GamesPlayed,
    int Wins,
    int Losses,
    int TotalPoints,
    int TotalScenarios,
    string Record,
    string Standing);

// ---- Scenario list (season schedule) ----

public record ScenarioSummaryDto(
    string Slug,
    int Round,
    string Stage,
    string Concept,
    string OpponentTeam,
    string Title,
    bool Answered,
    bool Locked,
    int? PointsEarned,
    bool? IsWin);

// ---- Scenario play view (answer key hidden) ----

public record ChoicePlayDto(int Id, string Text);

public record ScenarioPlayDto(
    string Slug,
    int Round,
    string Stage,
    string Concept,
    string OpponentTeam,
    string Title,
    string Situation,
    string Prompt,
    bool Locked,
    List<ChoicePlayDto> Choices);

// ---- Answering ----

public record AnswerRequest(string Handle, int ChoiceId);

public record ChoiceResultDto(int Id, string Text, int Points, bool IsBest, string Explanation, bool Chosen);

public record AnswerResultDto(
    int PointsEarned,
    bool IsWin,
    bool IsBest,
    string LearnMore,
    List<ChoiceResultDto> Choices,
    ProfileDto Profile);

// ---- Leaderboard ----

public record LeaderboardEntryDto(int Rank, string Handle, int Wins, int TotalPoints, int GamesPlayed);
