import { useEffect, useState } from 'react'
import { Send } from 'lucide-react'
import { notificationsApi, groupsApi, studentsApi } from '../../api/endpoints'
import { apiErrorMessage } from '../../api/client'
import DataTable from '../../components/ui/DataTable'
import PageHeader from '../../components/ui/PageHeader'
import Button from '../../components/ui/Button'
import { Card, Select, Badge } from '../../components/ui/primitives'
import PermissionGate from '../../components/ui/PermissionGate'
import { PERMISSIONS } from '../../lib/permissions'

export default function NotificationsPage() {
  const [logs, setLogs] = useState([])
  const [settings, setSettings] = useState([])
  const [groups, setGroups] = useState([])
  const [students, setStudents] = useState([])
  const [loading, setLoading] = useState(true)
  const [sendTo, setSendTo] = useState('all')
  const [groupId, setGroupId] = useState('')
  const [studentId, setStudentId] = useState('')
  const [message, setMessage] = useState('')

  function load() {
    setLoading(true)
    Promise.all([notificationsApi.logs(), notificationsApi.settings(), groupsApi.list(), studentsApi.list()])
      .then(([l, s, g, st]) => { setLogs(l); setSettings(s); setGroups(g); setStudents(st) })
      .finally(() => setLoading(false))
  }
  useEffect(load, [])

  async function handleToggle(key, current) {
    try { await notificationsApi.updateSetting(key, !current); load() } catch (err) { alert(apiErrorMessage(err)) }
  }

  async function handleSend(e) {
    e.preventDefault()
    if (!message.trim()) return
    try {
      await notificationsApi.send({
        message,
        sendTo,
        groupId: sendTo === 'group' ? Number(groupId) : null,
        studentIds: sendTo === 'specific' ? [Number(studentId)] : null,
        sendEmail: true,
        sendWhatsApp: true,
      })
      setMessage('')
      alert('Notification sent.')
    } catch (err) {
      alert(apiErrorMessage(err))
    }
  }

  const columns = [
    { key: 'studentName', header: 'Student', render: (r) => r.studentName || 'Bulk / all' },
    { key: 'eventType', header: 'Event' },
    { key: 'channel', header: 'Channel', render: (r) => <Badge tone="accent">{r.channel}</Badge> },
    {
      key: 'status', header: 'Status',
      render: (r) => <Badge tone={r.status === 'SENT' ? 'success' : r.status === 'FAILED' ? 'danger' : 'warning'}>{r.status}</Badge>,
    },
    { key: 'createdAt', header: 'When', render: (r) => new Date(r.createdAt).toLocaleString() },
  ]

  return (
    <div>
      <PageHeader title="Notifications" subtitle="Delivery logs, automatic-event toggles, and custom broadcasts." />

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-4 mb-6">
        <PermissionGate permission={PERMISSIONS.ManageNotificationSettings}>
          <Card className="lg:col-span-1">
            <p className="font-semibold mb-3">Automatic events</p>
            <div className="flex flex-col gap-2">
              {settings.map((s) => (
                <label key={s.key} className="flex items-center justify-between text-sm glass rounded-xl px-3 py-2">
                  {s.displayName}
                  <input type="checkbox" checked={s.enabled} onChange={() => handleToggle(s.key, s.enabled)} />
                </label>
              ))}
            </div>
          </Card>
        </PermissionGate>

        <PermissionGate permission={PERMISSIONS.SendNotifications}>
          <Card className="lg:col-span-2">
            <p className="font-semibold mb-3">Send a custom message</p>
            <form onSubmit={handleSend} className="flex flex-col gap-3">
              <div className="grid grid-cols-3 gap-2">
                <Select value={sendTo} onChange={(e) => setSendTo(e.target.value)}>
                  <option value="all">Everyone</option>
                  <option value="group">A group</option>
                  <option value="specific">Specific student</option>
                </Select>
                {sendTo === 'group' && (
                  <Select value={groupId} onChange={(e) => setGroupId(e.target.value)} className="col-span-2">
                    <option value="">Select group</option>
                    {groups.map((g) => <option key={g.id} value={g.id}>{g.name}</option>)}
                  </Select>
                )}
                {sendTo === 'specific' && (
                  <Select value={studentId} onChange={(e) => setStudentId(e.target.value)} className="col-span-2">
                    <option value="">Select student</option>
                    {students.map((s) => <option key={s.id} value={s.id}>{s.fullName}</option>)}
                  </Select>
                )}
              </div>
              <textarea
                className="glass-input rounded-xl px-3.5 py-2.5 text-sm w-full min-h-24"
                placeholder="Type your message…"
                value={message}
                onChange={(e) => setMessage(e.target.value)}
              />
              <Button type="submit" icon={Send} className="self-end">Send now</Button>
            </form>
          </Card>
        </PermissionGate>
      </div>

      <div className="glass-panel p-2">
        <DataTable columns={columns} rows={logs} loading={loading} emptyLabel="No notifications sent yet." />
      </div>
    </div>
  )
}
