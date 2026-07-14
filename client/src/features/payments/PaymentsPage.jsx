import { useEffect, useState } from 'react'
import { Plus, Send } from 'lucide-react'
import { paymentsApi, studentsApi } from '../../api/endpoints'
import { apiErrorMessage } from '../../api/client'
import DataTable from '../../components/ui/DataTable'
import Modal from '../../components/ui/Modal'
import PageHeader from '../../components/ui/PageHeader'
import Button from '../../components/ui/Button'
import { Input, Select } from '../../components/ui/primitives'
import PermissionGate from '../../components/ui/PermissionGate'
import { PERMISSIONS } from '../../lib/permissions'

const MONTHS = Array.from({ length: 12 }, (_, i) => i + 1)

export default function PaymentsPage() {
  const [students, setStudents] = useState([])
  const [selectedStudent, setSelectedStudent] = useState('')
  const [payments, setPayments] = useState([])
  const [loading, setLoading] = useState(false)
  const [modalOpen, setModalOpen] = useState(false)
  const [form, setForm] = useState({ amount: '', month: new Date().getMonth() + 1 })
  const [error, setError] = useState('')

  useEffect(() => { studentsApi.list().then(setStudents) }, [])

  function loadPayments(studentId) {
    if (!studentId) { setPayments([]); return }
    setLoading(true)
    paymentsApi.byStudent(studentId).then(setPayments).finally(() => setLoading(false))
  }

  useEffect(() => loadPayments(selectedStudent), [selectedStudent])

  async function handleSubmit(e) {
    e.preventDefault()
    setError('')
    try {
      const created = await paymentsApi.create({
        studentId: Number(selectedStudent), amount: Number(form.amount), month: Number(form.month),
      })
      await paymentsApi.notify(created.id, { sendEmail: true, sendWhatsApp: true })
      setModalOpen(false)
      setForm({ amount: '', month: new Date().getMonth() + 1 })
      loadPayments(selectedStudent)
    } catch (err) {
      setError(apiErrorMessage(err))
    }
  }

  const columns = [
    { key: 'amount', header: 'Amount', render: (r) => new Intl.NumberFormat(undefined, { style: 'currency', currency: 'USD' }).format(r.amount) },
    { key: 'month', header: 'Month' },
    { key: 'dateTime', header: 'Recorded on', render: (r) => new Date(r.dateTime).toLocaleString() },
  ]

  return (
    <div>
      <PageHeader
        title="Payments"
        subtitle="Record and review student payments."
        actions={
          <PermissionGate permission={PERMISSIONS.ManagePayments}>
            <Button icon={Plus} onClick={() => setModalOpen(true)} disabled={!selectedStudent}>Record payment</Button>
          </PermissionGate>
        }
      />

      <div className="glass-panel p-5 mb-4">
        <Select label="Student" value={selectedStudent} onChange={(e) => setSelectedStudent(e.target.value)}>
          <option value="">Select a student to view their payments</option>
          {students.map((s) => <option key={s.id} value={s.id}>{s.fullName} ({s.code})</option>)}
        </Select>
      </div>

      <div className="glass-panel p-2">
        <DataTable columns={columns} rows={payments} loading={loading} emptyLabel="Select a student to see their payment history." />
      </div>

      <Modal open={modalOpen} onClose={() => setModalOpen(false)} title="Record payment">
        <form onSubmit={handleSubmit} className="flex flex-col gap-3">
          <Input label="Amount" type="number" min={0.01} step="0.01" value={form.amount} onChange={(e) => setForm({ ...form, amount: e.target.value })} required />
          <Select label="Month" value={form.month} onChange={(e) => setForm({ ...form, month: e.target.value })}>
            {MONTHS.map((m) => <option key={m} value={m}>{m}</option>)}
          </Select>
          {error && <p className="text-sm text-red-500">{error}</p>}
          <p className="text-xs text-[color:var(--text-muted)]">The student will be notified by e-mail/WhatsApp once saved.</p>
          <div className="flex justify-end gap-2 mt-2">
            <Button type="button" variant="ghost" onClick={() => setModalOpen(false)}>Cancel</Button>
            <Button type="submit" icon={Send}>Record & notify</Button>
          </div>
        </form>
      </Modal>
    </div>
  )
}
