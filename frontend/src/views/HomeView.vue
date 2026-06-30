<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useGameStore } from '../stores/game'

const game = useGameStore()
const router = useRouter()
const handle = ref(game.handle)

async function start() {
  const name = handle.value.trim()
  if (name.length < 2) {
    game.error = 'Pick a coach name with at least 2 characters.'
    return
  }
  try {
    await game.signIn(name)
    router.push('/season')
  } catch { /* error shown via store */ }
}

const concepts = [
  ['Load Balancing', 'Rotate a deep bench so no server plays all 48 minutes.'],
  ['Caching', 'Memorize the hot plays instead of re-reading the binder.'],
  ['Replication', 'Backups who know every play — next man up.'],
  ['Sharding', 'Split the league across multiple locker rooms.'],
  ['Message Queues', 'Review the film after the game, not mid-possession.'],
  ['CDN', 'A home court in every city to kill the commute.'],
]
</script>

<template>
  <div class="container home">
    <section class="hero panel">
      <div class="hero-copy">
        <span class="tag concept">Learn system design · by hooping</span>
        <h1>Coach your way to a <span class="hl">distributed systems</span> championship.</h1>
        <p class="lede">
          Every system-design concept is a basketball problem. Run the rotation, beat the
          traffic spikes, and win Game 7 — picking the best architecture is just picking the
          right play.
        </p>

        <form class="signin" @submit.prevent="start">
          <input
            v-model="handle"
            class="handle-input"
            type="text"
            maxlength="24"
            placeholder="Your coach name (e.g. coach_steph)"
            aria-label="Coach name"
          />
          <button class="btn-primary" :disabled="game.loading">
            {{ game.loading ? 'Tipping off…' : game.signedIn ? 'Back to the bench' : 'Start the season' }}
          </button>
        </form>
        <p v-if="game.error" class="error">{{ game.error }}</p>
        <p class="muted small">No password — your coach name keeps your progress on this server.</p>
      </div>

      <div class="hero-court" aria-hidden="true">
        <div class="court">
          <div class="key"></div>
          <div class="circle"></div>
          <div class="hoop">🏀</div>
        </div>
      </div>
    </section>

    <section class="concepts">
      <h2 class="section-title">What you'll learn this season</h2>
      <div class="concept-grid">
        <div v-for="[name, blurb] in concepts" :key="name" class="concept-card">
          <h3>{{ name }}</h3>
          <p>{{ blurb }}</p>
        </div>
      </div>
    </section>
  </div>
</template>

<style scoped>
.home { display: flex; flex-direction: column; gap: 2.5rem; }

.hero { display: grid; grid-template-columns: 1.3fr 0.9fr; gap: 1.5rem; align-items: center; }
.hero-copy h1 { font-size: 2.4rem; line-height: 1.08; margin: 0.8rem 0; letter-spacing: -0.03em; }
.hl { color: var(--ball-dark); }
.lede { font-size: 1.08rem; color: #3a4254; line-height: 1.5; }

.signin { display: flex; gap: 0.6rem; margin-top: 1.4rem; flex-wrap: wrap; }
.handle-input {
  flex: 1 1 240px;
  padding: 0.85rem 1.1rem;
  border-radius: 999px;
  border: 2px solid #e0d6c5;
  font-size: 1rem;
  outline: none;
  background: white;
}
.handle-input:focus { border-color: var(--ball); }
.small { font-size: 0.82rem; margin-top: 0.7rem; }

.hero-court { display: flex; justify-content: center; }
.court {
  position: relative;
  width: 230px; height: 230px;
  background: repeating-linear-gradient(90deg, var(--court) 0 18px, var(--court-dark) 18px 20px);
  border-radius: 18px;
  border: 4px solid var(--line);
  box-shadow: inset 0 0 0 2px rgba(0,0,0,0.1);
  overflow: hidden;
}
.court .key {
  position: absolute; left: 50%; top: 0; transform: translateX(-50%);
  width: 84px; height: 110px; border: 3px solid var(--line); border-top: none;
  background: rgba(238,103,48,0.18);
}
.court .circle {
  position: absolute; left: 50%; top: 110px; transform: translate(-50%, -50%);
  width: 70px; height: 70px; border: 3px solid var(--line); border-radius: 50%;
}
.court .hoop { position: absolute; left: 50%; top: 10px; transform: translateX(-50%); font-size: 1.6rem; animation: bounce 2.4s ease-in-out infinite; }
@keyframes bounce { 0%,100% { top: 8px; } 50% { top: 20px; } }

.section-title { color: var(--line); margin-bottom: 1rem; }
.concept-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(220px, 1fr)); gap: 1rem; }
.concept-card {
  background: var(--paper); border-radius: 14px; padding: 1.1rem 1.2rem;
  box-shadow: var(--shadow); border-left: 4px solid var(--ball);
}
.concept-card h3 { margin: 0 0 0.35rem; font-size: 1.05rem; }
.concept-card p { margin: 0; color: #5d6470; font-size: 0.92rem; line-height: 1.4; }

@media (max-width: 760px) {
  .hero { grid-template-columns: 1fr; }
  .hero-court { display: none; }
  .hero-copy h1 { font-size: 1.9rem; }
}
</style>
