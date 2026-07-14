import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { LogIn } from 'lucide-react'
import { authApi } from '../../api/endpoints'
import { apiErrorMessage } from '../../api/client'
import { useAuthStore } from '../../store/authStore'
import { Input } from '../../components/ui/primitives'
import Button from '../../components/ui/Button'

export default function LoginForm() {
  const [userName, setUserName] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(false)
  const login = useAuthStore((s) => s.login)
  const navigate = useNavigate()

  async function handleSubmit(e) {
    e.preventDefault()
    setError('')
    setLoading(true)
    try {
      const response = await authApi.login({ userName, password })
      login(response)
      navigate('/', { replace: true })
    } catch (err) {
      setError(apiErrorMessage(err, 'Invalid username or password.'))
    } finally {
      setLoading(false)
    }
  }

  return (
    <form onSubmit={handleSubmit} className="flex flex-col gap-4">
      <div>
        <h2 className="font-semibold text-lg">Welcome back</h2>
        <p className="text-sm text-[color:var(--text-muted)]">Sign in to continue</p>
      </div>

      <Input label="Username" value={userName} onChange={(e) => setUserName(e.target.value)} required autoFocus />
      <Input
        label="Password"
        type="password"
        value={password}
        onChange={(e) => setPassword(e.target.value)}
        required
      />

      {error && <p className="text-sm text-red-500">{error}</p>}

      <Button type="submit" size="lg" icon={LogIn} disabled={loading} className="mt-2">
        {loading ? 'Signing in…' : 'Sign in'}
      </Button>
    </form>
  )
}
