import { useEffect, useState } from 'react'
import { KeyRound, CheckCircle2, ShieldAlert } from 'lucide-react'
import { licenseApi } from '../../api/endpoints'
import { apiErrorMessage } from '../../api/client'
import { Card, Input, Badge } from '../../components/ui/primitives'
import PageHeader from '../../components/ui/PageHeader'
import Button from '../../components/ui/Button'

export default function LicensePage() {
  const [status, setStatus] = useState(null)
  const [serial, setSerial] = useState('')
  const [error, setError] = useState('')

  function load() {
    licenseApi.status().then(setStatus)
  }
  useEffect(load, [])

  async function handleActivate(e) {
    e.preventDefault()
    setError('')
    try {
      const result = await licenseApi.activate(serial)
      setStatus(result)
      setSerial('')
    } catch (err) {
      setError(apiErrorMessage(err, 'Invalid serial key for this machine.'))
    }
  }

  return (
    <div>
      <PageHeader title="License" subtitle="This installation's activation status." />

      <Card className="max-w-xl">
        <div className="flex items-center gap-3 mb-4">
          <div
            className="h-11 w-11 rounded-2xl flex items-center justify-center"
            style={{
              background: status?.isActivated ? 'rgba(34,197,94,0.15)' : 'rgba(239,68,68,0.15)',
              color: status?.isActivated ? 'rgb(34,197,94)' : 'rgb(239,68,68)',
            }}
          >
            {status?.isActivated ? <CheckCircle2 size={20} /> : <ShieldAlert size={20} />}
          </div>
          <div>
            <p className="font-semibold">{status?.isActivated ? 'Activated' : 'Not activated'}</p>
            <p className="text-xs text-[color:var(--text-muted)]">
              Machine fingerprint: <span className="font-mono">{status?.machineFingerprint || '…'}</span>
            </p>
          </div>
        </div>

        {!status?.isActivated && (
          <form onSubmit={handleActivate} className="flex flex-col gap-3">
            <Input label="Serial key" value={serial} onChange={(e) => setSerial(e.target.value)} placeholder="Enter your Novexus Solutions serial key" required />
            {error && <p className="text-sm text-red-500">{error}</p>}
            <Button type="submit" icon={KeyRound} className="self-start">Activate</Button>
          </form>
        )}

        {status?.isActivated && <Badge tone="success">This machine is licensed to run Center App.</Badge>}
      </Card>
    </div>
  )
}
