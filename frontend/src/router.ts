import { createRouter, createWebHistory } from 'vue-router'
import HomeView from './views/HomeView.vue'
import SeasonView from './views/SeasonView.vue'
import PlayView from './views/PlayView.vue'
import StandingsView from './views/StandingsView.vue'

export const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', name: 'home', component: HomeView },
    { path: '/season', name: 'season', component: SeasonView },
    { path: '/play/:slug', name: 'play', component: PlayView, props: true },
    { path: '/standings', name: 'standings', component: StandingsView },
  ],
  scrollBehavior: () => ({ top: 0 }),
})
