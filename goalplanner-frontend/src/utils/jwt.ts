/**
 * Decode JWT payload without verification (client-side display only).
 * Extracts username from common claim names used by .NET JWT.
 */
export function getUsernameFromToken(token: string | null): string | null {
  if (!token) return null
  try {
    const payload = token.split('.')[1]
    if (!payload) return null
    const decoded = JSON.parse(atob(payload.replace(/-/g, '+').replace(/_/g, '/')))
    return (
      decoded.name ??
      decoded.unique_name ??
      decoded['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'] ??
      null
    )
  } catch {
    return null
  }
}
