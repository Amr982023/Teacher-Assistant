import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import { Plus, Trash2, BellRing, ClipboardCheck, Search } from "lucide-react";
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
  const [groupSearch, setGroupSearch] = useState("");
  const [groupDropdownOpen, setGroupDropdownOpen] = useState(false);
  const [form, setForm] = useState({
    groupId: "",
    sessionNumber: 1,
    sessionDateTime: "",
    statusId: "",
  });
  const [error, setError] = useState("");
  const filteredGroups = groups.filter((group) => {
    const query = groupSearch.trim().toLowerCase();
    return (
      !query ||
      [
        group.name,
        group.subjectGrade?.subject?.name,
        group.subjectGrade?.grade?.name,
      ]
        .filter(Boolean)
        .some((value) => value.toLowerCase().includes(query))
    );
  });

  function selectGroup(group) {
    setForm({ ...form, groupId: String(group.id) });
    setGroupSearch(group.name);
    setGroupDropdownOpen(false);
  }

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
    if (!form.groupId) {
      setError("Select a group from the list.");
      return;
    }

    try {
      // Convert datetime-local (user's local time) to ISO string with timezone
      // datetime-local format: "2026-12-08T20:16" represents user's local time
      // We need to send it as an ISO string that the backend can properly interpret
      const sessionDate = form.sessionDateTime
        ? new Date(form.sessionDateTime).toISOString()
        : "";

      await sessionsApi.create({
        groupId: Number(form.groupId),
        sessionNumber: Number(form.sessionNumber),
        sessionDateTime: sessionDate,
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
            <Button
              icon={Plus}
              onClick={() => {
                setForm({
                  groupId: "",
                  sessionNumber: 1,
                  sessionDateTime: "",
                  statusId: "",
                });
                setGroupSearch("");
                setGroupDropdownOpen(false);
                setError("");
                setModalOpen(true);
              }}
            >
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
          <div className="relative">
            <div className="relative">
              <Search
                size={14}
                className="absolute left-3 top-1/2 -translate-y-1/2 text-[color:var(--text-muted)]"
              />
              <Input
                label="Group"
                className="pl-8"
                placeholder="Search groups..."
                value={groupSearch}
                onChange={(e) => {
                  setGroupSearch(e.target.value);
                  setForm({ ...form, groupId: "" });
                  setGroupDropdownOpen(true);
                }}
                onFocus={() => setGroupDropdownOpen(true)}
                onBlur={() =>
                  setTimeout(() => setGroupDropdownOpen(false), 150)
                }
                required
              />
            </div>
            {groupDropdownOpen && (
              <div
                className="absolute z-10 mt-1 w-full max-h-48 overflow-y-auto glass-panel rounded-xl shadow-lg"
                style={{ backgroundColor: "rgb(var(--surface))" }}
              >
                {filteredGroups.length === 0 ? (
                  <p className="text-sm text-[color:var(--text-muted)] px-3 py-2">
                    No matching groups.
                  </p>
                ) : (
                  filteredGroups.map((group) => (
                    <button
                      type="button"
                      key={group.id}
                      onMouseDown={(e) => e.preventDefault()}
                      onClick={() => selectGroup(group)}
                      className="w-full text-left px-3 py-2 text-sm hover:bg-black/5 dark:hover:bg-white/10"
                    >
                      <span className="block">{group.name}</span>
                      {(group.subjectGrade?.subject?.name ||
                        group.subjectGrade?.grade?.name) && (
                        <span className="block text-xs text-[color:var(--text-muted)]">
                          {[
                            group.subjectGrade?.subject?.name,
                            group.subjectGrade?.grade?.name,
                          ]
                            .filter(Boolean)
                            .join(" — ")}
                        </span>
                      )}
                    </button>
                  ))
                )}
              </div>
            )}
          </div>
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
