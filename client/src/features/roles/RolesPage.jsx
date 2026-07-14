import { useEffect, useState } from 'react'
import { Plus, Pencil, Trash2, ShieldCheck, Lock } from 'lucide-react'
import { rolesApi } from '../../api/endpoints'
import { apiErrorMessage } from '../../api/client'
import { Card, Input, Badge } from '../../components/ui/primitives'
import Modal from '../../components/ui/Modal'
import PageHeader from '../../components/ui/PageHeader'
import Button from '../../components/ui/Button'
import PermissionGate from '../../components/ui/PermissionGate'
import { PERMISSIONS } from '../../lib/permissions'

function groupBy(list, key) {
  return list.reduce((acc, item) => {
    const k = item[key]
    acc[k] = acc[k] || []
    acc[k].push(item)
    return acc
  }, {})
}

export default function RolesPage() {
  const [roles, setRoles] = useState([])
  const [catalog, setCatalog] = useState([])
  const [loading, setLoading] = useState(true)
  const [modalOpen, setModalOpen] = useState(false)
  const [editingId, setEditingId] = useState(null)
  const [name, setName] = useState('')
  const [description, setDescription] = useState('')
  const [selected, setSelected] = useState(new Set())
  const [error, setError] = useState('')

  function load() {
    setLoading(true)
    Promise.all([rolesApi.list(), rolesApi.permissions()])
      .then(([r, c]) => { setRoles(r); setCatalog(c) })
      .finally(() => setLoading(false))
  }
  useEffect(load, [])

  function openCreate() {
    setEditingId(null)
    setName('')
    setDescription('')
    setSelected(new Set())
    setError('')
    setModalOpen(true)
  }

  function openEdit(role) {
    setEditingId(role.id)
    setName(role.name)
    setDescription(role.description || '')
    const values = catalog.filter((p) => role.permissionKeys.includes(p.key)).map((p) => p.value)
    setSelected(new Set(values))
    setError('')
    setModalOpen(true)
  }

  function toggle(value) {
    setSelected((prev) => {
      const next = new Set(prev)
      if (next.has(value)) next.delete(value)
      else next.add(value)
      return next
    })
  }

  async function handleSubmit(e) {
    e.preventDefault()
    setError('')
    const payload = { name, description: description || null, permissions: Array.from(selected) }
    try {
      if (editingId) await rolesApi.update(editingId, payload)
      else await rolesApi.create(payload)
      setModalOpen(false)
      load()
    } catch (err) {
      setError(apiErrorMessage(err))
    }
  }

  async function handleDelete(id) {
    if (!confirm('Delete this role?')) return
    try { await rolesApi.remove(id); load() } catch (err) { alert(apiErrorMessage(err)) }
  }

  const grouped = groupBy(catalog, 'group')

  return (
    <div>
      <PageHeader
        title="Roles & Permissions"
        subtitle="Build custom roles from a checklist of granular permissions."
        actions={
          <PermissionGate permission={PERMISSIONS.ManageRoles}>
            <Button icon={Plus} onClick={openCreate}>New role</Button>
          </PermissionGate>
        }
      />

      {loading ? (
        <p className="text-sm text-[color:var(--text-muted)]">Loading…</p>
      ) : (
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4">
          {roles.map((role) => (
            <Card key={role.id} className="flex flex-col gap-3">
              <div className="flex items-start justify-between">
                <div className="flex items-center gap-2">
                  <div className="h-9 w-9 rounded-xl flex items-center justify-center bg-[rgba(var(--accent),0.15)] text-[rgb(var(--accent))]">
                    {role.isSystemRole ? <Lock size={16} /> : <ShieldCheck size={16} />}
                  </div>
                  <div>
                    <p className="font-semibold">{role.name}</p>
                    <p className="text-xs text-[color:var(--text-muted)]">{role.userCount} user(s)</p>
                  </div>
                </div>
                <PermissionGate permission={PERMISSIONS.ManageRoles}>
                  {!role.isSystemRole && (
                    <div className="flex gap-1">
                      <button onClick={() => openEdit(role)} className="p-1.5 rounded-lg hover:bg-black/5 dark:hover:bg-white/10">
                        <Pencil size={14} />
                      </button>
                      <button onClick={() => handleDelete(role.id)} className="p-1.5 rounded-lg hover:bg-red-500/10 text-red-500">
                        <Trash2 size={14} />
                      </button>
                    </div>
                  )}
                </PermissionGate>
              </div>
              {role.description && <p className="text-sm text-[color:var(--text-secondary)]">{role.description}</p>}
              <div className="flex flex-wrap gap-1.5">
                {role.permissionKeys.length === catalog.length ? (
                  <Badge tone="accent">Full access</Badge>
                ) : (
                  role.permissionKeys.slice(0, 4).map((k) => <Badge key={k}>{k}</Badge>)
                )}
                {role.permissionKeys.length > 4 && role.permissionKeys.length !== catalog.length && (
                  <Badge>+{role.permissionKeys.length - 4} more</Badge>
                )}
              </div>
            </Card>
          ))}
        </div>
      )}

      <Modal open={modalOpen} onClose={() => setModalOpen(false)} title={editingId ? 'Edit role' : 'New role'} width="max-w-2xl">
        <form onSubmit={handleSubmit} className="flex flex-col gap-4">
          <div className="grid grid-cols-2 gap-3">
            <Input label="Role name" value={name} onChange={(e) => setName(e.target.value)} required autoFocus />
            <Input label="Description (optional)" value={description} onChange={(e) => setDescription(e.target.value)} />
          </div>

          <div className="max-h-80 overflow-y-auto flex flex-col gap-4 pr-1">
            {Object.entries(grouped).map(([group, perms]) => (
              <div key={group}>
                <p className="text-xs font-semibold uppercase tracking-wide text-[color:var(--text-muted)] mb-2">{group}</p>
                <div className="grid grid-cols-1 sm:grid-cols-2 gap-1.5">
                  {perms.map((p) => (
                    <label
                      key={p.key}
                      className="flex items-center gap-2 text-sm glass rounded-xl px-3 py-2 cursor-pointer hover:brightness-105"
                    >
                      <input type="checkbox" checked={selected.has(p.value)} onChange={() => toggle(p.value)} />
                      {p.displayName}
                    </label>
                  ))}
                </div>
              </div>
            ))}
          </div>

          {error && <p className="text-sm text-red-500">{error}</p>}

          <div className="flex justify-end gap-2">
            <Button type="button" variant="ghost" onClick={() => setModalOpen(false)}>Cancel</Button>
            <Button type="submit">{editingId ? 'Save changes' : 'Create role'}</Button>
          </div>
        </form>
      </Modal>
    </div>
  )
}
