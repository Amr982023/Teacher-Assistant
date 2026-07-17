import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import { Plus, Trash2, BellRing, ClipboardCheck } from "lucide-react";
import { sessionsApi, groupsApi, lookupsApi } from "../../api/endpoints";
import { apiErrorMessage } from "../../api/client";
import DataTable from "../../components/ui/DataTable";
import Modal from "../../components/ui/Modal";
import PageHeader from "../../components/ui/PageHeader";
import Button from "../../components/ui/Button";
import { Input, Select, Badge } from "../../components/ui/primitives";
import PermissionGate from "../../components/ui/PermissionGate";
import { PERMISSIONS } from "../../lib/permissions";

export default function SessionsPage() {
  const navigate = useNavigate();
  const [sessions, setSessions] = useState([]);
  const [groups, setGroups] = useState([]);
  const [statuses, setStatuses] = useState([]);
  const [loading, setLoading] = useState(true);
  const [modalOpen, setModalOpen] = useState(false);
  const [form, setForm] = useState({
    groupId: "",
    sessionNumber: 1,
    sessionDateTime: "",
    statusId: "",
  });
  const [error, setError] = useState("");

  function load() {
    setLoading(true);
    Promise.all([
      sessionsApi.list(),
      groupsApi.list(),
      lookupsApi.sessionStatuses(),
    ])
      .then(([se, g, st]) => {
        setSessions(se);
        setGroups(g);
        setStatuses(st);
      })
      .finally(() => setLoading(false));
  }
  useEffect(load, []);

  async function handleSubmit(e) {
    e.preventDefault();
    setError("");
    try {
      await sessionsApi.create({
        groupId: Number(form.groupId),
        sessionNumber: Number(form.sessionNumber),
        sessionDateTime: new Date(form.sessionDateTime).toISOString(),
        statusId: Number(form.statusId),
      });
      setModalOpen(false);
      load();
    } catch (err) {
      setError(apiErrorMessage(err));
    }
  }

  async function handleDelete(id) {
    if (!confirm("Delete this session?")) return;
    try {
      await sessionsApi.remove(id);
      load();
    } catch (err) {
      alert(apiErrorMessage(err));
    }
  }

  async function handleCancelNotify(id) {
    if (
      !confirm("Notify all enrolled students that this session was cancelled?")
    )
      return;
    try {
      await sessionsApi.cancelNotify(id, {
        sendEmail: true,
        sendWhatsApp: true,
      });
      alert("Notifications sent.");
    } catch (err) {
      alert(apiErrorMessage(err));
    }
  }

  const columns = [
    { key: "group", header: "Group", render: (r) => r.group?.name || "—" },
    { key: "sessionNumber", header: "#" },
    {
      key: "sessionDateTime",
      header: "Date & time",
      render: (r) => new Date(r.sessionDateTime).toLocaleString(),
    },
    {
      key: "status",
      header: "Status",
      render: (r) => <Badge tone="accent">{r.status?.name}</Badge>,
    },
  ];

  return (
    <div>
      <PageHeader
        title="Class Sessions"
        subtitle="Scheduled sessions across all groups."
        actions={
          <PermissionGate permission={PERMISSIONS.ManageSessions}>
            <Button icon={Plus} onClick={() => setModalOpen(true)}>
              Add session
            </Button>
          </PermissionGate>
        }
      />

      <div className="glass-panel p-2">
        <DataTable
          columns={columns}
          rows={sessions}
          loading={loading}
          emptyLabel="No sessions scheduled yet."
          actions={(row) => (
            <div className="flex items-center justify-end gap-1">
              <PermissionGate permission={PERMISSIONS.ViewAttendance}>
                <button
                  onClick={() => navigate(`/sessions/${row.id}/attendance`)}
                  className="p-2 rounded-lg hover:bg-black/5 dark:hover:bg-white/10"
                  title="Attendance"
                >
                  <ClipboardCheck size={15} />
                </button>
              </PermissionGate>
              <PermissionGate permission={PERMISSIONS.ManageSessions}>
                <button
                  onClick={() => handleCancelNotify(row.id)}
                  className="p-2 rounded-lg hover:bg-black/5 dark:hover:bg-white/10"
                  title="Notify cancellation"
                >
                  <BellRing size={15} />
                </button>
                <button
                  onClick={() => handleDelete(row.id)}
                  className="p-2 rounded-lg hover:bg-red-500/10 text-red-500"
                >
                  <Trash2 size={15} />
                </button>
              </PermissionGate>
            </div>
          )}
        />
      </div>

      <Modal
        open={modalOpen}
        onClose={() => setModalOpen(false)}
        title="Add session"
      >
        <form onSubmit={handleSubmit} className="flex flex-col gap-3">
          <Select
            label="Group"
            value={form.groupId}
            onChange={(e) => setForm({ ...form, groupId: e.target.value })}
            required
          >
            <option value="" disabled>
              Select group
            </option>
            {groups.map((g) => (
              <option key={g.id} value={g.id}>
                {g.name}
              </option>
            ))}
          </Select>
          <div className="grid grid-cols-2 gap-3">
            <Input
              label="Session #"
              type="number"
              min={1}
              value={form.sessionNumber}
              onChange={(e) =>
                setForm({ ...form, sessionNumber: e.target.value })
              }
              required
            />
            <Select
              label="Status"
              value={form.statusId}
              onChange={(e) => setForm({ ...form, statusId: e.target.value })}
              required
            >
              <option value="" disabled>
                Select status
              </option>
              {statuses.map((s) => (
                <option key={s.id} value={s.id}>
                  {s.name}
                </option>
              ))}
            </Select>
          </div>
          <Input
            label="Date & time"
            type="datetime-local"
            value={form.sessionDateTime}
            onChange={(e) =>
              setForm({ ...form, sessionDateTime: e.target.value })
            }
            required
          />
          {error && <p className="text-sm text-red-500">{error}</p>}
          <div className="flex justify-end gap-2 mt-2">
            <Button
              type="button"
              variant="ghost"
              onClick={() => setModalOpen(false)}
            >
              Cancel
            </Button>
            <Button type="submit">Add session</Button>
          </div>
        </form>
      </Modal>
    </div>
  );
}
