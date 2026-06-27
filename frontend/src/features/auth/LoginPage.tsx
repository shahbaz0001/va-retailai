import { useForm } from 'react-hook-form'
import { useNavigate } from 'react-router-dom'
import { login } from './authApi'
import { saveAuth } from './authStore'
import { useEnterAsTab } from '../../hooks/useEnterAsTab'
import { Wrench, User, Lock } from 'lucide-react'

type FormValues = {
  usernameOrEmail: string
  password: string
}

export function LoginPage() {
  const navigate = useNavigate()
  const onKeyDown = useEnterAsTab()
  const { register, handleSubmit } = useForm<FormValues>({
    defaultValues: { usernameOrEmail: 'manager', password: 'Manager@123' },
  })

  const onSubmit = async (values: FormValues) => {
    const res = await login(values)
    saveAuth({ accessToken: res.accessToken, roles: res.roles, username: res.username })
    navigate('/', { replace: true })
  }

  return (
    <div className="login-page">
      {/* Left hero panel */}
      <div className="login-hero">
        <div className="login-hero-content">
          <div className="login-hero-icon">
            <Wrench />
          </div>
          <h1>CarService ERP</h1>
          <p>
            Streamline your vehicle service operations with our modern management platform.
            Track bookings, manage customers, and grow your business.
          </p>
        </div>
      </div>

      {/* Right form panel */}
      <div className="login-form-side">
        <div className="login-form-container">
          <h2 className="login-form-title">Welcome back</h2>
          <p className="login-form-subtitle">Enter your credentials to access your account</p>

          <form className="login-form" onSubmit={handleSubmit(onSubmit)} onKeyDown={onKeyDown}>
            <div className="input-group">
              <label className="input-label" htmlFor="login-username">Username / Email</label>
              <div className="input-icon-wrapper">
                <User className="input-icon" />
                <input
                  id="login-username"
                  className="input"
                  autoFocus
                  placeholder="Enter your username"
                  {...register('usernameOrEmail', { required: true })}
                />
              </div>
            </div>

            <div className="input-group">
              <label className="input-label" htmlFor="login-password">Password</label>
              <div className="input-icon-wrapper">
                <Lock className="input-icon" />
                <input
                  id="login-password"
                  className="input"
                  type="password"
                  placeholder="Enter your password"
                  {...register('password', { required: true })}
                />
              </div>
            </div>

            <button type="submit" className="btn btn-primary">
              Sign in
            </button>
          </form>
        </div>
      </div>
    </div>
  )
}
