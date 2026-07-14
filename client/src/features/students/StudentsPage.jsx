import { useEffect, useState } from 'react'
import { Plus, Pencil, Trash2 } from 'lucide-react'
import { studentsApi, lookupsApi } from '../../api/endpoints'
import { apiErrorMessage } from '../../api/client'
import DataTable from '../../components/ui/DataTable'
import Modal from '../../components/ui/Modal'
import PageHeader from '../../components/ui/PageHeader'
import Button from '../../components/ui/Button'
import { Input, Select } from '../../components/ui/primitives'
import PermissionGate from '../../components/ui/PermissionGate'
import { PERMISSIONS } from '../../lib/permissions'

const emptyForm = {
  firstName: '', lastName: '', midName: '', phone: '', gender: 'Male',
  code: '', guardianPhone: '', gradeId: '', email: '',
}

export default function StudentsPage() {
  const [students, setStudents] = useState([])
  const [grades, setGrades] = useState([])
  const [loading, setLoading] = useState(true)
  const [modalOpen, setModalOpen] = useState(false)
  const [editingId, setEditingId] = useState(null)
  const [form, setForm] = useState(emptyForm)
  const [error, setError] = useState('')

  function load() {
    setLoading(true)
    Promise.all([studentsApi.list(), lookupsApi.grades()])
      .then(([s, g]) => {
        setStudents(s)
        setGrades(g)
      })
      .finally(() => setLoading(false))
  }

  useEffect(load, [])

  function openCreate() {
    setEditingId(null)
    setForm(emptyForm)
    setError('')
    setModalOpen(true)
  }

  function openEdit(row) {
    setEditingId(row.id)
    setForm({
      firstName: row.firstName, lastName: row.lastName, midName: row.midName || '',
      phone: row.personalPhone, gender: row.gender, code: row.code,
      guardianPhone: row.guardianPhone, gradeId: row.gradeId ?? row.grade?.id ?? '', email: row.email || '',
    })
    setError('')
    setModalOpen(true)
  }

  async function handleSubmit(e) {
    e.preventDefault()
    setError('')
    const payload = { ...form, gradeId: Number(form.gradeId), midName: form.midName || null, email: form.email || null }
    try {
      if (editingId) await studentsApi.update(editingId, payload)
      else await studentsApi.create(payload)
      setModalOpen(false)
      load()
    } catch (err) {
      setError(apiErrorMessage(err))
    }
  }

  async function handleDelete(id) {
    if (!confirm('Delete this student? This cannot be undone.')) return
    try {
      await studentsApi.remove(id)
      load()
    } catch (err) {
      alert(apiErrorMessage(err))
    }
  }

  const columns = [
    { key: 'code', header: 'Code' },
    { key: 'fullName', header: 'Name' },
    { key: 'personalPhone', header: 'Phone' },
    { key: 'guardianPhone', header: 'Guardian phone' },
    { key: 'grade', header: 'Grade', render: (r) => r.grade?.name || '—' },
  ]

  return (
    <div>
      <PageHeader
        title="Students"
        subtitle="Manage enrolled students and their contact details."
        actions={
          <PermissionGate permission={PERMISSIONS.ManageStudents}>
            <Button icon={Plus} onClick={openCreate}>Add student</Button>
          </PermissionGate>
        }
      />

      <div className="glass-panel p-2">
        <DataTable
          columns={columns}
          rows={students}
          loading={loading}
          emptyLabel="No students yet — add your first one to get started."
          actions={(row) => (
            <PermissionGate permission={PERMISSIONS.ManageStudents}>
              <div className="flex items-center justify-end gap-1">
                <button onClick={() => openEdit(row)} className="p-2 rounded-lg hover:bg-black/5 dark:hover:bg-white/10">
                  <Pencil size={15} />
                </button>
                <button onClick={() => handleDelete(row.id)} className="p-2 rounded-lg hover:bg-red-500/10 text-red-500">
                  <Trash2 size={15} />
                </button>
              </div>
            </PermissionGate>
          )}
        />
      </div>

      <Modal open={modalOpen} onClose={() => setModalOpen(false)} title={editingId ? 'Edit student' : 'Add student'}>
        <form onSubmit={handleSubmit} className="flex flex-col gap-3">
          <div className="grid grid-cols-2 gap-3">
            <Input label="First name" value={form.firstName} onChange={(e) => setForm({ ...form, firstName: e.target.value })} required />
            <Input label="Last name" value={form.lastName} onChange={(e) => setForm({ ...form, lastName: e.target.value })} required />
          </div>
          <Input label="Middle name (optional)" value={form.midName} onChange={(e) => setForm({ ...form, midName: e.target.value })} />
          <div className="grid grid-cols-2 gap-3">
            <Input label="Phone" value={form.phone} onChange={(e) => setForm({ ...form, phone: e.target.value })} required />
            <Select label="Gender" value={form.gender} onChange={(e) => setForm({ ...form, gender: e.target.value })}>
              <option value="Male">Male</option>
              <option value="Female">Female</option>
            </Select>
          </div>
          <div className="grid grid-cols-2 gap-3">
            <Input label="Student code" value={form.code} onChange={(e) => setForm({ ...form, code: e.target.value })} required />
            <Input label="Guardian phone" value={form.guardianPhone} onChange={(e) => setForm({ ...form, guardianPhone: e.target.value })} required />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <Select label="Grade" value={form.gradeId} onChange={(e) => setForm({ ...form, gradeId: e.target.value })} required>
              <option value="" disabled>Select grade</option>
              {grades.map((g) => (
                <option key={g.id} value={g.id}>{g.name}</option>
              ))}
            </Select>
            <Input label="Email (optional)" type="email" value={form.email} onChange={(e) => setForm({ ...form, email: e.target.value })} />
          </div>

          {error && <p className="text-sm text-red-500">{error}</p>}

          <div className="flex justify-end gap-2 mt-2">
            <Button type="button" variant="ghost" onClick={() => setModalOpen(false)}>Cancel</Button>
            <Button type="submit">{editingId ? 'Save changes' : 'Add student'}</Button>
          </div>
        </form>
      </Modal>
    </div>
  )
}
