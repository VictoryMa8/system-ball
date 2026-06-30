import { defineStore } from 'pinia'
import { api, type Profile } from '../api'

const HANDLE_KEY = 'systemball.handle'

// Holds the local coach profile. The handle persists to localStorage so the
// player keeps their progress across refreshes (local progress, no real auth).
export const useGameStore = defineStore('game', {
  state: () => ({
    profile: null as Profile | null,
    loading: false,
    error: '' as string,
  }),
  getters: {
    signedIn: (s) => s.profile !== null,
    handle: (s) => s.profile?.handle ?? '',
  },
  actions: {
    async signIn(handle: string) {
      this.loading = true
      this.error = ''
      try {
        this.profile = await api.createProfile(handle)
        localStorage.setItem(HANDLE_KEY, this.profile.handle)
      } catch (e: any) {
        this.error = e.message ?? 'Could not start a season.'
        throw e
      } finally {
        this.loading = false
      }
    },
    async restore() {
      const saved = localStorage.getItem(HANDLE_KEY)
      if (!saved) return
      try {
        this.profile = await api.getProfile(saved)
      } catch {
        localStorage.removeItem(HANDLE_KEY)
      }
    },
    async refresh() {
      if (!this.profile) return
      try {
        this.profile = await api.getProfile(this.profile.handle)
      } catch { /* ignore */ }
    },
    setProfile(p: Profile) {
      this.profile = p
    },
    signOut() {
      this.profile = null
      localStorage.removeItem(HANDLE_KEY)
    },
  },
})
