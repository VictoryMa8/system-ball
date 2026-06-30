#!/usr/bin/env bash
# Bring up the full System Ball stack: Postgres, API, and frontend.
set -euo pipefail
cd "$(dirname "$0")"

echo "🏀 Starting Postgres…"
docker compose up -d
echo "⏳ Waiting for Postgres to accept connections…"
until docker exec systemball-db pg_isready -U systemball >/dev/null 2>&1; do sleep 1; done

echo "🧱 Starting API on http://localhost:5101…"
( cd backend && dotnet run ) &
API_PID=$!

echo "🎨 Starting frontend on http://localhost:5173…"
( cd frontend && npm install --silent && npm run dev ) &
WEB_PID=$!

trap 'echo; echo "Shutting down…"; kill $API_PID $WEB_PID 2>/dev/null || true' INT TERM
echo "✅ Up! Open http://localhost:5173  (Ctrl-C to stop the app servers)"
wait
