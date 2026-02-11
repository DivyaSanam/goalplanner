import { useState, useEffect, useMemo } from 'react'
import type { Goal } from './api'
import {
  fetchGoals,
  createGoal,
  updateGoal,
  deleteGoal,
  clearStoredToken,
  getStoredToken,
} from './api'
import './App.css'

function getUsernameFromToken(token: string | null): string | null {
  if (!token) return null
  try {
    const parts = token.split('.')
    if (parts.length !== 3) return null
    const payload = JSON.parse(
      atob(parts[1].replace(/-/g, '+').replace(/_/g, '/'))
    )
    return (
      payload.unique_name ??
      payload.name ??
      payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'] ??
      null
    )
  } catch {
    return null
  }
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
  const [editingId, setEditingId] = useState<string | null>(null)

  const username = useMemo(() => getUsernameFromToken(getStoredToken()), [])

  useEffect(() => {
    const timer = successMessage
      ? setTimeout(() => setSuccessMessage(null), 2500)
      : undefined
    return () => clearTimeout(timer)
  }, [successMessage])

  const loadGoals = async () => {
    try {
      setError(null)
      const data = await fetchGoals()
      setGoals(data)
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Unknown error')
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    loadGoals()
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

  const handleDelete = async (id: string) => {
    if (!confirm('Are you sure you want to delete this goal?')) return
    try {
      setError(null)
      setRequestInProgress(true)
      await deleteGoal(id)
      setSuccessMessage('Goal deleted successfully.')
      await loadGoals()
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
        isArchived: false,
      }

      if (editingId !== null) {
        await updateGoal(editingId, payload)
        setSuccessMessage('Goal updated successfully.')
        resetForm()
      } else {
        await createGoal(payload)
        setSuccessMessage('Goal created successfully.')
        resetForm()
      }
      await loadGoals()
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Unknown error')
    } finally {
      setRequestInProgress(false)
    }
  }

  const handleLogout = () => {
    clearStoredToken()
    window.location.href = '/login'
  }

  return (
    <div className="app-container">
      <header className="app-header">
        <h1 className="app-title">Goal Planner</h1>
        <div className="app-header-right">
          {username && <span className="app-username">{username}</span>}
          <button
            type="button"
            className="btn btn-logout"
            onClick={handleLogout}
          >
            Logout
          </button>
        </div>
      </header>

      <form className="app-form" onSubmit={handleSubmit}>
        <div>
          <label htmlFor="title">Title</label>
          <input
            id="title"
            type="text"
            value={title}
            onChange={(e) => setTitle(e.target.value)}
            required
          />
        </div>
        <div>
          <label htmlFor="targetDate">Target Date</label>
          <input
            id="targetDate"
            type="date"
            value={targetDate}
            onChange={(e) => setTargetDate(e.target.value)}
            required
          />
        </div>
        <div>
          <label htmlFor="progress">Progress %</label>
          <input
            id="progress"
            type="number"
            min={0}
            max={100}
            value={progressPercentage}
            onChange={(e) => setProgressPercentage(Number(e.target.value))}
          />
        </div>
        <div className="app-form-buttons">
          <button
            type="submit"
            className="btn btn-primary"
            disabled={requestInProgress}
          >
            {editingId !== null ? 'Update Goal' : 'Add Goal'}
          </button>
          {editingId !== null && (
            <button
              type="button"
              className="btn btn-secondary"
              onClick={resetForm}
              disabled={requestInProgress}
            >
              Cancel Edit
            </button>
          )}
        </div>
      </form>

      {error && <p className="message-error">{error}</p>}

      {successMessage && (
        <p className="message-success">{successMessage}</p>
      )}

      {loading ? (
        <p className="loading-text">Loading goals...</p>
      ) : goals.length === 0 ? (
        <p className="empty-text">No goals yet. Add your first goal!</p>
      ) : (
        <ul className="goals-list">
          {goals.map((goal) => (
            <li key={goal.id} className="goal-card">
              <strong className="goal-card-title">{goal.title}</strong>
              <span className="goal-card-meta">
                {new Date(goal.targetDate).toLocaleDateString()} •{' '}
                {goal.progressPercentage}%
              </span>
              <div className="goal-card-actions">
                <button
                  type="button"
                  className="btn btn-edit"
                  disabled={requestInProgress}
                  onClick={() => handleEdit(goal)}
                >
                  Edit
                </button>
                <button
                  type="button"
                  className="btn btn-delete"
                  disabled={requestInProgress}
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
