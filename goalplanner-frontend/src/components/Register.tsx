import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'

const REGISTER_URL = 'http://localhost:5197/api/auth/register'

const CARD_STYLE: React.CSSProperties = {
  backgroundColor: '#ffffff',
  borderRadius: 12,
  boxShadow: '0 2px 8px rgba(0, 0, 0, 0.06)',
  border: '1px solid #e5e7eb',
}

const INPUT_STYLE: React.CSSProperties = {
  width: '100%',
  padding: '0.6rem 0.75rem',
  borderRadius: 8,
  border: '1px solid #d1d5db',
  fontSize: '0.95rem',
  boxSizing: 'border-box',
  transition: 'box-shadow 0.2s ease, border-color 0.2s ease',
}

export default function Register() {
  const [username, setUsername] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [loading, setLoading] = useState(false)
  const navigate = useNavigate()

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    setError(null)
    setLoading(true)
    try {
      const res = await fetch(REGISTER_URL, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ username, password }),
      })
      if (!res.ok) {
        const text = await res.text()
        let msg = 'Registration failed'
        try {
          const data = JSON.parse(text)
          msg = data.detail ?? data.title ?? data.message ?? msg
        } catch {
          if (text) msg = text
        }
        if (res.status === 409) msg = 'Username already exists.'
        if (res.status === 400 && !text) msg = 'Username and password are required.'
        setError(msg)
        return
      }
      navigate('/login', {
        replace: true,
        state: { successMessage: 'Registration successful. Please log in.' },
      })
    } catch {
      setError('Unable to connect. Please try again.')
    } finally {
      setLoading(false)
    }
  }

  return (
    <div
      style={{
        minHeight: '100vh',
        backgroundColor: '#f4f6f9',
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'center',
        padding: '2rem',
      }}
    >
      <div style={{ maxWidth: 400, width: '100%' }}>
        <h1
          style={{
            marginBottom: '1.5rem',
            fontSize: '1.5rem',
            fontWeight: 600,
            color: '#1f2937',
            textAlign: 'center',
          }}
        >
          Goal Planner
        </h1>
        <form
          onSubmit={handleSubmit}
          style={{
            ...CARD_STYLE,
            padding: '2rem',
          }}
        >
          <h2
            style={{
              margin: '0 0 1.5rem 0',
              fontSize: '1.1rem',
              fontWeight: 600,
              color: '#374151',
            }}
          >
            Create account
          </h2>
          <div style={{ marginBottom: '1.25rem' }}>
            <label
              htmlFor="username"
              style={{
                display: 'block',
                marginBottom: 6,
                fontWeight: 500,
                fontSize: '0.9rem',
                color: '#374151',
              }}
            >
              Username
            </label>
            <input
              id="username"
              type="text"
              value={username}
              onChange={(e) => setUsername(e.target.value)}
              required
              autoComplete="username"
              style={INPUT_STYLE}
            />
          </div>
          <div style={{ marginBottom: '1.25rem' }}>
            <label
              htmlFor="password"
              style={{
                display: 'block',
                marginBottom: 6,
                fontWeight: 500,
                fontSize: '0.9rem',
                color: '#374151',
              }}
            >
              Password
            </label>
            <input
              id="password"
              type="password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              required
              autoComplete="new-password"
              style={INPUT_STYLE}
            />
          </div>
          {error && (
            <p
              style={{
                color: '#dc2626',
                marginBottom: '1rem',
                fontSize: '0.9rem',
                backgroundColor: '#fef2f2',
                padding: '0.5rem 0.75rem',
                borderRadius: 8,
              }}
            >
              {error}
            </p>
          )}
          <button
            type="submit"
            disabled={loading}
            style={{
              width: '100%',
              padding: '0.65rem 1rem',
              border: 'none',
              borderRadius: 8,
              backgroundColor: '#16a34a',
              color: 'white',
              fontSize: '0.95rem',
              fontWeight: 500,
              cursor: loading ? 'not-allowed' : 'pointer',
              opacity: loading ? 0.6 : 1,
              transition: 'background-color 0.2s ease',
            }}
            onMouseOver={(e) => {
              if (!loading) e.currentTarget.style.backgroundColor = '#15803d'
            }}
            onMouseOut={(e) => {
              e.currentTarget.style.backgroundColor = '#16a34a'
            }}
          >
            {loading ? 'Creating account...' : 'Register'}
          </button>
          <p
            style={{
              marginTop: '1.25rem',
              fontSize: '0.9rem',
              color: '#6b7280',
              textAlign: 'center',
            }}
          >
            Already have an account?{' '}
            <Link
              to="/login"
              style={{
                color: '#2563eb',
                fontWeight: 500,
                textDecoration: 'none',
              }}
            >
              Login
            </Link>
          </p>
        </form>
      </div>
    </div>
  )
}
