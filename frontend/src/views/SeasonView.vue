<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useRouter } from 'vue-router'
import { api, type ScenarioSummary } from '../api'
import { useGameStore } from '../stores/game'

const game = useGameStore()
const router = useRouter()
const schedule = ref<ScenarioSummary[]>([])
const loading = ref(true)
const err = ref('')

const answered = computed(() => schedule.value.filter((s) => s.answered).length)
const progressPct = computed(() =>
  schedule.value.length ? Math.round((answered.value / schedule.value.length) * 100) : 0,
)

onMounted(async () => {
  if (!game.signedIn) {
    router.replace('/')
    return
  }
  try {
    schedule.value = await api.getSchedule(game.handle)
    await game.refresh()
  } catch (e: any) {
    err.value = e.message
  } finally {
    loading.value = false
  }
})

function open(s: ScenarioSummary) {
  if (s.locked) return
  router.push(`/play/${s.slug}`)
}

function shotLabel(pts: number | null) {
  if (pts === null) return ''
  return pts >= 3 ? '3PT' : pts === 2 ? '2PT' : pts === 1 ? '1PT' : 'TO'
}
</script>

<template>
  <div class="container season">
    <div class="head">
      <div>
        <h1>Road to the Championship</h1>
        <p class="muted">{{ game.profile?.standing }}</p>
      </div>
      <div class="record-badge">
        <span class="rec">{{ game.profile?.record }}</span>
        <span class="lbl">W – L</span>
      </div>
    </div>

    <div class="progress-wrap">
      <div class="progress"><div class="bar" :style="{ width: progressPct + '%' }"></div></div>
      <span class="progress-lbl">{{ answered }} / {{ schedule.length }} games played</span>
    </div>

    <p v-if="err" class="error">{{ err }}</p>
    <p v-if="loading" class="muted center">Loading the schedule…</p>

    <div class="grid">
      <button
        v-for="s in schedule"
        :key="s.slug"
        class="game-card"
        :class="{ locked: s.locked, answered: s.answered, win: s.isWin === true, loss: s.isWin === false }"
        :disabled="s.locked"
        @click="open(s)"
      >
        <div class="card-top">
          <span class="round">Game {{ s.round }}</span>
          <span class="tag stage">{{ s.stage }}</span>
        </div>
        <h3>{{ s.title }}</h3>
        <div class="vs">vs <strong>{{ s.opponentTeam }}</strong></div>
        <div class="card-foot">
          <span class="tag concept">{{ s.concept }}</span>
          <span v-if="s.locked" class="status">🔒 Locked</span>
          <span v-else-if="s.answered" class="status" :class="{ w: s.isWin, l: !s.isWin }">
            {{ s.isWin ? 'W' : 'L' }} · {{ shotLabel(s.pointsEarned) }}
          </span>
          <span v-else class="status play">▶ Play</span>
        </div>
      </button>
    </div>
  </div>
</template>

<style scoped>
.season { display: flex; flex-direction: column; gap: 1.2rem; }
.head { display: flex; justify-content: space-between; align-items: flex-end; color: var(--line); }
.head h1 { margin: 0 0 0.2rem; letter-spacing: -0.02em; }
.head .muted { color: rgba(244,237,224,0.7); margin: 0; }

.record-badge { text-align: center; background: #0d1526; border: 1px solid rgba(255,255,255,0.14); border-radius: 14px; padding: 0.5rem 1rem; }
.record-badge .rec { display: block; font-size: 1.6rem; font-weight: 900; color: var(--gold); font-variant-numeric: tabular-nums; }
.record-badge .lbl { font-size: 0.7rem; letter-spacing: 0.15em; color: rgba(244,237,224,0.6); }

.progress-wrap { display: flex; align-items: center; gap: 0.8rem; }
.progress { flex: 1; height: 12px; background: rgba(0,0,0,0.3); border-radius: 999px; overflow: hidden; border: 1px solid rgba(255,255,255,0.1); }
.progress .bar { height: 100%; background: linear-gradient(90deg, var(--ball), var(--gold)); transition: width 0.4s ease; }
.progress-lbl { color: var(--line); font-size: 0.85rem; white-space: nowrap; }

.grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(260px, 1fr)); gap: 1rem; }
.game-card {
  text-align: left;
  background: var(--paper);
  border-radius: var(--radius);
  padding: 1.1rem 1.2rem;
  box-shadow: var(--shadow);
  border: none;
  border-top: 4px solid var(--ball);
  display: flex; flex-direction: column; gap: 0.55rem;
  color: var(--ink);
}
.game-card:not(.locked):hover { transform: translateY(-3px); box-shadow: 0 14px 34px rgba(0,0,0,0.32); }
.game-card.locked { filter: grayscale(0.7); opacity: 0.6; border-top-color: #99a; }
.game-card.win { border-top-color: var(--win); }
.game-card.loss { border-top-color: var(--loss); }

.card-top { display: flex; justify-content: space-between; align-items: center; }
.round { font-weight: 800; font-size: 0.8rem; color: #8a8170; letter-spacing: 0.05em; }
.game-card h3 { margin: 0; font-size: 1.12rem; line-height: 1.2; }
.vs { font-size: 0.9rem; color: #5d6470; }
.card-foot { display: flex; justify-content: space-between; align-items: center; margin-top: auto; padding-top: 0.4rem; }
.status { font-weight: 800; font-size: 0.85rem; }
.status.play { color: var(--ball-dark); }
.status.w { color: var(--win); }
.status.l { color: var(--loss); }

@media (max-width: 520px) { .head { flex-direction: column; align-items: flex-start; gap: 0.8rem; } }
</style>
