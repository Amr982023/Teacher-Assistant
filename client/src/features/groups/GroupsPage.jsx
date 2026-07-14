import { useEffect, useState } from 'react'
import { Plus, Trash2, Users } from 'lucide-react'
import { groupsApi, lookupsApi, studentsApi } from '../../api/endpoints'
import { apiErrorMessage } from '../../api/client'
import DataTable from '../../components/ui/DataTable'
import Modal from '../../components/ui/Modal'
import PageHeader from '../../components/ui/PageHeader'
import Button from '../../components/ui/Button'
import { Input, Select, Badge } from '../../components/ui/primitives'
import PermissionGate from '../../components/ui/PermissionGate'
import { PERMISSIONS } from '../../lib/permissions'

export default function GroupsPage() {
  const [groups, setGroups] = useState([])
  const [handlers, setHandlers] = useState([])
  const [students, setStudents] = useState([])
  const [loading, setLoading] = useState(true)
  const [modalOpen, setModalOpen] = useState(false)
  const [enrollOpen, setEnrollOpen] = useState(null) // group row
  const [form, setForm] = useState({ name: '', subjectGradeHandlerId: '', firstSessionDate: '' })
  const [enrollStudentId, setEnrollStudentId] = useState('')
  const [groupStudents, setGroupStudents] = useState([])
  const [error, setError] = useState('')

  function load() {
    setLoading(true)
    Promise.all([groupsApi.list(), lookupsApi.subjectGradeHandlers(), studentsApi.list()])
      .then(([g, h, s]) => { setGroups(g); setHandlers(h); setStudents(s) })
      .finally(() => setLoading(false))
  }
  useEffect(load, [])

  async function handleSubmit(e) {
    e.preventDefault()
    setError('')
    try {
      await groupsApi.create({
        name: form.name,
        subjectGradeHandlerId: Number(form.subjectGradeHandlerId),
        firstSessionDate: new Date(form.firstSessionDate).toISOString(),
      })
      setModalOpen(false)
      setForm({ name: '', subjectGradeHandlerId: '', firstSessionDate: '' })
      load()
    } catch (err) {
      setError(apiErrorMessage(err))
    }
  }

  async function handleDelete(id) {
    if (!confirm('Delete this group?')) return
    try { await groupsApi.remove(id); load() } catch (err) { alert(apiErrorMessage(err)) }
  }

  async function openEnroll(row) {
    setEnrollOpen(row)
    setEnrollStudentId('')
    const list = await groupsApi.students(row.id)
    setGroupStudents(list)
  }

  async function handleEnroll() {
    if (!enrollStudentId) return
    try {
      await groupsApi.enroll(enrollOpen.id, Number(enrollStudentId))
      const list = await groupsApi.students(enrollOpen.id)
      setGroupStudents(list)
      setEnrollStudentId('')
    } catch (err) {
      alert(apiErrorMessage(err))
    }
  }

  async function handleUnenroll(studentId) {
    try {
      await groupsApi.unenroll(enrollOpen.id, studentId)
      const list = await groupsApi.students(enrollOpen.id)
      setGroupStudents(list)
    } catch (err) {
      alert(apiErrorMessage(err))
    }
  }

  const columns = [
    { key: 'name', header: 'Group name' },
    { key: 'subject', header: 'Subject', render: (r) => r.subjectGrade?.subject?.name || '—' },
    { key: 'grade', header: 'Grade', render: (r) => r.subjectGrade?.grade?.name || '—' },
    {
      key: 'firstSessionDate', header: 'First session',
      render: (r) => (r.firstSessionDate ? new Date(r.firstSessionDate).toLocaleDateString() : '—'),
    },
  ]

  return (
    <div>
      <PageHeader
        title="Groups"
        subtitle="Class groups grouped by subject and grade."
        actions={
          <PermissionGate permission={PERMISSIONS.ManageGroups}>
            <Button icon={Plus} onClick={() => setModalOpen(true)}>Add group</Button>
          </PermissionGate>
        }
      />

      <div className="glass-panel p-2">
        <DataTable
          columns={columns}
          rows={groups}
          loading={loading}
          emptyLabel="No groups yet."
          actions={(row) => (
            <div className="flex items-center justify-end gap-1">
              <button onClick={() => openEnroll(row)} className="p-2 rounded-lg hover:bg-black/5 dark:hover:bg-white/10" title="Manage students">
                <Users size={15} />
              </button>
              <PermissionGate permission={PERMISSIONS.ManageGroups}>
                <button onClick={() => handleDelete(row.id)} className="p-2 rounded-lg hover:bg-red-500/10 text-red-500">
                  <Trash2 size={15} />
                </button>
              </PermissionGate>
            </div>
          )}
        />
      </div>

      <Modal open={modalOpen} onClose={() => setModalOpen(false)} title="Add group">
        <form onSubmit={handleSubmit} className="flex flex-col gap-3">
          <Input label="Group name" value={form.name} onChange={(e) => setForm({ ...form, name: e.target.value })} required />
          <Select
            label="Subject / Grade"
            value={form.subjectGradeHandlerId}
            onChange={(e) => setForm({ ...form, subjectGradeHandlerId: e.target.value })}
            required
          >
            <option value="" disabled>Select subject & grade</option>
            {handlers.map((h) => (
              <option key={h.id} value={h.id}>{h.subject?.name} — {h.grade?.name} ({h.sessionFees})</option>
            ))}
          </Select>
          <Input
            label="First session date"
            type="date"
            value={form.firstSessionDate}
            onChange={(e) => setForm({ ...form, firstSessionDate: e.target.value })}
            required
          />
          {error && <p className="text-sm text-red-500">{error}</p>}
          <div className="flex justify-end gap-2 mt-2">
            <Button type="button" variant="ghost" onClick={() => setModalOpen(false)}>Cancel</Button>
            <Button type="submit">Add group</Button>
          </div>
        </form>
      </Modal>

      <Modal open={!!enrollOpen} onClose={() => setEnrollOpen(null)} title={`Students in "${enrollOpen?.name}"`}>
        <div className="flex flex-col gap-3">
          <div className="flex gap-2">
            <Select value={enrollStudentId} onChange={(e) => setEnrollStudentId(e.target.value)} className="flex-1">
              <option value="">Select a student to enroll</option>
              {students.map((s) => (
                <option key={s.id} value={s.id}>{s.fullName} ({s.code})</option>
              ))}
            </Select>
            <Button onClick={handleEnroll} disabled={!enrollStudentId}>Enroll</Button>
          </div>
          <div className="flex flex-col gap-1.5 max-h-64 overflow-y-auto">
            {groupStudents.length === 0 && <p className="text-sm text-[color:var(--text-muted)]">No students enrolled yet.</p>}
            {groupStudents.map((link) => (
              <div key={link.studentId} className="flex items-center justify-between glass rounded-xl px-3 py-2">
                <Badge tone="accent">{link.student?.fullName || `Student #${link.studentId}`}</Badge>
                <button onClick={() => handleUnenroll(link.studentId)} className="p-1.5 rounded-lg hover:bg-red-500/10 text-red-500">
                  <Trash2 size={14} />
                </button>
              </div>
            ))}
          </div>
        </div>
      </Modal>
    </div>
  )
}
