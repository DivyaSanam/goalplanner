import { useState } from 'react'
import { useNavigate, Link } from 'react-router-dom'
import { register } from '../api'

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

export default function Register() {
  const [username, setUsername] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [loading, setLoading] = useState(false)
  const navigate = useNavigate()

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    try {
      setError(null)
      setLoading(true)
      await register(username.trim(), password)
      navigate('/login', { replace: true })
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Registration failed')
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
      <h1 style={{ marginBottom: '1.5rem', fontSize: '1.75rem' }}>Goal Planner - Register</h1>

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
            minLength={4}
            autoComplete="new-password"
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
            {loading ? 'Registering...' : 'Register'}
          </button>
        </div>
        <p style={{ fontSize: '0.9rem', color: '#6b7280' }}>
          Already have an account?{' '}
          <Link to="/login" style={{ color: '#2563eb' }}>
            Login
          </Link>
        </p>
      </form>
    </div>
  )
}
