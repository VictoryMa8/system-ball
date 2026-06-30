<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { api, type LeaderboardEntry } from '../api'
import { useGameStore } from '../stores/game'

const game = useGameStore()
const board = ref<LeaderboardEntry[]>([])
const loading = ref(true)
const err = ref('')

onMounted(async () => {
  try {
    board.value = await api.leaderboard()
  } catch (e: any) {
    err.value = e.message
  } finally {
    loading.value = false
  }
})

function medal(rank: number) {
  return rank === 1 ? '🏆' : rank === 2 ? '🥈' : rank === 3 ? '🥉' : `#${rank}`
}
</script>

<template>
  <div class="container standings">
    <h1>League Standings</h1>
    <p class="muted">Ranked by games won, then total points scored.</p>

    <p v-if="err" class="error">{{ err }}</p>
    <p v-if="loading" class="muted center">Tallying the box scores…</p>

    <div v-else-if="board.length" class="panel table">
      <div class="row header">
        <span class="rk">Rank</span>
        <span class="coach">Coach</span>
        <span class="num">W</span>
        <span class="num">GP</span>
        <span class="num">PTS</span>
      </div>
      <div
        v-for="e in board"
        :key="e.handle"
        class="row"
        :class="{ me: e.handle === game.handle }"
      >
        <span class="rk">{{ medal(e.rank) }}</span>
        <span class="coach">{{ e.handle }}<span v-if="e.handle === game.handle" class="you">you</span></span>
        <span class="num win-n">{{ e.wins }}</span>
        <span class="num">{{ e.gamesPlayed }}</span>
        <span class="num pts-n">{{ e.totalPoints }}</span>
      </div>
    </div>

    <div v-else class="panel center empty">
      <p>No games played yet. Be the first coach on the board!</p>
    </div>
  </div>
</template>

<style scoped>
.standings { display: flex; flex-direction: column; gap: 0.6rem; }
.standings h1 { color: var(--line); margin: 0; }
.standings .muted { color: rgba(244,237,224,0.7); margin: 0 0 0.6rem; }

.table { padding: 0.5rem; }
.row {
  display: grid;
  grid-template-columns: 64px 1fr 56px 56px 64px;
  align-items: center;
  padding: 0.75rem 0.9rem;
  border-radius: 10px;
}
.row.header { font-size: 0.78rem; text-transform: uppercase; letter-spacing: 0.06em; color: #8a8170; font-weight: 800; }
.row:not(.header):nth-child(even) { background: rgba(20,33,61,0.04); }
.row.me { background: rgba(238,103,48,0.14); outline: 2px solid var(--ball); }
.rk { font-weight: 800; }
.coach { font-weight: 700; display: flex; align-items: center; gap: 0.5rem; }
.you { font-size: 0.65rem; background: var(--ball); color: white; border-radius: 999px; padding: 0.1rem 0.45rem; letter-spacing: 0.05em; }
.num { text-align: right; font-variant-numeric: tabular-nums; font-weight: 700; }
.win-n { color: var(--win); }
.pts-n { color: var(--ball-dark); }
.empty { color: #5d6470; }
</style>
