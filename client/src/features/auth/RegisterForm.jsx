import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { UserPlus } from 'lucide-react'
import { authApi } from '../../api/endpoints'
import { apiErrorMessage } from '../../api/client'
import { useAuthStore } from '../../store/authStore'
import { Input, Select } from '../../components/ui/primitives'
import Button from '../../components/ui/Button'

const initial = {
  firstName: '', lastName: '', midName: '', phone: '', gender: 'Male',
  userName: '', email: '', password: '', confirmPassword: '',
}

export default function RegisterForm() {
  const [form, setForm] = useState(initial)
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(false)
  const login = useAuthStore((s) => s.login)
  const navigate = useNavigate()

  function update(key, value) {
    setForm((f) => ({ ...f, [key]: value }))
  }

  async function handleSubmit(e) {
    e.preventDefault()
    setError('')

    if (form.password !== form.confirmPassword) {
      setError('Passwords do not match.')
      return
    }
    if (form.password.length < 6) {
      setError('Password must be at least 6 characters long.')
      return
    }

    setLoading(true)
    try {
      const response = await authApi.register({
        firstName: form.firstName,
        lastName: form.lastName,
        midName: form.midName || null,
        phone: form.phone,
        gender: form.gender,
        userName: form.userName,
        email: form.email,
        password: form.password,
      })
      login(response)
      navigate('/', { replace: true })
    } catch (err) {
      setError(apiErrorMessage(err, 'Could not complete setup.'))
    } finally {
      setLoading(false)
    }
  }

  return (
    <form onSubmit={handleSubmit} className="flex flex-col gap-4">
      <div>
        <h2 className="font-semibold text-lg">Welcome — let's get set up</h2>
        <p className="text-sm text-[color:var(--text-muted)]">
          No account exists yet. Create the first administrator account to get started.
        </p>
      </div>

      <div className="grid grid-cols-2 gap-3">
        <Input label="First name" value={form.firstName} onChange={(e) => update('firstName', e.target.value)} required autoFocus />
        <Input label="Last name" value={form.lastName} onChange={(e) => update('lastName', e.target.value)} required />
      </div>

      <div className="grid grid-cols-2 gap-3">
        <Input label="Phone" value={form.phone} onChange={(e) => update('phone', e.target.value)} required />
        <Select label="Gender" value={form.gender} onChange={(e) => update('gender', e.target.value)}>
          <option value="Male">Male</option>
          <option value="Female">Female</option>
        </Select>
      </div>

      <div className="grid grid-cols-2 gap-3">
        <Input label="Username" value={form.userName} onChange={(e) => update('userName', e.target.value)} required />
        <Input label="Email" type="email" value={form.email} onChange={(e) => update('email', e.target.value)} required />
      </div>

      <div className="grid grid-cols-2 gap-3">
        <Input label="Password" type="password" value={form.password} onChange={(e) => update('password', e.target.value)} required />
        <Input
          label="Confirm password"
          type="password"
          value={form.confirmPassword}
          onChange={(e) => update('confirmPassword', e.target.value)}
          required
        />
      </div>

      {error && <p className="text-sm text-red-500">{error}</p>}

      <Button type="submit" size="lg" icon={UserPlus} disabled={loading} className="mt-2">
        {loading ? 'Creating account…' : 'Create administrator account'}
      </Button>
    </form>
  )
}
