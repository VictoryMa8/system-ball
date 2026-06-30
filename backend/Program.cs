using Microsoft.EntityFrameworkCore;
using SystemBall.Api.Data;
using SystemBall.Api.Dtos;
using SystemBall.Api.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddOpenApi();

const string CorsPolicy = "frontend";
builder.Services.AddCors(o => o.AddPolicy(CorsPolicy, p =>
    p.WithOrigins("http://localhost:5173", "http://localhost:4173")
     .AllowAnyHeader()
     .AllowAnyMethod()));

var app = builder.Build();

// Create schema (if missing) and seed the season on startup.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();
    await SeedData.EnsureSeededAsync(db);
}

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseCors(CorsPolicy);

// ----------------------------------------------------------------- helpers

// A scenario counts as a "Win" when the player scores 2+ points on it.
static bool WinFromPoints(int points) => points >= 2;

// Standing label based on how many games the coach has won this season.
static string StandingFor(int wins, int totalScenarios, int gamesPlayed)
{
    if (gamesPlayed == 0) return "Preseason — tip it off!";
    if (gamesPlayed < totalScenarios)
    {
        var pace = (double)wins / gamesPlayed;
        return pace switch
        {
            >= 0.8 => "On a title pace 🔥",
            >= 0.5 => "In the playoff hunt",
            _ => "Fighting for a play-in spot",
        };
    }
    // Season complete — rank by total wins.
    var pct = (double)wins / totalScenarios;
    return pct switch
    {
        >= 0.95 => "🏆 NBA CHAMPION — undefeated dynasty!",
        >= 0.8 => "🏆 NBA CHAMPION",
        >= 0.6 => "Conference Finals run",
        >= 0.4 => "Made the playoffs",
        _ => "Lottery bound — study the film and run it back",
    };
}

static async Task<ProfileDto> BuildProfileDtoAsync(AppDbContext db, Profile profile)
{
    var totalScenarios = await db.Scenarios.CountAsync();
    var attempts = await db.Attempts.Where(a => a.ProfileId == profile.Id).ToListAsync();

    var gamesPlayed = attempts.Count;
    var wins = attempts.Count(a => a.IsWin);
    var losses = gamesPlayed - wins;
    var totalPoints = attempts.Sum(a => a.PointsEarned);

    return new ProfileDto(
        profile.Handle,
        gamesPlayed,
        wins,
        losses,
        totalPoints,
        totalScenarios,
        $"{wins}-{losses}",
        StandingFor(wins, totalScenarios, gamesPlayed));
}

// Round N unlocks once round N-1 has been answered. Round 1 is always open.
static HashSet<int> UnlockedRounds(List<int> allRounds, HashSet<int> answeredRounds)
{
    var unlocked = new HashSet<int>();
    foreach (var round in allRounds.OrderBy(r => r))
    {
        if (round == allRounds.Min() || answeredRounds.Contains(round - 1) || answeredRounds.Contains(round))
            unlocked.Add(round);
    }
    return unlocked;
}

// ----------------------------------------------------------------- endpoints

app.MapGet("/api/health", () => Results.Ok(new { status = "courtside", ts = DateTime.UtcNow }));

// Create or fetch a local profile by handle.
app.MapPost("/api/profiles", async (CreateProfileRequest req, AppDbContext db) =>
{
    var handle = (req.Handle ?? "").Trim();
    if (handle.Length is < 2 or > 24)
        return Results.BadRequest(new { error = "Handle must be 2–24 characters." });

    var profile = await db.Profiles.FirstOrDefaultAsync(p => p.Handle == handle);
    if (profile is null)
    {
        profile = new Profile { Handle = handle };
        db.Profiles.Add(profile);
        await db.SaveChangesAsync();
    }
    return Results.Ok(await BuildProfileDtoAsync(db, profile));
});

app.MapGet("/api/profiles/{handle}", async (string handle, AppDbContext db) =>
{
    var profile = await db.Profiles.FirstOrDefaultAsync(p => p.Handle == handle);
    return profile is null
        ? Results.NotFound(new { error = "No such coach. Create a profile first." })
        : Results.Ok(await BuildProfileDtoAsync(db, profile));
});

// The season schedule, with per-coach answered/locked status.
app.MapGet("/api/scenarios", async (string? handle, AppDbContext db) =>
{
    var scenarios = await db.Scenarios.OrderBy(s => s.Round).ToListAsync();
    var allRounds = scenarios.Select(s => s.Round).ToList();

    var attemptsByScenario = new Dictionary<int, Attempt>();
    if (!string.IsNullOrWhiteSpace(handle))
    {
        var profile = await db.Profiles.FirstOrDefaultAsync(p => p.Handle == handle);
        if (profile is not null)
            attemptsByScenario = await db.Attempts
                .Where(a => a.ProfileId == profile.Id)
                .ToDictionaryAsync(a => a.ScenarioId);
    }

    var answeredRounds = scenarios
        .Where(s => attemptsByScenario.ContainsKey(s.Id))
        .Select(s => s.Round)
        .ToHashSet();
    var unlocked = UnlockedRounds(allRounds, answeredRounds);

    var list = scenarios.Select(s =>
    {
        attemptsByScenario.TryGetValue(s.Id, out var attempt);
        return new ScenarioSummaryDto(
            s.Slug, s.Round, s.Stage, s.Concept, s.OpponentTeam, s.Title,
            Answered: attempt is not null,
            Locked: !unlocked.Contains(s.Round),
            PointsEarned: attempt?.PointsEarned,
            IsWin: attempt?.IsWin);
    }).ToList();

    return Results.Ok(list);
});

