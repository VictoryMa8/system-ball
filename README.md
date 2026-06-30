# 🏀 System Ball

**Learn system design by playing basketball.** Every distributed-systems concept is
re-framed as a basketball problem: load balancing is rotating a deep bench, caching is
memorizing the playbook, sharding is splitting the league across locker rooms. You coach
a team through a 10-game season, picking the best architectural "play" each game and
getting scored like a real possession (best answer = 3-pointer, turnover = 0).

## Gameplay

- Enter a **coach name** (local profile — no password). Progress is saved server-side.
- Play through the **Road to the Championship**: 10 scenarios, each teaching one core concept.
- Each game gives you a basketball situation and 4 plays. Pick one, **take the shot**, and
  see all four explained with point values. Score 2+ and you win the game.
- Games unlock one at a time. Climb the **standings** by wins, then total points.

### What you'll learn (core concepts)

| Game | Concept | Basketball analogy |
|------|---------|--------------------|
| 1 | Load Balancing | Rotate a deep bench so no server plays all 48 minutes |
| 2 | Caching | Memorize the hot plays instead of re-reading the binder |
| 3 | Replication & Failover | Backups who know every play — next man up |
| 4 | Vertical vs Horizontal Scaling | One superstar vs. a deep roster |
| 5 | Database Indexing | The alphabetized scouting report |
| 6 | Message Queues / Async | Review the film after the game, not mid-possession |
| 7 | CDN | A home court in every city to kill the commute |
| 8 | Sharding | Split the league across multiple locker rooms |
| 9 | Rate Limiting | The shot clock — fair touches for every fan |
| 10 | Monolith vs Microservices | A do-it-all star vs. independent specialists |

## Architecture

The stack itself mirrors a few of the concepts it teaches:

```
┌─────────────────┐      HTTP/JSON       ┌──────────────────────┐      EF Core      ┌────────────┐
│  Vue 3 + Vite   │  ───────────────────▶│  ASP.NET Core (C#)   │ ─────────────────▶│  Postgres  │
│  (frontend)     │   GET/POST /api/*    │  Minimal API         │   Npgsql          │  (Docker)  │
│  Pinia + Router │ ◀─────────────────── │  EF Core + Seed data │ ◀───────────────  │            │
└─────────────────┘                      └──────────────────────┘                   └────────────┘
   localhost:5173                            localhost:5101                            localhost:5433
```

- **Frontend** — Vue 3 (Composition API + `<script setup>`), Vite, Pinia (state), Vue Router.
  The coach handle persists in `localStorage`; all game data comes from the API.
- **Backend** — ASP.NET Core minimal API. EF Core with the Npgsql provider. The answer key
  (which play is best, point values, explanations) is **never sent to the client until you
  answer** — the play view returns choices with text only.
- **Database** — Postgres in Docker. Schema is created on startup (`EnsureCreated`) and the
  10-game season is seeded idempotently.

### Project layout

```
system-ball/
├── docker-compose.yml        # Postgres on host port 5433
├── backend/                  # ASP.NET Core Web API
│   ├── Models/               # Scenario, Choice, Profile, Attempt
│   ├── Data/                 # AppDbContext + SeedData (all game content)
│   ├── Dtos/                 # API request/response shapes
│   └── Program.cs            # EF wiring, CORS, all endpoints
└── frontend/                 # Vue 3 + Vite
    └── src/
        ├── api.ts            # typed API client
        ├── stores/game.ts    # Pinia store (profile)
        ├── router.ts
        └── views/            # Home, Season, Play, Standings
```

## Running it locally

**Prerequisites:** .NET 10 SDK, Node 20+, Docker.

```bash
# 1. Start Postgres
docker compose up -d

# 2. Start the API (http://localhost:5101) — creates schema + seeds on first run
cd backend
dotnet run

# 3. Start the frontend (http://localhost:5173) in a second terminal
cd frontend
npm install
npm run dev
```

Then open **http://localhost:5173** and start your season.

> The backend reads its connection string from `backend/appsettings.json`
> (`Host=localhost;Port=5433`). The CDN-port mismatch with the default 5432 is intentional —
> host port 5432 was already in use, so the container maps to **5433**.

## API reference

| Method | Route | Purpose |
|--------|-------|---------|
| `POST` | `/api/profiles` | Create or fetch a coach by handle |
| `GET`  | `/api/profiles/{handle}` | Profile + record + standing |
| `GET`  | `/api/scenarios?handle=` | Season schedule with lock/answered state |
| `GET`  | `/api/scenarios/{slug}?handle=` | Play view (answer key hidden) |
| `POST` | `/api/scenarios/{slug}/answer` | Submit a play, reveal the full breakdown |
| `GET`  | `/api/leaderboard` | Top 10 coaches |

## Notes & ideas for extension

- **No real auth** — a handle is a lightweight local profile, as scoped. Swapping in real
  auth would be a natural next "game."
- Add a **shot clock** (timed answers) for a rate-limiting-flavored hard mode.
- Add more seasons (consistency models, CAP theorem, observability) for interview-prep depth.
