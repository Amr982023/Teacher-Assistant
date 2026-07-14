import { useEffect, useState } from 'react'
import { authApi } from '../../api/endpoints'
import { Spinner } from '../../components/ui/primitives'
import NovexusLogo from '../../components/layout/NovexusLogo'
import LoginForm from './LoginForm'
import RegisterForm from './RegisterForm'
import { useThemeStore } from '../../store/themeStore'
import { Sun, Moon } from 'lucide-react'

export default function AuthPage() {
  const [status, setStatus] = useState(null) // { hasUsers, isLicensed } | 'error'
  const theme = useThemeStore((s) => s.theme)
  const toggleTheme = useThemeStore((s) => s.toggle)

  useEffect(() => {
    authApi
      .status()
      .then(setStatus)
      .catch(() => setStatus('error'))
  }, [])

  return (
    <div className="relative min-h-screen flex items-center justify-center p-4">
      <div className="ambient-blobs" />

      <button
        onClick={toggleTheme}
        className="absolute top-5 right-5 glass p-2.5 rounded-xl z-10"
      >
        {theme === 'dark' ? <Sun size={18} /> : <Moon size={18} />}
      </button>

      <div className="w-full max-w-md relative z-10">
        <div className="flex flex-col items-center mb-6 gap-3">
          <NovexusLogo size={40} withWordmark={false} />
          <div className="text-center">
            <h1 className="text-xl font-semibold tracking-tight">Center App</h1>
            <p className="text-sm text-[color:var(--text-muted)]">Teacher assistant, reimagined for the web</p>
          </div>
        </div>

        <div className="glass-panel p-7">
          {status === null && (
            <div className="flex justify-center py-10">
              <Spinner />
            </div>
          )}

          {status === 'error' && (
            <p className="text-sm text-red-500 text-center py-6">
              Couldn't reach the server. Make sure the Center App backend is running.
            </p>
          )}

          {status && status !== 'error' && (status.hasUsers ? <LoginForm /> : <RegisterForm />)}
        </div>

        <p className="text-center text-xs text-[color:var(--text-muted)] mt-6">
          © {new Date().getFullYear()} Novexus Solutions. All rights reserved.
        </p>
      </div>
    </div>
  )
}
