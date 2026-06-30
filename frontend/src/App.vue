<script setup lang="ts">
import { onMounted } from 'vue'
import { RouterLink, RouterView } from 'vue-router'
import { useGameStore } from './stores/game'

const game = useGameStore()
onMounted(() => game.restore())
</script>

<template>
  <header class="app-header">
    <div class="container bar">
      <RouterLink to="/" class="brand">
        <span class="ball-emoji">🏀</span>
        <span>System&nbsp;Ball</span>
      </RouterLink>
      <nav class="nav">
        <RouterLink to="/season">Season</RouterLink>
        <RouterLink to="/standings">Standings</RouterLink>
        <div v-if="game.signedIn" class="scoreboard">
          <span class="who">{{ game.handle }}</span>
          <span class="rec">{{ game.profile!.record }}</span>
          <span class="pill">{{ game.profile!.totalPoints }} PTS</span>
        </div>
      </nav>
    </div>
  </header>

  <main>
    <RouterView v-slot="{ Component }">
      <Transition name="fade" mode="out-in">
        <component :is="Component" />
      </Transition>
    </RouterView>
  </main>
</template>
