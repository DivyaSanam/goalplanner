const TOKEN_KEY = 'token'

/**
 * Fetches from the API with JWT token automatically attached.
 * On 401, clears token and redirects to /login.
 */
export async function apiFetch(
  url: string,
  options: RequestInit = {}
): Promise<Response> {
  const token = localStorage.getItem(TOKEN_KEY)
  const headers = new Headers(options.headers ?? {})
  if (token) {
    headers.set('Authorization', `Bearer ${token}`)
  }
  const res = await fetch(url, { ...options, headers })
  if (res.status === 401) {
    localStorage.removeItem(TOKEN_KEY)
    window.location.href = '/login'
  }
  return res
}

export { TOKEN_KEY }
