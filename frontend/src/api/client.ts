export type ApiResponse<T> = {
  success: boolean
  message: string
  data?: T
  errors?: unknown
}

export type AuthUser = {
  id: number
  displayName: string
  email: string
  jobTitle: string
}

export type LoginResult = {
  token: string
  expiresAtUtc: string
  user: AuthUser
}

const TOKEN_KEY = 'ep.auth.token'

export function getToken(): string | null {
  return localStorage.getItem(TOKEN_KEY)
}

export function setToken(token: string | null) {
  if (token) localStorage.setItem(TOKEN_KEY, token)
  else localStorage.removeItem(TOKEN_KEY)
}

async function request<T>(path: string, init: RequestInit = {}): Promise<ApiResponse<T>> {
  const headers = new Headers(init.headers)
  headers.set('Accept', 'application/json')
  if (init.body && !headers.has('Content-Type')) {
    headers.set('Content-Type', 'application/json')
  }
  const token = getToken()
  if (token) headers.set('Authorization', `Bearer ${token}`)

  const res = await fetch(path, { ...init, headers })
  const payload = (await res.json()) as ApiResponse<T>
  if (!res.ok) {
    throw new Error(payload.message || `HTTP ${res.status}`)
  }
  return payload
}

export function login(email: string, password: string) {
  return request<LoginResult>('/api/auth/login', {
    method: 'POST',
    body: JSON.stringify({ email, password }),
  })
}

export function me() {
  return request<AuthUser>('/api/auth/me')
}