// Play view for one scenario — choices with NO answer key.
app.MapGet("/api/scenarios/{slug}", async (string slug, string? handle, AppDbContext db) =>
{
    var scenario = await db.Scenarios.Include(s => s.Choices)
        .FirstOrDefaultAsync(s => s.Slug == slug);
    if (scenario is null) return Results.NotFound(new { error = "Unknown matchup." });

    // Determine lock state for this coach.
    var allRounds = await db.Scenarios.Select(s => s.Round).ToListAsync();
    var answeredRounds = new HashSet<int>();
    if (!string.IsNullOrWhiteSpace(handle))
    {
        var profile = await db.Profiles.FirstOrDefaultAsync(p => p.Handle == handle);
        if (profile is not null)
            answeredRounds = await db.Attempts
                .Where(a => a.ProfileId == profile.Id)
                .Join(db.Scenarios, a => a.ScenarioId, s => s.Id, (a, s) => s.Round)
                .ToHashSetAsync();
    }
    var locked = !UnlockedRounds(allRounds, answeredRounds).Contains(scenario.Round);

    var dto = new ScenarioPlayDto(
        scenario.Slug, scenario.Round, scenario.Stage, scenario.Concept,
        scenario.OpponentTeam, scenario.Title, scenario.Situation, scenario.Prompt,
        Locked: locked,
        Choices: locked
            ? new()
            : scenario.Choices.Select(c => new ChoicePlayDto(c.Id, c.Text)).ToList());

    return Results.Ok(dto);
});

// Submit an answer. Upserts the attempt and reveals the full answer key.
app.MapPost("/api/scenarios/{slug}/answer", async (string slug, AnswerRequest req, AppDbContext db) =>
{
    var handle = (req.Handle ?? "").Trim();
    var profile = await db.Profiles.FirstOrDefaultAsync(p => p.Handle == handle);
    if (profile is null) return Results.BadRequest(new { error = "Create a profile before playing." });

    var scenario = await db.Scenarios.Include(s => s.Choices)
        .FirstOrDefaultAsync(s => s.Slug == slug);
    if (scenario is null) return Results.NotFound(new { error = "Unknown matchup." });

    var choice = scenario.Choices.FirstOrDefault(c => c.Id == req.ChoiceId);
    if (choice is null) return Results.BadRequest(new { error = "That shot isn't on the board." });

    // Upsert one attempt per profile+scenario (latest answer wins).
    var attempt = await db.Attempts
        .FirstOrDefaultAsync(a => a.ProfileId == profile.Id && a.ScenarioId == scenario.Id);
    if (attempt is null)
    {
        attempt = new Attempt { ProfileId = profile.Id, ScenarioId = scenario.Id };
        db.Attempts.Add(attempt);
    }
    attempt.ChoiceId = choice.Id;
    attempt.PointsEarned = choice.Points;
    attempt.IsWin = WinFromPoints(choice.Points);
    attempt.CreatedAt = DateTime.UtcNow;
    await db.SaveChangesAsync();

    var revealed = scenario.Choices
        .OrderByDescending(c => c.Points)
        .Select(c => new ChoiceResultDto(c.Id, c.Text, c.Points, c.IsBest, c.Explanation, c.Id == choice.Id))
        .ToList();

    var result = new AnswerResultDto(
        choice.Points,
        WinFromPoints(choice.Points),
        choice.IsBest,
        scenario.LearnMore,
        revealed,
        await BuildProfileDtoAsync(db, profile));

    return Results.Ok(result);
});

app.MapGet("/api/leaderboard", async (AppDbContext db) =>
{
    var rows = await db.Profiles
        .Select(p => new
        {
            p.Handle,
            Wins = p.Attempts.Count(a => a.IsWin),
            TotalPoints = p.Attempts.Sum(a => (int?)a.PointsEarned) ?? 0,
            GamesPlayed = p.Attempts.Count(),
        })
        .Where(x => x.GamesPlayed > 0)
        .OrderByDescending(x => x.Wins)
        .ThenByDescending(x => x.TotalPoints)
        .Take(10)
        .ToListAsync();

    var board = rows.Select((x, i) =>
        new LeaderboardEntryDto(i + 1, x.Handle, x.Wins, x.TotalPoints, x.GamesPlayed)).ToList();
    return Results.Ok(board);
});

app.Run();
