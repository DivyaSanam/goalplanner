import { useState, useEffect } from 'react'
import { apiFetch } from '../api'
import { useAuth } from '../context/AuthContext'
import { getUsernameFromToken } from '../utils/jwt'

const API_BASE = 'http://localhost:5197/api'

interface Goal {
  id: number
  userId: string
  title: string
  targetDate: string
  progressPercentage: number
  isArchived: boolean
}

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
  transition: 'box-shadow 0.2s ease, border-color 0.2s ease',
}

function getProgressColor(progress: number): string {
  if (progress <= 30) return '#dc2626'
  if (progress <= 70) return '#f59e0b'
  return '#16a34a'
}

function getDaysRemaining(targetDate: string): number {
  const target = new Date(targetDate)
  const today = new Date()
  today.setHours(0, 0, 0, 0)
  target.setHours(0, 0, 0, 0)
  return Math.ceil((target.getTime() - today.getTime()) / (1000 * 60 * 60 * 24))
}

export default function GoalPlanner() {
  const [goals, setGoals] = useState<Goal[]>([])
  const [loading, setLoading] = useState(true)
  const [requestInProgress, setRequestInProgress] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [successMessage, setSuccessMessage] = useState<string | null>(null)
  const [title, setTitle] = useState('')
  const [targetDate, setTargetDate] = useState('')
  const [progressPercentage, setProgressPercentage] = useState(0)
  const [editingId, setEditingId] = useState<number | null>(null)
  const { logout, token } = useAuth()
  const username = getUsernameFromToken(token)

  useEffect(() => {
    const timer = successMessage
      ? setTimeout(() => setSuccessMessage(null), 2500)
      : undefined
    return () => clearTimeout(timer)
  }, [successMessage])

  const fetchGoals = async () => {
    try {
      setError(null)
      const res = await apiFetch(`${API_BASE}/goals`)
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
      const res = await apiFetch(`${API_BASE}/goals/${id}`, { method: 'DELETE' })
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
        const res = await apiFetch(`${API_BASE}/goals/${editingId}`, {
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
        const res = await apiFetch(`${API_BASE}/goals`, {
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

  const handleLogout = () => logout()

  const completedCount = goals.filter((g) => g.progressPercentage === 100).length
  const completionPct =
    goals.length > 0 ? Math.round((completedCount / goals.length) * 100) : 0

  const btnBase: React.CSSProperties = {
    padding: '0.5rem 1rem',
    border: 'none',
    borderRadius: 8,
    cursor: 'pointer',
    fontSize: '0.9rem',
    transition: 'background-color 0.2s ease, opacity 0.2s ease',
  }

  return (
    <div
      style={{
        minHeight: '100vh',
        backgroundColor: '#f4f6f9',
      }}
    >
      {/* Sticky Header */}
      <header
        style={{
          position: 'sticky',
          top: 0,
          zIndex: 100,
          backgroundColor: '#ffffff',
          boxShadow: '0 1px 4px rgba(0, 0, 0, 0.08)',
          padding: '1rem 2rem',
          display: 'flex',
          justifyContent: 'space-between',
          alignItems: 'center',
        }}
      >
        <h1
          style={{
            margin: 0,
            fontSize: '1.35rem',
            fontWeight: 600,
            color: '#1f2937',
          }}
        >
          Goal Planner
        </h1>
        <div style={{ display: 'flex', alignItems: 'center', gap: '1rem' }}>
          {username && (
            <span
              style={{
                padding: '0.35rem 0.75rem',
                backgroundColor: '#eef2ff',
                color: '#4338ca',
                borderRadius: 20,
                fontSize: '0.875rem',
                fontWeight: 500,
              }}
            >
              {username}
            </span>
          )}
          <button
            type="button"
            onClick={handleLogout}
            style={{
              ...btnBase,
              backgroundColor: '#6b7280',
              color: 'white',
              padding: '0.4rem 0.9rem',
              fontSize: '0.85rem',
            }}
            onMouseOver={(e) => {
              e.currentTarget.style.backgroundColor = '#4b5563'
            }}
            onMouseOut={(e) => {
              e.currentTarget.style.backgroundColor = '#6b7280'
            }}
          >
            Logout
          </button>
        </div>
      </header>

      {/* Main container */}
      <main
        style={{
          maxWidth: 900,
          margin: '0 auto',
          padding: '2rem',
        }}
      >
        {/* Summary Stats */}
        <section
          style={{
            display: 'grid',
            gridTemplateColumns: 'repeat(auto-fit, minmax(160px, 1fr))',
            gap: '1rem',
            marginBottom: '2rem',
          }}
        >
          {[
            { label: 'Total Goals', value: goals.length, emoji: '🎯' },
            { label: 'Completed', value: completedCount, emoji: '✓' },
            { label: 'Completion %', value: `${completionPct}%`, emoji: '📊' },
          ].map((stat) => (
            <div
              key={stat.label}
              style={{
                ...CARD_STYLE,
                padding: '1.25rem',
                transition: 'box-shadow 0.2s ease',
              }}
            >
              <div style={{ fontSize: '1.5rem', marginBottom: '0.25rem' }}>
                {stat.emoji}
              </div>
              <div
                style={{
                  fontSize: '1.75rem',
                  fontWeight: 700,
                  color: '#1f2937',
                }}
              >
                {stat.value}
              </div>
              <div
                style={{
                  fontSize: '0.875rem',
                  color: '#6b7280',
                  marginTop: '0.25rem',
                }}
              >
                {stat.label}
              </div>
            </div>
          ))}
        </section>

        {/* Create Goal Form Card */}
        <section style={{ marginBottom: '2rem' }}>
          <form
            onSubmit={handleSubmit}
            style={{
              ...CARD_STYLE,
              padding: '1.5rem',
            }}
          >
            <h2
              style={{
                margin: '0 0 1.25rem 0',
                fontSize: '1.1rem',
                fontWeight: 600,
                color: '#374151',
              }}
            >
              Create New Goal
            </h2>
            <div
              style={{
                display: 'grid',
                gridTemplateColumns: 'repeat(auto-fit, minmax(160px, 1fr))',
                gap: '1rem',
                alignItems: 'end',
              }}
            >
              <div>
                <label
                  htmlFor="title"
                  style={{
                    display: 'block',
                    marginBottom: 6,
                    fontWeight: 500,
                    fontSize: '0.9rem',
                    color: '#374151',
                  }}
                >
                  🎯 Title
                </label>
                <input
                  id="title"
                  type="text"
                  value={title}
                  onChange={(e) => setTitle(e.target.value)}
                  required
                  style={INPUT_STYLE}
                />
              </div>
              <div>
                <label
                  htmlFor="targetDate"
                  style={{
                    display: 'block',
                    marginBottom: 6,
                    fontWeight: 500,
                    fontSize: '0.9rem',
                    color: '#374151',
                  }}
                >
                  📅 Target Date
                </label>
                <input
                  id="targetDate"
                  type="date"
                  value={targetDate}
                  onChange={(e) => setTargetDate(e.target.value)}
                  required
                  style={INPUT_STYLE}
                />
              </div>
              <div>
                <label
                  htmlFor="progress"
                  style={{
                    display: 'block',
                    marginBottom: 6,
                    fontWeight: 500,
                    fontSize: '0.9rem',
                    color: '#374151',
                  }}
                >
                  📊 Progress %
                </label>
                <input
                  id="progress"
                  type="number"
                  min={0}
                  max={100}
                  value={progressPercentage}
                  onChange={(e) =>
                    setProgressPercentage(Number(e.target.value) || 0)
                  }
                  style={{ ...INPUT_STYLE, maxWidth: 100 }}
                />
              </div>
            </div>
            <div style={{ marginTop: '1rem', display: 'flex', gap: '0.5rem' }}>
              <button
                type="submit"
                disabled={requestInProgress}
                style={{
                  ...btnBase,
                  backgroundColor: '#16a34a',
                  color: 'white',
                  opacity: requestInProgress ? 0.6 : 1,
                  cursor: requestInProgress ? 'not-allowed' : 'pointer',
                }}
                onMouseOver={(e) => {
                  if (!requestInProgress)
                    e.currentTarget.style.backgroundColor = '#15803d'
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
                  onClick={resetForm}
                  disabled={requestInProgress}
                  style={{
                    ...btnBase,
                    backgroundColor: '#6b7280',
                    color: 'white',
                  }}
                  onMouseOver={(e) => {
                    e.currentTarget.style.backgroundColor = '#4b5563'
                  }}
                  onMouseOut={(e) => {
                    e.currentTarget.style.backgroundColor = '#6b7280'
                  }}
                >
                  Cancel
                </button>
              )}
            </div>
          </form>
        </section>

        {/* Alerts */}
        {error && (
          <div
            style={{
              backgroundColor: '#fef2f2',
              color: '#dc2626',
              padding: '0.75rem 1rem',
              borderRadius: 8,
              marginBottom: '1rem',
              border: '1px solid #fecaca',
            }}
          >
            {error}
          </div>
        )}
        {successMessage && (
          <div
            style={{
              backgroundColor: '#f0fdf4',
              color: '#15803d',
              padding: '0.75rem 1rem',
              borderRadius: 8,
              marginBottom: '1rem',
              border: '1px solid #bbf7d0',
            }}
          >
            {successMessage}
          </div>
        )}

        {/* Goal List */}
        <section>
          <h2
            style={{
              margin: '0 0 1rem 0',
              fontSize: '1.1rem',
              fontWeight: 600,
              color: '#374151',
            }}
          >
            Your Goals
          </h2>
          {loading ? (
            <p style={{ color: '#6b7280' }}>Loading goals...</p>
          ) : goals.length === 0 ? (
            <div
              style={{
                ...CARD_STYLE,
                padding: '3rem 2rem',
                textAlign: 'center',
                color: '#6b7280',
                fontSize: '1rem',
              }}
            >
              No goals yet. Add your first goal above!
            </div>
          ) : (
            <ul style={{ listStyle: 'none', padding: 0, margin: 0 }}>
              {goals.map((goal) => {
                const isEditing = editingId === goal.id
                const days = getDaysRemaining(goal.targetDate)
                const progressColor = getProgressColor(goal.progressPercentage)

                return (
                  <li
                    key={goal.id}
                    className="card-hover"
                    style={{
                      ...CARD_STYLE,
                      padding: isEditing ? '1.25rem' : '1.25rem',
                      marginBottom: '1rem',
                      border: isEditing
                        ? '2px solid #3b82f6'
                        : '1px solid #e5e7eb',
                      transition: 'box-shadow 0.2s ease, border-color 0.2s ease',
                    }}
                    onMouseOver={(e) => {
                      if (!isEditing) {
                        e.currentTarget.style.boxShadow =
                          '0 4px 12px rgba(0, 0, 0, 0.1)'
                      }
                    }}
                    onMouseOut={(e) => {
                      if (!isEditing) {
                        e.currentTarget.style.boxShadow =
                          '0 2px 8px rgba(0, 0, 0, 0.06)'
                      }
                    }}
                  >
                    {isEditing ? (
                      <form
                        onSubmit={handleSubmit}
                        style={{ display: 'flex', flexDirection: 'column', gap: '1rem' }}
                      >
                        <input
                          value={title}
                          onChange={(e) => setTitle(e.target.value)}
                          required
                          placeholder="Goal title"
                          style={INPUT_STYLE}
                        />
                        <div style={{ display: 'flex', gap: '1rem', flexWrap: 'wrap' }}>
                          <input
                            type="date"
                            value={targetDate}
                            onChange={(e) => setTargetDate(e.target.value)}
                            required
                            style={{ ...INPUT_STYLE, maxWidth: 180 }}
                          />
                          <input
                            type="number"
                            min={0}
                            max={100}
                            value={progressPercentage}
                            onChange={(e) =>
                              setProgressPercentage(Number(e.target.value) || 0)
                            }
                            style={{ ...INPUT_STYLE, maxWidth: 80 }}
                          />
                        </div>
                        <div style={{ display: 'flex', gap: '0.5rem' }}>
                          <button
                            type="submit"
                            disabled={requestInProgress}
                            style={{
                              ...btnBase,
                              backgroundColor: '#16a34a',
                              color: 'white',
                            }}
                          >
                            Save
                          </button>
                          <button
                            type="button"
                            onClick={resetForm}
                            style={{
                              ...btnBase,
                              backgroundColor: '#6b7280',
                              color: 'white',
                            }}
                          >
                            Cancel
                          </button>
                        </div>
                      </form>
                    ) : (
                      <>
                        <strong
                          style={{
                            fontSize: '1.15rem',
                            color: '#1f2937',
                            display: 'block',
                            marginBottom: '0.5rem',
                          }}
                        >
                          {goal.title}
                        </strong>
                        <div
                          style={{
                            fontSize: '0.875rem',
                            color: '#6b7280',
                            marginBottom: '0.75rem',
                          }}
                        >
                          📅 {new Date(goal.targetDate).toLocaleDateString()}
                          {' · '}
                          {days >= 0
                            ? `${days} days remaining`
                            : `${Math.abs(days)} days overdue`}
                        </div>
                        <div style={{ marginBottom: '0.75rem' }}>
                          <div
                            style={{
                              display: 'flex',
                              justifyContent: 'space-between',
                              fontSize: '0.8rem',
                              marginBottom: 4,
                              color: '#6b7280',
                            }}
                          >
                            <span>Progress</span>
                            <span style={{ fontWeight: 600 }}>{goal.progressPercentage}%</span>
                          </div>
                          <div
                            style={{
                              height: 8,
                              backgroundColor: '#e5e7eb',
                              borderRadius: 4,
                              overflow: 'hidden',
                            }}
                          >
                            <div
                              style={{
                                height: '100%',
                                width: `${goal.progressPercentage}%`,
                                backgroundColor: progressColor,
                                borderRadius: 4,
                                transition: 'width 0.2s ease',
                              }}
                            />
                          </div>
                        </div>
                        <div style={{ display: 'flex', gap: '0.5rem', marginTop: '0.5rem' }}>
                          <button
                            type="button"
                            disabled={requestInProgress}
                            onClick={() => handleEdit(goal)}
                            style={{
                              ...btnBase,
                              backgroundColor: '#2563eb',
                              color: 'white',
                            }}
                            onMouseOver={(e) => {
                              if (!requestInProgress)
                                e.currentTarget.style.backgroundColor = '#1d4ed8'
                            }}
                            onMouseOut={(e) => {
                              e.currentTarget.style.backgroundColor = '#2563eb'
                            }}
                          >
                            Edit
                          </button>
                          <button
                            type="button"
                            disabled={requestInProgress}
                            onClick={() => handleDelete(goal.id)}
                            style={{
                              ...btnBase,
                              backgroundColor: '#dc2626',
                              color: 'white',
                            }}
                            onMouseOver={(e) => {
                              if (!requestInProgress)
                                e.currentTarget.style.backgroundColor = '#b91c1c'
                            }}
                            onMouseOut={(e) => {
                              e.currentTarget.style.backgroundColor = '#dc2626'
                            }}
                          >
                            Delete
                          </button>
                        </div>
                      </>
                    )}
                  </li>
                )
              })}
            </ul>
          )}
        </section>
      </main>
    </div>
  )
}
