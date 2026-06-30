// Thin client for the System Ball backend.
const BASE = import.meta.env.VITE_API_BASE ?? 'http://localhost:5101'

export interface Profile {
  handle: string
  gamesPlayed: number
  wins: number
  losses: number
  totalPoints: number
  totalScenarios: number
  record: string
  standing: string
}

export interface ScenarioSummary {
  slug: string
  round: number
  stage: string
  concept: string
  opponentTeam: string
  title: string
  answered: boolean
  locked: boolean
  pointsEarned: number | null
  isWin: boolean | null
}

export interface ChoicePlay {
  id: number
  text: string
}

export interface ScenarioPlay {
  slug: string
  round: number
  stage: string
  concept: string
  opponentTeam: string
  title: string
  situation: string
  prompt: string
  locked: boolean
  choices: ChoicePlay[]
}

export interface ChoiceResult {
  id: number
  text: string
  points: number
  isBest: boolean
  explanation: string
  chosen: boolean
}

export interface AnswerResult {
  pointsEarned: number
  isWin: boolean
  isBest: boolean
  learnMore: string
  choices: ChoiceResult[]
  profile: Profile
}

export interface LeaderboardEntry {
  rank: number
  handle: string
  wins: number
  totalPoints: number
  gamesPlayed: number
}

async function req<T>(path: string, init?: RequestInit): Promise<T> {
  const res = await fetch(`${BASE}${path}`, {
    headers: { 'Content-Type': 'application/json' },
    ...init,
  })
  if (!res.ok) {
    let msg = `Request failed (${res.status})`
    try {
      const body = await res.json()
      if (body?.error) msg = body.error
    } catch { /* ignore */ }
    throw new Error(msg)
  }
  return res.json() as Promise<T>
}

export const api = {
  createProfile: (handle: string) =>
    req<Profile>('/api/profiles', { method: 'POST', body: JSON.stringify({ handle }) }),
  getProfile: (handle: string) =>
    req<Profile>(`/api/profiles/${encodeURIComponent(handle)}`),
  getSchedule: (handle: string) =>
    req<ScenarioSummary[]>(`/api/scenarios?handle=${encodeURIComponent(handle)}`),
  getScenario: (slug: string, handle: string) =>
    req<ScenarioPlay>(`/api/scenarios/${slug}?handle=${encodeURIComponent(handle)}`),
  answer: (slug: string, handle: string, choiceId: number) =>
    req<AnswerResult>(`/api/scenarios/${slug}/answer`, {
      method: 'POST',
      body: JSON.stringify({ handle, choiceId }),
    }),
  leaderboard: () => req<LeaderboardEntry[]>('/api/leaderboard'),
}
