import { useEffect, useState } from 'react'
import { DatabaseBackup, RefreshCw } from 'lucide-react'
import { backupApi } from '../../api/endpoints'
import { apiErrorMessage } from '../../api/client'
import DataTable from '../../components/ui/DataTable'
import PageHeader from '../../components/ui/PageHeader'
import Button from '../../components/ui/Button'

function formatBytes(bytes) {
  if (!bytes) return '0 B'
  const units = ['B', 'KB', 'MB', 'GB']
  const i = Math.floor(Math.log(bytes) / Math.log(1024))
  return `${(bytes / Math.pow(1024, i)).toFixed(1)} ${units[i]}`
}

export default function BackupPage() {
  const [backups, setBackups] = useState([])
  const [loading, setLoading] = useState(true)
  const [running, setRunning] = useState(false)

  function load() {
    setLoading(true)
    backupApi.list().then(setBackups).finally(() => setLoading(false))
  }
  useEffect(load, [])

  async function handleRunNow() {
    setRunning(true)
    try {
      const result = await backupApi.runNow()
      alert(result.message)
      load()
    } catch (err) {
      alert(apiErrorMessage(err))
    } finally {
      setRunning(false)
    }
  }

  const columns = [
    { key: 'fileName', header: 'File' },
    { key: 'sizeBytes', header: 'Size', render: (r) => formatBytes(r.sizeBytes) },
    { key: 'createdAtUtc', header: 'Created', render: (r) => new Date(r.createdAtUtc).toLocaleString() },
  ]

  return (
    <div>
      <PageHeader
        title="Database Backups"
        subtitle="Automatic nightly SQL Server backups, kept for 14 days by default."
        actions={<Button icon={running ? RefreshCw : DatabaseBackup} onClick={handleRunNow} disabled={running}>
          {running ? 'Running…' : 'Run backup now'}
        </Button>}
      />
      <div className="glass-panel p-2">
        <DataTable columns={columns} rows={backups} loading={loading} emptyLabel="No backups have been created yet." />
      </div>
    </div>
  )
}
