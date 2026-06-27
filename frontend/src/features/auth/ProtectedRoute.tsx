import { Navigate, useNavigate } from 'react-router-dom'
import { loadAuth, clearAuth } from './authStore'
import { useEffect } from 'react'
import { http } from '../../api/http'

export function ProtectedRoute(props: { children: React.ReactNode }) {
  const auth = loadAuth()
  const navigate = useNavigate()

  useEffect(() => {
    if (auth.accessToken) {
      http.get('/auth/me').catch(() => {
        clearAuth()
        navigate('/login', { replace: true })
      })
    }
  }, [auth.accessToken, navigate])

  if (!auth.accessToken) return <Navigate to="/login" replace />
  return <>{props.children}</>
}
