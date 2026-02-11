import { useState } from 'react'
import { useNavigate, Navigate, Link } from 'react-router-dom'
import { login, setStoredToken, getStoredToken } from '../api'

const baseButtonStyle: React.CSSProperties = {
  padding: '0.5rem 1rem',
  border: 'none',
  borderRadius: 8,
  cursor: 'pointer',
  fontSize: '0.95rem',
}

const primaryButtonStyle: React.CSSProperties = {
  ...baseButtonStyle,
  backgroundColor: '#16a34a',
  color: 'white',
}

export default function Login() {
  const [username, setUsername] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [loading, setLoading] = useState(false)
  const navigate = useNavigate()

  if (getStoredToken()) {
    return <Navigate to="/" replace />
  }

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    try {
      setError(null)
      setLoading(true)
      const res = await login(username.trim(), password)
      setStoredToken(res.token)
      navigate('/', { replace: true })
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Login failed')
    } finally {
      setLoading(false)
    }
  }

  return (
    <div
      style={{
        maxWidth: 360,
        margin: '0 auto',
        padding: '2rem',
        minHeight: '100vh',
      }}
    >
      <h1 style={{ marginBottom: '1.5rem', fontSize: '1.75rem' }}>Goal Planner - Login</h1>

      <form
        onSubmit={handleSubmit}
        style={{
          padding: '1.5rem',
          border: '1px solid #e5e7eb',
          borderRadius: 12,
          backgroundColor: '#f9fafb',
        }}
      >
        {error && (
          <p
            style={{
              color: '#dc2626',
              backgroundColor: '#fef2f2',
              padding: '0.75rem 1rem',
              borderRadius: 8,
              marginBottom: '1rem',
              fontWeight: 500,
            }}
          >
            {error}
          </p>
        )}
        <div style={{ marginBottom: '1rem' }}>
          <label htmlFor="username" style={{ display: 'block', marginBottom: 4, fontWeight: 500 }}>
            Username
          </label>
          <input
            id="username"
            type="text"
            value={username}
            onChange={(e) => setUsername(e.target.value)}
            required
            autoComplete="username"
            style={{
              width: '100%',
              padding: '0.5rem 0.75rem',
              borderRadius: 8,
              border: '1px solid #d1d5db',
            }}
          />
        </div>
        <div style={{ marginBottom: '1rem' }}>
          <label htmlFor="password" style={{ display: 'block', marginBottom: 4, fontWeight: 500 }}>
            Password
          </label>
          <input
            id="password"
            type="password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            required
            autoComplete="current-password"
            style={{
              width: '100%',
              padding: '0.5rem 0.75rem',
              borderRadius: 8,
              border: '1px solid #d1d5db',
            }}
          />
        </div>
        <div style={{ marginBottom: '1rem' }}>
          <button
            type="submit"
            disabled={loading}
            style={{
              ...primaryButtonStyle,
              opacity: loading ? 0.6 : 1,
              cursor: loading ? 'not-allowed' : 'pointer',
            }}
          >
            {loading ? 'Logging in...' : 'Login'}
          </button>
        </div>
        <p style={{ fontSize: '0.9rem', color: '#6b7280' }}>
          Don't have an account?{' '}
          <Link to="/register" style={{ color: '#2563eb' }}>
            Register
          </Link>
        </p>
      </form>
    </div>
  )
}
