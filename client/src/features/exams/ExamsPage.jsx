import { useEffect, useState } from 'react'
import { Plus, Trash2, ListChecks, Send } from 'lucide-react'
import { examsApi, examResultsApi, groupsApi, lookupsApi, studentsApi } from '../../api/endpoints'
import { apiErrorMessage } from '../../api/client'
import DataTable from '../../components/ui/DataTable'
import Modal from '../../components/ui/Modal'
import PageHeader from '../../components/ui/PageHeader'
import Button from '../../components/ui/Button'
import { Input, Select, Badge } from '../../components/ui/primitives'
import PermissionGate from '../../components/ui/PermissionGate'
import { PERMISSIONS } from '../../lib/permissions'

export default function ExamsPage() {
  const [exams, setExams] = useState([])
  const [groups, setGroups] = useState([])
  const [statuses, setStatuses] = useState([])
  const [students, setStudents] = useState([])
  const [loading, setLoading] = useState(true)
  const [modalOpen, setModalOpen] = useState(false)
  const [resultsOpen, setResultsOpen] = useState(null) // exam row
  const [examResults, setExamResults] = useState([])
  const [form, setForm] = useState({ groupId: '', name: '', fullMark: 100, examDate: '' })
  const [resultForm, setResultForm] = useState({ studentId: '', statusId: '', resultScore: '', exceptFullMark: false })
  const [error, setError] = useState('')

  function load() {
    setLoading(true)
    Promise.all([examsApi.list(), groupsApi.list(), lookupsApi.examStatuses(), studentsApi.list()])
      .then(([e, g, st, s]) => { setExams(e); setGroups(g); setStatuses(st); setStudents(s) })
      .finally(() => setLoading(false))
  }
  useEffect(load, [])

  async function handleSubmit(e) {
    e.preventDefault()
    setError('')
    try {
      await examsApi.create({
        groupId: Number(form.groupId), name: form.name,
        fullMark: Number(form.fullMark), examDate: new Date(form.examDate).toISOString(),
      })
      setModalOpen(false)
      load()
    } catch (err) {
      setError(apiErrorMessage(err))
    }
  }

  async function handleDelete(id) {
    if (!confirm('Delete this exam?')) return
    try { await examsApi.remove(id); load() } catch (err) { alert(apiErrorMessage(err)) }
  }

  async function openResults(exam) {
    setResultsOpen(exam)
    setResultForm({ studentId: '', statusId: '', resultScore: '', exceptFullMark: false })
  }

  async function handleAddResult() {
    try {
      const created = await examResultsApi.create({
        examId: resultsOpen.id,
        studentId: Number(resultForm.studentId),
        statusId: Number(resultForm.statusId),
        resultScore: Number(resultForm.resultScore),
        exceptFullMark: resultForm.exceptFullMark,
      })
      await examResultsApi.publishNotify(created.id, { sendEmail: true, sendWhatsApp: true })
      alert('Result saved and student notified.')
      setResultForm({ studentId: '', statusId: '', resultScore: '', exceptFullMark: false })
    } catch (err) {
      alert(apiErrorMessage(err))
    }
  }

  const columns = [
    { key: 'name', header: 'Exam' },
    { key: 'group', header: 'Group', render: (r) => r.group?.name || '—' },
    { key: 'fullMark', header: 'Full mark' },
    { key: 'examDate', header: 'Date', render: (r) => new Date(r.examDate).toLocaleDateString() },
  ]

  return (
    <div>
      <PageHeader
        title="Exams"
        subtitle="Schedule exams and publish results."
        actions={
          <PermissionGate permission={PERMISSIONS.ManageExams}>
            <Button icon={Plus} onClick={() => setModalOpen(true)}>Add exam</Button>
          </PermissionGate>
        }
      />

      <div className="glass-panel p-2">
        <DataTable
          columns={columns}
          rows={exams}
          loading={loading}
          emptyLabel="No exams scheduled yet."
          actions={(row) => (
            <div className="flex items-center justify-end gap-1">
              <PermissionGate permission={PERMISSIONS.ManageExamResults}>
                <button onClick={() => openResults(row)} className="p-2 rounded-lg hover:bg-black/5 dark:hover:bg-white/10" title="Manage results">
                  <ListChecks size={15} />
                </button>
              </PermissionGate>
              <PermissionGate permission={PERMISSIONS.ManageExams}>
                <button onClick={() => handleDelete(row.id)} className="p-2 rounded-lg hover:bg-red-500/10 text-red-500">
                  <Trash2 size={15} />
                </button>
              </PermissionGate>
            </div>
          )}
        />
      </div>

      <Modal open={modalOpen} onClose={() => setModalOpen(false)} title="Add exam">
        <form onSubmit={handleSubmit} className="flex flex-col gap-3">
          <Select label="Group" value={form.groupId} onChange={(e) => setForm({ ...form, groupId: e.target.value })} required>
            <option value="" disabled>Select group</option>
            {groups.map((g) => <option key={g.id} value={g.id}>{g.name}</option>)}
          </Select>
          <Input label="Exam name" value={form.name} onChange={(e) => setForm({ ...form, name: e.target.value })} required />
          <div className="grid grid-cols-2 gap-3">
            <Input label="Full mark" type="number" min={1} value={form.fullMark} onChange={(e) => setForm({ ...form, fullMark: e.target.value })} required />
            <Input label="Exam date" type="date" value={form.examDate} onChange={(e) => setForm({ ...form, examDate: e.target.value })} required />
          </div>
          {error && <p className="text-sm text-red-500">{error}</p>}
          <div className="flex justify-end gap-2 mt-2">
            <Button type="button" variant="ghost" onClick={() => setModalOpen(false)}>Cancel</Button>
            <Button type="submit">Add exam</Button>
          </div>
        </form>
      </Modal>

      <Modal open={!!resultsOpen} onClose={() => setResultsOpen(null)} title={`Results — ${resultsOpen?.name}`} width="max-w-xl">
        <div className="flex flex-col gap-3">
          <div className="grid grid-cols-2 gap-3">
            <Select label="Student" value={resultForm.studentId} onChange={(e) => setResultForm({ ...resultForm, studentId: e.target.value })}>
              <option value="">Select student</option>
              {students.map((s) => <option key={s.id} value={s.id}>{s.fullName}</option>)}
            </Select>
            <Select label="Status" value={resultForm.statusId} onChange={(e) => setResultForm({ ...resultForm, statusId: e.target.value })}>
              <option value="">Select status</option>
              {statuses.map((s) => <option key={s.id} value={s.id}>{s.name}</option>)}
            </Select>
          </div>
          <Input label="Score" type="number" min={0} value={resultForm.resultScore} onChange={(e) => setResultForm({ ...resultForm, resultScore: e.target.value })} />
          <label className="flex items-center gap-2 text-sm">
            <input type="checkbox" checked={resultForm.exceptFullMark} onChange={(e) => setResultForm({ ...resultForm, exceptFullMark: e.target.checked })} />
            Exempted from full mark
          </label>
          <Button icon={Send} onClick={handleAddResult} disabled={!resultForm.studentId || !resultForm.statusId}>
            Save & notify student
          </Button>
          <p className="text-xs text-[color:var(--text-muted)]">
            Saving a result immediately e-mails (and WhatsApps) the student their score.
          </p>
        </div>
      </Modal>
    </div>
  )
}
