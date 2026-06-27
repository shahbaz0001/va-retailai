import { http } from '../../api/http'

export type LoginRequest = {
  usernameOrEmail: string
  password: string
}

export type AuthResponse = {
  accessToken: string
  expiresAtUtc: string
  userId: string
  username: string
  roles: string[]
}

export async function login(req: LoginRequest): Promise<AuthResponse> {
  const { data } = await http.post<AuthResponse>('/auth/login', req)
  return data
}

