<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useRouter } from 'vue-router'
import { api, type ScenarioPlay, type AnswerResult } from '../api'
import { useGameStore } from '../stores/game'

const props = defineProps<{ slug: string }>()
const game = useGameStore()
const router = useRouter()

const scenario = ref<ScenarioPlay | null>(null)
const result = ref<AnswerResult | null>(null)
const selected = ref<number | null>(null)
const submitting = ref(false)
const loading = ref(true)
const err = ref('')
const nextSlug = ref<string | null>(null)

const resultByChoice = computed(() => {
  const map = new Map<number, AnswerResult['choices'][number]>()
  result.value?.choices.forEach((c) => map.set(c.id, c))
  return map
})

onMounted(load)

async function load() {
  if (!game.signedIn) { router.replace('/'); return }
  loading.value = true
  result.value = null
  selected.value = null
  try {
    scenario.value = await api.getScenario(props.slug, game.handle)
  } catch (e: any) {
    err.value = e.message
  } finally {
    loading.value = false
  }
}

async function submit() {
  if (selected.value === null || !scenario.value) return
  submitting.value = true
  err.value = ''
  try {
    result.value = await api.answer(props.slug, game.handle, selected.value)
    game.setProfile(result.value.profile)
    // find the next game in the schedule
    const sched = await api.getSchedule(game.handle)
    const idx = sched.findIndex((s) => s.slug === props.slug)
    const next = sched.slice(idx + 1).find((s) => !s.locked)
    nextSlug.value = next?.slug ?? null
  } catch (e: any) {
    err.value = e.message
  } finally {
    submitting.value = false
  }
}

function shotName(pts: number) {
  return pts >= 3 ? 'THREE-POINTER! 🎯' : pts === 2 ? 'Two points 🏀' : pts === 1 ? 'Tough one off the rim' : 'Turnover 🙈'
}

function goNext() {
  if (nextSlug.value) router.push(`/play/${nextSlug.value}`)
  else router.push('/season')
}
</script>

<template>
  <div class="container play">
    <button class="btn-ghost back" @click="router.push('/season')">← Schedule</button>

    <p v-if="err" class="error">{{ err }}</p>
    <p v-if="loading" class="muted center">Walking the dog up the court…</p>

    <div v-if="scenario?.locked" class="panel center locked-panel">
      <h2>🔒 This game is locked</h2>
      <p class="muted">Win your earlier games first — the season unlocks one matchup at a time.</p>
      <button class="btn-primary" @click="router.push('/season')">Back to schedule</button>
    </div>

    <div v-else-if="scenario" class="game">
      <header class="matchup panel">
        <div class="matchup-tags">
          <span class="tag stage">{{ scenario.stage }} · Game {{ scenario.round }}</span>
          <span class="tag concept">{{ scenario.concept }}</span>
        </div>
        <h1>{{ scenario.title }}</h1>
        <div class="vs-line">You <span class="vs-x">vs</span> <strong>{{ scenario.opponentTeam }}</strong></div>
        <p class="situation">{{ scenario.situation }}</p>
        <p class="prompt">{{ scenario.prompt }}</p>
      </header>

      <!-- choices -->
      <div class="choices">
        <button
          v-for="c in scenario.choices"
          :key="c.id"
          class="choice"
          :class="{
            picked: selected === c.id && !result,
            chosen: resultByChoice.get(c.id)?.chosen,
            best: result && resultByChoice.get(c.id)?.isBest,
            revealed: !!result,
          }"
          :disabled="!!result"
          @click="selected = c.id"
        >
          <div class="choice-main">
            <span class="bullet"></span>
            <span class="choice-text">{{ c.text }}</span>
            <span v-if="result" class="pts" :class="`p${resultByChoice.get(c.id)?.points}`">
              +{{ resultByChoice.get(c.id)?.points }}
            </span>
          </div>
          <p v-if="result" class="explanation">{{ resultByChoice.get(c.id)?.explanation }}</p>
        </button>
      </div>

      <div v-if="!result" class="actions">
        <button class="btn-primary" :disabled="selected === null || submitting" @click="submit">
          {{ submitting ? 'Shooting…' : 'Take the shot' }}
        </button>
      </div>

      <!-- result -->
      <Transition name="fade">
        <section v-if="result" class="result panel" :class="{ win: result.isWin, loss: !result.isWin }">
          <div class="verdict">
            <span class="big">{{ shotName(result.pointsEarned) }}</span>
            <span class="wl">{{ result.isWin ? 'GAME WON' : 'GAME LOST' }}</span>
          </div>
          <div class="learn">
            <h3>🧠 The system-design takeaway</h3>
            <p>{{ result.learnMore }}</p>
          </div>
          <div class="result-foot">
            <span class="newrec">Season record: <strong>{{ result.profile.record }}</strong> · {{ result.profile.totalPoints }} pts</span>
            <button class="btn-primary" @click="goNext">
              {{ nextSlug ? 'Next game →' : 'Finish season →' }}
            </button>
          </div>
        </section>
      </Transition>
    </div>
  </div>
