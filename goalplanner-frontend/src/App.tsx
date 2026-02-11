import { useState, useEffect } from 'react'

const API_BASE = 'http://localhost:5197/api'

interface Goal {
  id: number
  title: string
  targetDate: string
  progressPercentage: number
  isArchived: boolean
}

const baseButtonStyle: React.CSSProperties = {
  padding: '0.5rem 1rem',
  border: 'none',
  borderRadius: 8,
  cursor: 'pointer',
  fontSize: '0.95rem',
}

const editButtonStyle: React.CSSProperties = {
  ...baseButtonStyle,
  marginRight: '0.5rem',
  backgroundColor: '#2563eb',
  color: 'white',
}

const deleteButtonStyle: React.CSSProperties = {
  ...baseButtonStyle,
  backgroundColor: '#dc2626',
  color: 'white',
}

const primaryButtonStyle: React.CSSProperties = {
  ...baseButtonStyle,
  backgroundColor: '#16a34a',
  color: 'white',
}

const secondaryButtonStyle: React.CSSProperties = {
  ...baseButtonStyle,
  marginLeft: '0.5rem',
  backgroundColor: '#6b7280',
  color: 'white',
}

function App() {
  const [goals, setGoals] = useState<Goal[]>([])
  const [loading, setLoading] = useState(true)
  const [requestInProgress, setRequestInProgress] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [successMessage, setSuccessMessage] = useState<string | null>(null)
  const [title, setTitle] = useState('')
  const [targetDate, setTargetDate] = useState('')
  const [progressPercentage, setProgressPercentage] = useState(0)
  const [editingId, setEditingId] = useState<number | null>(null)

  useEffect(() => {
    const timer = successMessage
      ? setTimeout(() => setSuccessMessage(null), 2500)
      : undefined
    return () => clearTimeout(timer)
  }, [successMessage])

  const fetchGoals = async () => {
    try {
      setError(null)
      const res = await fetch(`${API_BASE}/goals`)
      if (!res.ok) throw new Error('Failed to fetch goals')
      const data = await res.json()
      setGoals(data)
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Unknown error')
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    fetchGoals()
  }, [])

  const resetForm = () => {
    setTitle('')
    setTargetDate('')
    setProgressPercentage(0)
    setEditingId(null)
  }

  const handleEdit = (goal: Goal) => {
    setTitle(goal.title)
    setTargetDate(new Date(goal.targetDate).toISOString().slice(0, 10))
    setProgressPercentage(goal.progressPercentage)
    setEditingId(goal.id)
  }

  const handleDelete = async (id: number) => {
    if (!confirm('Are you sure you want to delete this goal?')) return
    try {
      setError(null)
      setRequestInProgress(true)
      const res = await fetch(`${API_BASE}/goals/${id}`, { method: 'DELETE' })
      if (!res.ok) throw new Error('Failed to delete goal')
      setSuccessMessage('Goal deleted successfully.')
      await fetchGoals()
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Unknown error')
    } finally {
      setRequestInProgress(false)
    }
  }

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    try {
      setError(null)
      setRequestInProgress(true)
      const payload = {
        title: title.trim(),
        targetDate,
        progressPercentage: Number(progressPercentage),
      }

      if (editingId !== null) {
        const res = await fetch(`${API_BASE}/goals/${editingId}`, {
          method: 'PUT',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify(payload),
        })
        if (!res.ok) {
          const msg = await res.text()
          throw new Error(msg || 'Failed to update goal')
        }
        setSuccessMessage('Goal updated successfully.')
        resetForm()
      } else {
        const res = await fetch(`${API_BASE}/goals`, {
          method: 'POST',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify(payload),
        })
        if (!res.ok) {
          const msg = await res.text()
          throw new Error(msg || 'Failed to create goal')
        }
        setSuccessMessage('Goal created successfully.')
        resetForm()
      }
      await fetchGoals()
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Unknown error')
    } finally {
      setRequestInProgress(false)
    }
  }

  return (
    <div
      style={{
        maxWidth: 560,
        margin: '0 auto',
        padding: '2rem',
        minHeight: '100vh',
      }}
    >
      <h1 style={{ marginBottom: '0.5rem', fontSize: '1.75rem' }}>Goal Planner</h1>

      <form
        onSubmit={handleSubmit}
        style={{
          marginBottom: '2rem',
          padding: '1.5rem',
          border: '1px solid #e5e7eb',
          borderRadius: 12,
          backgroundColor: '#f9fafb',
        }}
      >
        <div style={{ marginBottom: '1rem' }}>
          <label htmlFor="title" style={{ display: 'block', marginBottom: 4, fontWeight: 500 }}>
            Title
          </label>
          <input
            id="title"
            type="text"
            value={title}
            onChange={(e) => setTitle(e.target.value)}
            required
            style={{
              width: '100%',
              padding: '0.5rem 0.75rem',
              borderRadius: 8,
              border: '1px solid #d1d5db',
            }}
          />
        </div>
        <div style={{ marginBottom: '1rem' }}>
          <label htmlFor="targetDate" style={{ display: 'block', marginBottom: 4, fontWeight: 500 }}>
            Target Date
          </label>
          <input
            id="targetDate"
            type="date"
            value={targetDate}
            onChange={(e) => setTargetDate(e.target.value)}
            required
            style={{
              width: '100%',
              padding: '0.5rem 0.75rem',
              borderRadius: 8,
              border: '1px solid #d1d5db',
            }}
          />
        </div>
        <div style={{ marginBottom: '1rem' }}>
          <label htmlFor="progress" style={{ display: 'block', marginBottom: 4, fontWeight: 500 }}>
            Progress %
          </label>
          <input
            id="progress"
            type="number"
            min={0}
            max={100}
            value={progressPercentage}
            onChange={(e) => setProgressPercentage(Number(e.target.value))}
            style={{
              width: '100%',
              padding: '0.5rem 0.75rem',
              borderRadius: 8,
              border: '1px solid #d1d5db',
            }}
          />
        </div>
        <div>
          <button
            type="submit"
            disabled={requestInProgress}
            style={{
              ...primaryButtonStyle,
              opacity: requestInProgress ? 0.6 : 1,
              cursor: requestInProgress ? 'not-allowed' : 'pointer',
            }}
            onMouseOver={(e) => {
              if (!requestInProgress) e.currentTarget.style.backgroundColor = '#15803d'
            }}
            onMouseOut={(e) => {
              e.currentTarget.style.backgroundColor = '#16a34a'
            }}
          >
            {editingId !== null ? 'Update Goal' : 'Add Goal'}
          </button>
          {editingId !== null && (
            <button
              type="button"
              style={secondaryButtonStyle}
              onClick={resetForm}
              disabled={requestInProgress}
              onMouseOver={(e) => {
                if (!requestInProgress) e.currentTarget.style.backgroundColor = '#4b5563'
              }}
              onMouseOut={(e) => {
                e.currentTarget.style.backgroundColor = '#6b7280'
              }}
            >
              Cancel Edit
            </button>
          )}
        </div>
      </form>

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

      {successMessage && (
        <p
          style={{
            color: '#15803d',
            backgroundColor: '#f0fdf4',
            padding: '0.75rem 1rem',
            borderRadius: 8,
            marginBottom: '1rem',
            fontWeight: 500,
          }}
        >
          {successMessage}
        </p>
      )}

      {loading ? (
        <p style={{ color: '#6b7280' }}>Loading goals...</p>
      ) : goals.length === 0 ? (
        <p
          style={{
            textAlign: 'center',
            color: '#6b7280',
            padding: '2rem',
          }}
        >
          No goals yet. Add your first goal!
        </p>
      ) : (
        <ul style={{ listStyle: 'none', padding: 0, margin: 0 }}>
          {goals.map((goal) => (
            <li
              key={goal.id}
              style={{
                padding: '1.25rem',
                marginBottom: '1rem',
                border: '1px solid #e5e7eb',
                borderRadius: 12,
                backgroundColor: '#ffffff',
                boxShadow: '0 1px 3px rgba(0,0,0,0.08)',
              }}
            >
              <strong style={{ fontSize: '1.1rem' }}>{goal.title}</strong>
              <span style={{ marginLeft: '0.5rem', opacity: 0.85 }}>
                {new Date(goal.targetDate).toLocaleDateString()} • {goal.progressPercentage}%
              </span>
              <div style={{ marginTop: '1rem' }}>
                <button
                  type="button"
                  style={editButtonStyle}
                  disabled={requestInProgress}
                  onMouseOver={(e) => {
                    if (!requestInProgress) e.currentTarget.style.backgroundColor = '#1d4ed8'
                  }}
                  onMouseOut={(e) => {
                    e.currentTarget.style.backgroundColor = '#2563eb'
                  }}
                  onClick={() => handleEdit(goal)}
                >
                  Edit
                </button>
                <button
                  type="button"
                  style={deleteButtonStyle}
                  disabled={requestInProgress}
                  onMouseOver={(e) => {
                    if (!requestInProgress) e.currentTarget.style.backgroundColor = '#b91c1c'
                  }}
                  onMouseOut={(e) => {
                    e.currentTarget.style.backgroundColor = '#dc2626'
                  }}
                  onClick={() => handleDelete(goal.id)}
                >
                  Delete
                </button>
              </div>
            </li>
          ))}
        </ul>
      )}
    </div>
  )
}

export default App
