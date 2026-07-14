import { useEffect, useState } from 'react'
import { Plus, KeyRound, Ban, CheckCircle2 } from 'lucide-react'
import { usersApi, rolesApi } from '../../api/endpoints'
import { apiErrorMessage } from '../../api/client'
import DataTable from '../../components/ui/DataTable'
import Modal from '../../components/ui/Modal'
import PageHeader from '../../components/ui/PageHeader'
import Button from '../../components/ui/Button'
import { Input, Select, Badge } from '../../components/ui/primitives'
import PermissionGate from '../../components/ui/PermissionGate'
import { PERMISSIONS } from '../../lib/permissions'

const emptyForm = {
  firstName: '', lastName: '', midName: '', phone: '', gender: 'Male',
  userName: '', email: '', password: '', roleId: '',
}

export default function UsersPage() {
  const [users, setUsers] = useState([])
  const [roles, setRoles] = useState([])
  const [loading, setLoading] = useState(true)
  const [modalOpen, setModalOpen] = useState(false)
  const [pwdModal, setPwdModal] = useState(null) // user row
  const [newPassword, setNewPassword] = useState('')
  const [form, setForm] = useState(emptyForm)
  const [error, setError] = useState('')

  function load() {
    setLoading(true)
    Promise.all([usersApi.list(), rolesApi.list()])
      .then(([u, r]) => { setUsers(u); setRoles(r) })
      .finally(() => setLoading(false))
  }
  useEffect(load, [])

  async function handleSubmit(e) {
    e.preventDefault()
    setError('')
    try {
      await usersApi.create({ ...form, midName: form.midName || null, roleId: Number(form.roleId) })
      setModalOpen(false)
      setForm(emptyForm)
      load()
    } catch (err) {
      setError(apiErrorMessage(err))
    }
  }

  async function handleRoleChange(userId, roleId) {
    try { await usersApi.assignRole(userId, Number(roleId)); load() } catch (err) { alert(apiErrorMessage(err)) }
  }

  async function handleToggleActive(row) {
    try { await usersApi.setActive(row.id, !row.isActive); load() } catch (err) { alert(apiErrorMessage(err)) }
  }

  async function handleResetPassword() {
    try {
      await usersApi.resetPassword(pwdModal.id, newPassword)
      setPwdModal(null)
      setNewPassword('')
      alert('Password updated.')
    } catch (err) {
      alert(apiErrorMessage(err))
    }
  }

  const columns = [
    { key: 'fullName', header: 'Name' },
    { key: 'userName', header: 'Username' },
    { key: 'email', header: 'Email' },
    {
      key: 'role', header: 'Role',
      render: (r) => (
        <PermissionGate permission={PERMISSIONS.ManageUsers} fallback={<Badge tone="accent">{r.roleName || '—'}</Badge>}>
          <Select value={r.roleId || ''} onChange={(e) => handleRoleChange(r.id, e.target.value)} className="!py-1.5 !text-xs w-40">
            <option value="" disabled>Assign role</option>
            {roles.map((role) => <option key={role.id} value={role.id}>{role.name}</option>)}
          </Select>
        </PermissionGate>
      ),
    },
    {
      key: 'isActive', header: 'Status',
      render: (r) => <Badge tone={r.isActive ? 'success' : 'danger'}>{r.isActive ? 'Active' : 'Disabled'}</Badge>,
    },
  ]

  return (
    <div>
      <PageHeader
        title="Users"
        subtitle="Staff accounts and their assigned roles."
        actions={
          <PermissionGate permission={PERMISSIONS.ManageUsers}>
            <Button icon={Plus} onClick={() => setModalOpen(true)}>Add user</Button>
          </PermissionGate>
        }
      />

      <div className="glass-panel p-2">
        <DataTable
          columns={columns}
          rows={users}
          loading={loading}
          emptyLabel="No users yet."
          actions={(row) => (
            <PermissionGate permission={PERMISSIONS.ManageUsers}>
              <div className="flex items-center justify-end gap-1">
                <button onClick={() => setPwdModal(row)} className="p-2 rounded-lg hover:bg-black/5 dark:hover:bg-white/10" title="Reset password">
                  <KeyRound size={15} />
                </button>
                <button
                  onClick={() => handleToggleActive(row)}
                  className={`p-2 rounded-lg hover:bg-black/5 dark:hover:bg-white/10 ${row.isActive ? 'text-red-500' : 'text-green-500'}`}
                  title={row.isActive ? 'Disable account' : 'Enable account'}
                >
                  {row.isActive ? <Ban size={15} /> : <CheckCircle2 size={15} />}
                </button>
              </div>
            </PermissionGate>
          )}
        />
      </div>

      <Modal open={modalOpen} onClose={() => setModalOpen(false)} title="Add user">
        <form onSubmit={handleSubmit} className="flex flex-col gap-3">
          <div className="grid grid-cols-2 gap-3">
            <Input label="First name" value={form.firstName} onChange={(e) => setForm({ ...form, firstName: e.target.value })} required />
            <Input label="Last name" value={form.lastName} onChange={(e) => setForm({ ...form, lastName: e.target.value })} required />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <Input label="Phone" value={form.phone} onChange={(e) => setForm({ ...form, phone: e.target.value })} required />
            <Select label="Gender" value={form.gender} onChange={(e) => setForm({ ...form, gender: e.target.value })}>
              <option value="Male">Male</option>
              <option value="Female">Female</option>
            </Select>
          </div>
          <div className="grid grid-cols-2 gap-3">
            <Input label="Username" value={form.userName} onChange={(e) => setForm({ ...form, userName: e.target.value })} required />
            <Input label="Email" type="email" value={form.email} onChange={(e) => setForm({ ...form, email: e.target.value })} required />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <Input label="Password" type="password" value={form.password} onChange={(e) => setForm({ ...form, password: e.target.value })} required />
            <Select label="Role" value={form.roleId} onChange={(e) => setForm({ ...form, roleId: e.target.value })} required>
              <option value="" disabled>Select role</option>
              {roles.map((r) => <option key={r.id} value={r.id}>{r.name}</option>)}
            </Select>
          </div>
          {error && <p className="text-sm text-red-500">{error}</p>}
          <div className="flex justify-end gap-2 mt-2">
            <Button type="button" variant="ghost" onClick={() => setModalOpen(false)}>Cancel</Button>
            <Button type="submit">Add user</Button>
          </div>
        </form>
      </Modal>

      <Modal open={!!pwdModal} onClose={() => setPwdModal(null)} title={`Reset password — ${pwdModal?.fullName}`}>
        <div className="flex flex-col gap-3">
          <Input label="New password" type="password" value={newPassword} onChange={(e) => setNewPassword(e.target.value)} />
          <Button onClick={handleResetPassword} disabled={newPassword.length < 6}>Update password</Button>
        </div>
      </Modal>
    </div>
  )
}
