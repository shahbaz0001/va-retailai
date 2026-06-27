export type AuthState = {
  accessToken: string | null
  roles: string[]
  username: string | null
}

const KEY = 'carservice.auth'

export function loadAuth(): AuthState {
  try {
    const raw = localStorage.getItem(KEY)
    if (!raw) return { accessToken: null, roles: [], username: null }
    return JSON.parse(raw) as AuthState
  } catch {
    return { accessToken: null, roles: [], username: null }
  }
}

export function saveAuth(state: AuthState) {
  localStorage.setItem(KEY, JSON.stringify(state))
}

export function clearAuth() {
  localStorage.removeItem(KEY)
}

