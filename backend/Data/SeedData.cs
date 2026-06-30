using Microsoft.EntityFrameworkCore;
using SystemBall.Api.Models;

namespace SystemBall.Api.Data;

/// <summary>
/// The full "Road to the Championship" season. Each scenario maps one core
/// system-design concept onto a basketball situation. Idempotent: only seeds
/// when the Scenarios table is empty.
/// </summary>
public static class SeedData
{
    public static async Task EnsureSeededAsync(AppDbContext db)
    {
        if (await db.Scenarios.AnyAsync())
            return;

        db.Scenarios.AddRange(BuildSeason());
        await db.SaveChangesAsync();
    }

    private static List<Scenario> BuildSeason() => new()
    {
        // ---------------------------------------------------------------- 1
        new Scenario
        {
            Slug = "tip-off-traffic",
            Round = 1,
            Stage = "Preseason",
            Concept = "Load Balancing",
            OpponentTeam = "The Traffic Spikes",
            Title = "Tip-Off: One Star, Too Many Minutes",
            Situation =
                "Your app just got featured and fans (requests) are pouring into the arena. " +
                "Right now you run ONE server — your franchise player — and he's playing all 48 minutes " +
                "every night. He's gassed by the 4th quarter and starts missing easy layups (dropping requests).",
            Prompt = "How do you keep the offense running as the crowd grows?",
            LearnMore =
                "A LOAD BALANCER is your coach distributing minutes across a roster of identical servers. " +
                "Instead of one player taking every possession, traffic is spread across many interchangeable " +
                "servers so no single one fatigues. The balancer also benches injured players (health checks) " +
                "and routes the ball to whoever has fresh legs (least-connections / round-robin).",
            Choices = new()
            {
                new Choice { Points = 3, IsBest = true,
                    Text = "Add more identical servers behind a load balancer that spreads requests across them.",
                    Explanation = "Buzzer-beater. This is horizontal scaling behind a load balancer — the coach " +
                        "rotates a deep bench of identical players so no one server is overworked, and play " +
                        "continues even if one fouls out (fails)." },
                new Choice { Points = 1,
                    Text = "Tell your one server to just try harder and optimize the code.",
                    Explanation = "Optimization helps, but one exhausted star still can't cover a sold-out arena. " +
                        "You'll buy time, not headroom — a contested 1." },
                new Choice { Points = 2,
                    Text = "Buy a much bigger, more powerful single server (vertical scaling).",
                    Explanation = "A solid 2. A stronger player handles more minutes, but there's a ceiling to how " +
                        "big one body gets, and if he goes down you have no one. Works short-term." },
                new Choice { Points = 0,
                    Text = "Turn away fans at the door until the rush dies down.",
                    Explanation = "Turnover. Rejecting users to protect one server is forfeiting the game. " +
                        "That's load-shedding as a first resort, not a strategy." },
            }
        },

        // ---------------------------------------------------------------- 2
        new Scenario
        {
            Slug = "memorize-the-playbook",
            Round = 2,
            Stage = "Preseason",
            Concept = "Caching",
            OpponentTeam = "The Repeat Possessions",
            Title = "Memorize the Playbook",
            Situation =
                "Every single possession, your point guard sprints to the locker room, opens the binder, " +
                "and re-reads the exact same play before bringing the ball up. The crowd (users) is waiting, " +
                "the shot clock is bleeding. Your database is that binder — and 90% of lookups are the SAME play.",
            Prompt = "How do you stop re-reading the same play every trip down the court?",
            LearnMore =
                "A CACHE is memorizing the plays you run most. Instead of hitting the slow binder (database) " +
                "every possession, you keep hot data in fast memory (Redis/Memcached) right on the court. " +
                "Reads get dramatically faster. The catch is the playbook can change — so you need a plan to " +
                "refresh memorized plays (TTL / invalidation) or you'll run a play that's been scrapped (stale data).",
            Choices = new()
            {
                new Choice { Points = 3, IsBest = true,
                    Text = "Cache the most-requested data in fast memory, with an expiry so it stays fresh.",
                    Explanation = "Swish. Memorize the hot plays in fast memory and refresh them on a timer (TTL). " +
                        "Reads get instant, and the expiry keeps you from running a play that was scrapped." },
                new Choice { Points = 1,
                    Text = "Cache everything forever and never refresh it.",
                    Explanation = "You're fast, but eventually you're running plays that got cut weeks ago " +
                        "(stale data). Speed without invalidation is a bricked shot." },
                new Choice { Points = 2,
                    Text = "Add read replicas of the database to share the lookups.",
                    Explanation = "A real 2 — more binders means more people can read at once. But it's still " +
                        "reading the binder every time; a cache would skip the trip entirely for hot plays." },
                new Choice { Points = 0,
                    Text = "Just accept the slow lookups — fans can wait.",
                    Explanation = "Turnover. Letting the shot clock expire every possession loses games (users)." },
            }
        },

        // ---------------------------------------------------------------- 3
        new Scenario
        {
            Slug = "next-man-up",
            Round = 3,
            Stage = "Regular Season",
            Concept = "Database Replication & Failover",
            OpponentTeam = "The Injury Bug",
            Title = "Next Man Up",
            Situation =
                "Disaster: your starting center — the single database that holds ALL the team's stats and plays — " +
                "rolls an ankle mid-game and goes down. With him out, the whole team is frozen. No one else knows " +
                "the plays. The game (your app) grinds to a halt.",
            Prompt = "How do you make sure one injury doesn't end your season?",
            LearnMore =
                "REPLICATION keeps backup players who know the exact same plays. You stream every update from the " +
                "primary database to one or more replicas in real time. If the starter goes down, a replica is " +
                "promoted to take over (FAILOVER) — next man up. Replicas also let you spread out read traffic. " +
                "The tradeoff: replicas can lag a beat behind the starter (replication lag / eventual consistency).",
            Choices = new()
            {
                new Choice { Points = 3, IsBest = true,
                    Text = "Keep live replicas of the database that can be promoted instantly if the primary fails.",
                    Explanation = "Championship move. Replicas learn every play in real time, so when the starter " +
                        "goes down a backup steps in seamlessly — next man up. That's replication + failover." },
                new Choice { Points = 1,
                    Text = "Back up the database to cold storage once a night.",
                    Explanation = "Better than nothing, but restoring last night's backup means you lose today's " +
                        "possessions and sit out for hours while he 'rehabs.' A 1." },
                new Choice { Points = 2,
                    Text = "Run two databases and have the app write to both at the same time.",
                    Explanation = "A scrappy 2 — you do have redundancy. But keeping two starters perfectly in sync " +
                        "from the app layer is error-prone; native replication with managed failover is cleaner." },
                new Choice { Points = 0,
                    Text = "Hope the starter never gets injured.",
                    Explanation = "Turnover. 'Don't have outages' is not an availability strategy." },
            }
        },

        // ---------------------------------------------------------------- 4
        new Scenario
        {
            Slug = "superstar-vs-roster",
            Round = 4,
            Stage = "Regular Season",
            Concept = "Vertical vs Horizontal Scaling",
            OpponentTeam = "The Sellout Crowd",
            Title = "One Superstar or a Deep Roster?",
            Situation =
                "Ticket sales are exploding and you need way more on-court production. Your front office offers two " +
                "deals: pay a fortune to upgrade your one star into a bigger, faster superhuman — or sign a deep " +
                "bench of solid, identical role players you can rotate in and out.",
            Prompt = "Which way do you scale the roster for unpredictable, growing crowds?",
            LearnMore =
                "VERTICAL scaling = making one server bigger (a superstar). Simple, but expensive and capped — " +
                "there's only so big one body gets, and if he's hurt you're done. HORIZONTAL scaling = adding more " +
                "identical servers (a deep roster). It scales nearly without limit, survives individual failures, " +
                "and you can add/remove players as the crowd changes (elasticity). Most large systems lean horizontal.",
            Choices = new()
            {
                new Choice { Points = 3, IsBest = true,
                    Text = "Build a deep roster of identical role players you can add or rotate as demand changes.",
                    Explanation = "Title contender. Horizontal scaling: add commodity servers as the crowd grows, " +
                        "rotate them out when it shrinks, and survive any single injury. Nearly limitless headroom." },
                new Choice { Points = 2,
                    Text = "Pay up for one giant superstar server that can do far more on its own.",
                    Explanation = "A legit 2 — vertical scaling is simple and sometimes the right early move. But " +
                        "it's pricey, has a hard ceiling, and is a single point of failure." },
                new Choice { Points = 1,
                    Text = "Sign two superstars and call it a day.",
                    Explanation = "A 1. Two huge nodes is better than one, but you've still got an expensive, " +
                        "low-flexibility roster that can't elastically follow the crowd." },
                new Choice { Points = 0,
                    Text = "Don't scale — make the current player log even more minutes.",
                    Explanation = "Turnover. You already know how that game ends in the 4th quarter." },
            }
        },

        // ---------------------------------------------------------------- 5
        new Scenario
        {
            Slug = "scouting-report-index",
            Round = 5,
            Stage = "Regular Season",
            Concept = "Database Indexing",
            OpponentTeam = "The Slow Lookups",
            Title = "The Scouting Report",
            Situation =
                "Your analytics staff needs a specific player's stats during a timeout — fast. Right now, to find " +
                "'Player #23', an intern flips through the stat binder PAGE BY PAGE from the very front until they " +
                "hit the right one. With millions of pages (rows), the timeout ends before they find it.",
            Prompt = "How do you let staff find any player's stats almost instantly?",
            LearnMore =
                "An INDEX is the alphabetized tab system in your scouting binder. Instead of scanning every page " +
                "(a full table scan), the database jumps straight to the right section using a sorted structure " +
                "(usually a B-tree). Reads on indexed columns go from O(n) to roughly O(log n). The tradeoff: " +
                "indexes take space and must be updated on every write, so you index the columns you search on — " +
                "not every column.",
            Choices = new()
            {
                new Choice { Points = 3, IsBest = true,
                    Text = "Add an index on the columns you search by, so lookups jump straight to the row.",
                    Explanation = "Nothing but net. An index is the alphabetized tab — the database jumps right to " +
                        "Player #23 instead of flipping every page (full table scan)." },
                new Choice { Points = 1,
                    Text = "Index every single column in the table to be safe.",
                    Explanation = "A 1. Over-indexing bloats storage and slows down every write (each new stat must " +
                        "update all those tabs). Index what you actually query." },
                new Choice { Points = 2,
                    Text = "Cache the most-requested player lookups in memory.",
                    Explanation = "A useful 2 and complementary — but caching only helps repeat lookups. A fresh " +
                        "query for a never-requested player still scans the binder without an index." },
                new Choice { Points = 0,
                    Text = "Hire more interns to flip pages in parallel.",
                    Explanation = "Turnover. Parallel page-flipping is still a full scan — you're throwing bodies at " +
                        "a problem an index solves structurally." },
            }
        },

        // ---------------------------------------------------------------- 6
        new Scenario
        {
            Slug = "post-game-film",
            Round = 6,
            Stage = "Regular Season",
            Concept = "Message Queues & Async Processing",
            OpponentTeam = "The Blocking Calls",
            Title = "Don't Review Film Mid-Possession",
            Situation =
                "Every time a fan buys a ticket (places an order), your app stops the entire offense to: charge the " +
                "card, email a receipt, update analytics, and re-render seat maps — all before the fan can move. " +
                "The user stands frozen at the turnstile while you do paperwork that doesn't need to happen RIGHT NOW.",
            Prompt = "How do you let fans through fast while still getting all that work done?",
            LearnMore =
                "A MESSAGE QUEUE lets you say 'we'll review the film after the game.' The critical step (take the " +
                "payment, let the fan in) happens now; the rest — emails, analytics, rendering — is dropped into a " +
                "queue (RabbitMQ/SQS/Kafka) and handled by background workers asynchronously. This decouples slow " +
                "work from the user's experience, smooths out spikes (the queue buffers), and lets failed tasks retry.",
            Choices = new()
            {
                new Choice { Points = 3, IsBest = true,
                    Text = "Do the essential step now; push the rest onto a queue for background workers to process.",
                    Explanation = "Coach of the year. Let the fan in immediately, then review the 'film' (emails, " +
                        "analytics) asynchronously off a queue. The user never waits on non-urgent work." },
                new Choice { Points = 1,
                    Text = "Make the slow tasks run faster so the blocking wait is shorter.",
                    Explanation = "A 1. Faster paperwork is still paperwork you're forcing the fan to watch. You've " +
                        "shortened the freeze, not removed it." },
                new Choice { Points = 2,
                    Text = "Spin up a background thread per request to do the extra work.",
                    Explanation = "A 2 — async is the right instinct. But ad-hoc threads have no buffering, no " +
                        "retries, and vanish if the server restarts. A durable queue is the pro version." },
                new Choice { Points = 0,
                    Text = "Tell fans the wait is just part of the experience.",
                    Explanation = "Turnover. Making every fan watch your back-office paperwork loses the crowd." },
            }
        },

        // ---------------------------------------------------------------- 7
        new Scenario
        {
            Slug = "road-warriors-cdn",
            Round = 7,
            Stage = "Playoffs",
            Concept = "Content Delivery Network (CDN)",
            OpponentTeam = "The Long Commute",
            Title = "Home Court in Every City",
            Situation =
                "You've gone international. Fans in Tokyo, Berlin, and São Paulo all want to watch the same game " +
                "highlights (images, video, static files), but your only arena is in Los Angeles. Overseas fans " +
                "endure a brutal commute (latency) for every clip, and your one arena is mobbed.",
            Prompt = "How do you give every fan a fast, local experience no matter where they live?",
            LearnMore =
                "A CDN builds a home court in every city. Copies of your static content (images, JS, video) are " +
                "cached on edge servers physically close to users worldwide. Fans get served from the nearest arena " +
                "instead of commuting to LA — slashing latency — and your origin server is shielded from the mob. " +
                "CDNs shine for static, cacheable assets; truly dynamic, personalized data still needs the origin.",
            Choices = new()
            {
                new Choice { Points = 3, IsBest = true,
                    Text = "Put static assets on a CDN that caches copies on edge servers near every region.",
                    Explanation = "Ring night. A CDN gives every region a home court — highlights served from the " +
                        "nearest edge, tiny latency, and your origin arena stops getting mobbed." },
                new Choice { Points = 1,
                    Text = "Upgrade the bandwidth on your single LA arena.",
                    Explanation = "A 1. A fatter pipe in LA doesn't shorten the physical commute for Tokyo — distance " +
                        "(latency) is the real opponent, and bandwidth doesn't beat it." },
                new Choice { Points = 2,
                    Text = "Stand up full copies of your whole app in three regions.",
                    Explanation = "A 2 — multi-region does cut latency, but running your entire stack everywhere is " +
                        "heavy. For static highlights, a CDN gets 90% of the win for a fraction of the effort." },
                new Choice { Points = 0,
                    Text = "Tell overseas fans to just wait longer for clips to load.",
                    Explanation = "Turnover. Slow clips churn your international fanbase before tip-off." },
            }
        },

        // ---------------------------------------------------------------- 8
        new Scenario
        {
            Slug = "split-the-league",
            Round = 8,
            Stage = "Playoffs",
            Concept = "Database Sharding",
            OpponentTeam = "The Overflowing Roster",
            Title = "Too Many Players for One Locker Room",
            Situation =
                "Your league exploded to hundreds of millions of players, and they ALL share one locker room (one " +
                "database). It's so packed that even with backups (replicas) the single room physically can't hold " +
                "all the gear, and finding anyone takes forever. One room simply cannot fit the whole league anymore.",
            Prompt = "How do you store a dataset far too big for any single database to hold?",
            LearnMore =
                "SHARDING splits the league across multiple locker rooms (databases), each holding a slice of the " +
                "data — e.g. East Conference in one, West in another (partition by a shard key). No single database " +
                "holds everything, so you scale writes and storage horizontally. The cost: queries that span shards " +
                "get harder, and picking a bad shard key creates an overcrowded 'hot' room while others sit empty.",
            Choices = new()
            {
                new Choice { Points = 3, IsBest = true,
                    Text = "Shard the data across multiple databases by a well-chosen key (e.g. region).",
                    Explanation = "Finals-worthy. Sharding gives each conference its own locker room — no single DB " +
                        "holds the whole league, so storage and writes scale out. Just choose the shard key wisely." },
                new Choice { Points = 1,
                    Text = "Add even more read replicas of the one database.",
                    Explanation = "A 1. Replicas copy the WHOLE room, so they help reads but don't solve 'the data " +
                        "doesn't fit' or write throughput. The room is still overflowing." },
                new Choice { Points = 2,
                    Text = "Buy the single biggest database machine money can buy.",
                    Explanation = "A 2 — vertical scaling buys runway and is simpler operationally. But there's a hard " +
                        "ceiling; eventually no single room is big enough for the whole league." },
                new Choice { Points = 0,
                    Text = "Delete older players' data to make room.",
                    Explanation = "Turnover. Throwing away data to dodge a scaling problem is forfeiting, not solving." },
            }
        },

        // ---------------------------------------------------------------- 9
        new Scenario
        {
            Slug = "shot-clock-limits",
            Round = 9,
            Stage = "Playoffs",
            Concept = "Rate Limiting",
            OpponentTeam = "The Ball Hogs",
            Title = "Run the Shot Clock",
            Situation =
                "One greedy 'fan' (a bot/script) is hammering your API thousands of times a second, hogging the ball " +
                "every possession and starving every other fan of touches. The arena's resources are being drained " +
                "by a tiny number of ball-hogs, and legitimate fans can't get a clean look.",
            Prompt = "How do you stop a few abusers from monopolizing the game for everyone?",
            LearnMore =
                "RATE LIMITING is the shot clock and foul rules of your system. Each client gets a fair allotment of " +
                "requests per window (e.g. token-bucket: 100 requests/minute); go over and you're whistled (HTTP 429 " +
                "Too Many Requests). It protects shared resources from abuse and accidental floods, keeps one client " +
                "from degrading everyone's experience, and is a frontline defense against certain DoS attacks.",
            Choices = new()
            {
                new Choice { Points = 3, IsBest = true,
                    Text = "Rate-limit each client to a fair number of requests per time window (e.g. token bucket).",
                    Explanation = "Clean defense. A shot clock per client caps the ball-hogs and returns 429 when " +
                        "they exceed their share — every fan gets fair touches." },
                new Choice { Points = 1,
                    Text = "Add more servers so there's enough capacity for the ball-hog too.",
                    Explanation = "A 1. You can't out-scale a determined abuser — they'll just hog the bigger arena. " +
                        "Capacity isn't a substitute for fairness rules." },
                new Choice { Points = 2,
                    Text = "Block that one fan's IP address entirely.",
                    Explanation = "A reactive 2 — it stops today's hog, but it's whack-a-mole (IPs rotate) and can " +
                        "ban innocent people behind shared IPs. Rate limits are the durable rule." },
                new Choice { Points = 0,
                    Text = "Let the fastest fan take as many shots as they can grab.",
                    Explanation = "Turnover. 'Whoever grabs the ball wins' is exactly the abuse you're trying to stop." },
            }
        },

        // ---------------------------------------------------------------- 10
        new Scenario
        {
            Slug = "championship-defense",
            Round = 10,
            Stage = "Finals",
            Concept = "Monolith vs Microservices",
            OpponentTeam = "The Dynasty",
            Title = "Game 7: Specialists or a Do-It-All Star?",
            Situation =
                "It's Game 7. Your codebase is one do-everything superstar (a monolith) who handles scoring, " +
                "defense, rebounding, and coaching all by himself. When he tweaks a hamstring (one module breaks), " +
                "the WHOLE team is benched, and you can't sub in fresh legs for just the tired skill. The Dynasty " +
                "across the court fields specialists who can each be swapped independently.",
            Prompt = "For a large, fast-moving team that must scale and ship constantly, how do you structure it?",
            LearnMore =
                "A MONOLITH is one player who does everything — simple to start, easy to coordinate, but everything " +
                "is coupled: one injury benches the whole skillset and you must scale the entire body to scale one " +
                "skill. MICROSERVICES field specialists (independent services) that deploy, scale, and fail " +
                "independently — but coordinating many players adds real complexity (network calls, data " +
                "consistency, ops overhead). The pro answer: monoliths are great early; split into services when " +
                "team size and scale demand it. There's no single right answer — it's a tradeoff.",
            Choices = new()
            {
                new Choice { Points = 3, IsBest = true,
                    Text = "Split into independent services so each can be scaled, deployed, and fail on its own — " +
                        "while accepting the added coordination cost.",
                    Explanation = "Champion's mindset. For a large team shipping constantly, specialists " +
                        "(microservices) that scale and fail independently win Game 7 — as long as you respect the " +
                        "coordination overhead. Naming that tradeoff is the whole point." },
                new Choice { Points = 2,
                    Text = "Keep the monolith but invest heavily in testing, modular boundaries, and CI/CD.",
                    Explanation = "A strong, underrated 2. A well-structured monolith beats a tangle of premature " +
                        "microservices — many great teams stay monolithic on purpose. Right call until scale forces a split." },
                new Choice { Points = 1,
                    Text = "Split into microservices immediately for every tiny feature, no matter the team size.",
                    Explanation = "A 1. Microservices everywhere from day one buries a small team in network calls " +
                        "and ops overhead — distributed complexity with none of the payoff yet. Right idea, wrong timing." },
                new Choice { Points = 0,
                    Text = "There's one universally correct architecture and you just pick it.",
                    Explanation = "Turnover. The senior answer is always 'it depends on scale, team, and tradeoffs.' " +
                        "Anyone selling a silver bullet just got crossed over." },
            }
        },
    };
}