</template>

<style scoped>
.play { display: flex; flex-direction: column; gap: 1.1rem; }
.back { align-self: flex-start; }

.matchup h1 { margin: 0.5rem 0 0.3rem; font-size: 1.7rem; letter-spacing: -0.02em; }
.matchup-tags { display: flex; gap: 0.5rem; flex-wrap: wrap; }
.vs-line { font-size: 1rem; color: #5d6470; margin-bottom: 0.9rem; }
.vs-x { color: var(--ball-dark); font-weight: 800; margin: 0 0.2rem; }
.situation { font-size: 1.05rem; line-height: 1.55; color: #2c3346; }
.prompt { font-weight: 800; font-size: 1.12rem; margin-top: 1rem; color: var(--ink); }

.choices { display: flex; flex-direction: column; gap: 0.7rem; }
.choice {
  text-align: left;
  background: var(--paper);
  border: 2px solid transparent;
  border-radius: 14px;
  padding: 1rem 1.1rem;
  box-shadow: var(--shadow);
  color: var(--ink);
  display: flex; flex-direction: column; gap: 0.4rem;
}
.choice:not(:disabled):hover { border-color: var(--ball); transform: translateX(2px); }
.choice.picked { border-color: var(--ball); background: #fff3ea; }
.choice-main { display: flex; align-items: center; gap: 0.8rem; }
.bullet { width: 16px; height: 16px; border-radius: 50%; border: 3px solid var(--ball); flex: none; }
.choice.picked .bullet, .choice.chosen .bullet { background: var(--ball); }
.choice-text { flex: 1; font-weight: 600; line-height: 1.35; }

.pts { font-weight: 900; font-variant-numeric: tabular-nums; border-radius: 999px; padding: 0.1rem 0.6rem; font-size: 0.9rem; }
.pts.p3 { background: var(--win); color: white; }
.pts.p2 { background: #7fb069; color: white; }
.pts.p1 { background: var(--gold); color: #5a4a00; }
.pts.p0 { background: var(--loss); color: white; }

.choice.revealed { opacity: 0.78; }
.choice.best { border-color: var(--win); opacity: 1; background: #f0faf2; }
.choice.chosen { opacity: 1; border-color: var(--ink); }
.choice.chosen.best { border-color: var(--win); }
.explanation { margin: 0 0 0 2.4rem; font-size: 0.92rem; color: #4a5160; line-height: 1.45; }

.actions { display: flex; justify-content: flex-end; }

.result { border-top: 5px solid var(--win); }
.result.loss { border-top-color: var(--loss); }
.verdict { display: flex; align-items: baseline; gap: 1rem; flex-wrap: wrap; }
.verdict .big { font-size: 1.5rem; font-weight: 900; }
.verdict .wl { font-weight: 900; letter-spacing: 0.08em; padding: 0.2rem 0.7rem; border-radius: 999px; background: var(--win); color: white; }
.result.loss .verdict .wl { background: var(--loss); }
.learn { margin-top: 1rem; background: rgba(20,33,61,0.05); border-radius: 12px; padding: 1rem 1.2rem; }
.learn h3 { margin: 0 0 0.5rem; }
.learn p { margin: 0; line-height: 1.55; color: #2c3346; }
.result-foot { display: flex; justify-content: space-between; align-items: center; margin-top: 1.2rem; flex-wrap: wrap; gap: 0.8rem; }
.newrec { color: #5d6470; }

@media (max-width: 520px) {
  .explanation { margin-left: 0; }
  .result-foot { flex-direction: column; align-items: stretch; }
}
</style>
