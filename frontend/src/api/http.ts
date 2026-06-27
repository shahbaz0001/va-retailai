import axios from 'axios'
import { loadAuth } from '../features/auth/authStore'

export const http = axios.create({
  baseURL: "https://service-api.scanfeast.in",
})

http.interceptors.request.use((config: any) => {
  const auth = loadAuth()
  if (auth.accessToken) {
    config.headers = config.headers ?? {}
    config.headers.Authorization = `Bearer ${auth.accessToken}`
  }
  return config
})

