import { useEffect, useState } from "react";
import { Mail, MessageCircle, ChevronLeft, ChevronRight } from "lucide-react";
import { notificationsApi, groupsApi } from "../../api/endpoints";
import { apiErrorMessage } from "../../api/client";
import DataTable from "../../components/ui/DataTable";
import PageHeader from "../../components/ui/PageHeader";
import Button from "../../components/ui/Button";
import { Card, Select, Badge } from "../../components/ui/primitives";
import PermissionGate from "../../components/ui/PermissionGate";
import { PERMISSIONS } from "../../lib/permissions";

const PAGE_SIZE = 20;
const DAYS_OF_WEEK = [
  "Sunday",
  "Monday",
  "Tuesday",
  "Wednesday",
  "Thursday",
  "Friday",
  "Saturday",
];

export default function NotificationsPage() {
  const [logs, setLogs] = useState([]);
  const [logsTotal, setLogsTotal] = useState(0);
  const [logsPage, setLogsPage] = useState(1);
  const [logsLoading, setLogsLoading] = useState(true);

  const [settings, setSettings] = useState([]);
  const [groups, setGroups] = useState([]);

  // custom message "send to" form state
  const [sendTo, setSendTo] = useState("all");
  const [groupId, setGroupId] = useState("");
  const [filterGroupId, setFilterGroupId] = useState("");
  const [groupStudents, setGroupStudents] = useState([]);
  const [studentId, setStudentId] = useState("");
  const [message, setMessage] = useState("");
  const [sending, setSending] = useState(null); // 'email' | 'whatsapp' | null

  // guardian digest settings
  const [digest, setDigest] = useState(null);
  const [digestSending, setDigestSending] = useState(null); // 'email' | 'whatsapp' | null

  // guardian digest — manual targeting (separate state from the custom message form above)
  const [digestSendTo, setDigestSendTo] = useState("all");
  const [digestGroupId, setDigestGroupId] = useState("");
  const [digestFilterGroupId, setDigestFilterGroupId] = useState("");
  const [digestGroupStudents, setDigestGroupStudents] = useState([]);
  const [digestStudentId, setDigestStudentId] = useState("");

  const totalPages = Math.max(1, Math.ceil(logsTotal / PAGE_SIZE));

  function loadLogs(page = logsPage) {
    setLogsLoading(true);
    notificationsApi
      .logs(page, PAGE_SIZE)
      .then((res) => {
        setLogs(res.items);
        setLogsTotal(res.totalCount);
        setLogsPage(res.page);
      })
      .catch((err) => alert(apiErrorMessage(err)))
      .finally(() => setLogsLoading(false));
  }

  function loadStatic() {
    Promise.all([notificationsApi.settings(), groupsApi.list()])
      .then(([s, g]) => {
        setSettings(s);
        setGroups(g);
      })
      .catch((err) => alert(apiErrorMessage(err)));
  }

  function loadDigest() {
    notificationsApi
      .digestSettings()
      .then(setDigest)
      .catch((err) => alert(apiErrorMessage(err)));
  }

  useEffect(() => {
    loadLogs(1);
    loadStatic();
    loadDigest();
  }, []);

  // ---- custom message form handlers ----

  function handleSendToChange(value) {
    setSendTo(value);
    setGroupId("");
    setFilterGroupId("");
    setGroupStudents([]);
    setStudentId("");
  }

  function handleFilterGroupChange(value) {
    setFilterGroupId(value);
    setStudentId("");
    if (!value) {
      setGroupStudents([]);
      return;
    }
    groupsApi
      .students(value)
      .then(setGroupStudents)
      .catch((err) => alert(apiErrorMessage(err)));
  }

  async function handleToggle(key, current) {
    try {
      await notificationsApi.updateSetting(key, !current);
      loadStatic();
    } catch (err) {
      alert(apiErrorMessage(err));
    }
  }

  async function handleSend(channel) {
    if (!message.trim()) return;
    if (sendTo === "group" && !groupId) return;
    if (sendTo === "specific" && !studentId) return;

    setSending(channel);
    try {
      await notificationsApi.send({
        message,
        sendTo,
        groupId: sendTo === "group" ? Number(groupId) : null,
        studentIds: sendTo === "specific" ? [Number(studentId)] : null,
        sendEmail: channel === "email",
        sendWhatsApp: channel === "whatsapp",
      });
      setMessage("");
      alert(
        `Notification sent via ${channel === "email" ? "Email" : "WhatsApp"}.`,
      );
      loadLogs(1);
    } catch (err) {
      alert(apiErrorMessage(err));
    } finally {
      setSending(null);
    }
  }

  // ---- digest settings handlers ----

  async function handleDigestFieldChange(field, value) {
    const updated = { ...digest, [field]: value };
    setDigest(updated);
    try {
      await notificationsApi.updateDigestSettings({
        enabled: updated.enabled,
        frequency: updated.frequency,
        hourOfDay: Number(updated.hourOfDay),
        dayOfWeek: updated.dayOfWeek,
      });
    } catch (err) {
      alert(apiErrorMessage(err));
    }
  }

  // ---- digest manual-targeting handlers ----

  function handleDigestSendToChange(value) {
    setDigestSendTo(value);
    setDigestGroupId("");
    setDigestFilterGroupId("");
    setDigestGroupStudents([]);
    setDigestStudentId("");
  }

  function handleDigestFilterGroupChange(value) {
    setDigestFilterGroupId(value);
    setDigestStudentId("");
    if (!value) {
      setDigestGroupStudents([]);
      return;
    }
    groupsApi
      .students(value)
      .then(setDigestGroupStudents)
      .catch((err) => alert(apiErrorMessage(err)));
  }

  async function handleSendDigestsNow(channel) {
    if (digestSendTo === "group" && !digestGroupId) return;
    if (digestSendTo === "specific" && !digestStudentId) return;

    setDigestSending(channel);
    try {
      const res = await notificationsApi.sendDigestsNow({
        sendEmail: channel === "email",
        sendWhatsApp: channel === "whatsapp",
        sendTo: digestSendTo,
        groupId: digestSendTo === "group" ? Number(digestGroupId) : null,
        studentIds:
          digestSendTo === "specific" ? [Number(digestStudentId)] : null,
      });
      alert(
        `Digests sent via ${channel === "email" ? "Email" : "WhatsApp"}: ${res.guardiansNotified} guardian(s), ${res.skipped} skipped, ${res.failed} failed.`,
      );
      loadDigest();
      loadLogs(1);
    } catch (err) {
      alert(apiErrorMessage(err));
    } finally {
      setDigestSending(null);
    }
  }

  const columns = [
    {
      key: "studentName",
      header: "Student",
      render: (r) => r.studentName || "Bulk / all",
    },
    { key: "eventType", header: "Event" },
    {
      key: "channel",
      header: "Channel",
      render: (r) => <Badge tone="accent">{r.channel}</Badge>,
    },
    {
      key: "status",
      header: "Status",
      render: (r) => (
        <Badge
          tone={
            r.status === "SENT"
              ? "success"
              : r.status === "FAILED"
                ? "danger"
                : "warning"
          }
        >
          {r.status}
        </Badge>
      ),
    },
    {
      key: "createdAt",
      header: "When",
      render: (r) => new Date(r.createdAt).toLocaleString(),
    },
  ];

  return (
    <div>
      <PageHeader
        title="Notifications"
        subtitle="Delivery logs, automatic-event toggles, guardian digests, and custom broadcasts."
      />

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-4 mb-6">
        <PermissionGate permission={PERMISSIONS.ManageNotificationSettings}>
          <Card className="lg:col-span-1">
            <p className="font-semibold mb-3">Automatic events</p>
            <p className="text-xs text-gray-500 mb-3">
              Controls the email notification for each automatic event. WhatsApp
              is unaffected.
            </p>
            <div className="flex flex-col gap-2">
              {(settings || []).map((s) => (
                <label
                  key={s.key}
                  className="flex items-center justify-between text-sm glass rounded-xl px-3 py-2"
                >
                  {s.displayName}
                  <input
                    type="checkbox"
                    checked={s.enabled}
                    onChange={() => handleToggle(s.key, s.enabled)}
                  />
                </label>
              ))}
            </div>
          </Card>
        </PermissionGate>

        <PermissionGate permission={PERMISSIONS.SendNotifications}>
          <Card className="lg:col-span-2">
            <p className="font-semibold mb-3">Send a custom message</p>
            <div className="flex flex-col gap-3">
              <div className="grid grid-cols-3 gap-2">
                <Select
                  value={sendTo}
                  onChange={(e) => handleSendToChange(e.target.value)}
                >
                  <option value="all">Everyone</option>
                  <option value="group">A group</option>
                  <option value="specific">Specific student</option>
                </Select>

                {sendTo === "group" && (
                  <Select
                    value={groupId}
                    onChange={(e) => setGroupId(e.target.value)}
                    className="col-span-2"
                  >
                    <option value="">Select group</option>
                    {(groups || []).map((g) => (
                      <option key={g.id} value={g.id}>
                        {g.name}
                      </option>
                    ))}
                  </Select>
                )}

                {sendTo === "specific" && (
                  <Select
                    value={filterGroupId}
                    onChange={(e) => handleFilterGroupChange(e.target.value)}
                    className="col-span-2"
                  >
                    <option value="">Select group first</option>
                    {groups.map((g) => (
                      <option key={g.id} value={g.id}>
                        {g.name}
                      </option>
                    ))}
                  </Select>
                )}
              </div>

              {sendTo === "specific" && filterGroupId && (
                <Select
                  value={studentId}
                  onChange={(e) => setStudentId(e.target.value)}
                >
                  <option value="">Select student</option>
                  {groupStudents.map((s) => (
                    <option key={s.id} value={s.id}>
                      {s.fullName}
                    </option>
                  ))}
                </Select>
              )}

              <textarea
                className="glass-input rounded-xl px-3.5 py-2.5 text-sm w-full min-h-24"
                placeholder="Type your message…"
                value={message}
                onChange={(e) => setMessage(e.target.value)}
              />

              <div className="flex gap-2 self-end">
                <Button
                  type="button"
                  icon={Mail}
                  disabled={sending !== null}
                  onClick={() => handleSend("email")}
                >
                  {sending === "email" ? "Sending…" : "Send via Email"}
                </Button>
                <Button
                  type="button"
                  icon={MessageCircle}
                  disabled={sending !== null}
                  onClick={() => handleSend("whatsapp")}
                >
                  {sending === "whatsapp" ? "Sending…" : "Send via WhatsApp"}
                </Button>
              </div>
            </div>
          </Card>
        </PermissionGate>

        {digest && (
          <PermissionGate permission={PERMISSIONS.ManageNotificationSettings}>
            <Card className="lg:col-span-3">
              <p className="font-semibold mb-1">Guardian digest</p>
              <p className="text-xs text-gray-500 mb-3">
                One combined message per guardian (attendance, balance, next
                exam) instead of one message per event. Siblings under the same
                guardian contact are merged into a single message.
              </p>

              <div className="grid grid-cols-1 md:grid-cols-4 gap-3 items-end mb-4">
                <label className="flex items-center gap-2 text-sm">
                  <input
                    type="checkbox"
                    checked={digest.enabled}
                    onChange={(e) =>
                      handleDigestFieldChange("enabled", e.target.checked)
                    }
                  />
                  Enabled
                </label>
                <Select
                  label="Frequency"
                  value={digest.frequency}
                  onChange={(e) =>
                    handleDigestFieldChange("frequency", e.target.value)
                  }
                >
                  <option value="Daily">Daily</option>
                  <option value="Weekly">Weekly</option>
                </Select>
                {digest.frequency === "Weekly" && (
                  <Select
                    label="Day"
                    value={digest.dayOfWeek}
                    onChange={(e) =>
                      handleDigestFieldChange("dayOfWeek", e.target.value)
                    }
                  >
                    {DAYS_OF_WEEK.map((d) => (
                      <option key={d} value={d}>
                        {d}
                      </option>
                    ))}
                  </Select>
                )}
                <Select
                  label="Hour (0-23)"
                  value={digest.hourOfDay}
                  onChange={(e) =>
                    handleDigestFieldChange("hourOfDay", e.target.value)
                  }
                >
                  {Array.from({ length: 24 }, (_, h) => (
                    <option key={h} value={h}>
                      {h}:00
                    </option>
                  ))}
                </Select>
              </div>

              <div className="border-t border-black/5 dark:border-white/10 pt-3">
                <p className="text-xs font-medium mb-2">Manual send</p>
                <div className="grid grid-cols-3 gap-2 mb-2">
                  <Select
                    value={digestSendTo}
                    onChange={(e) => handleDigestSendToChange(e.target.value)}
                  >
                    <option value="all">All guardians</option>
                    <option value="group">A group</option>
                    <option value="specific">Specific student</option>
                  </Select>

                  {digestSendTo === "group" && (
                    <Select
                      value={digestGroupId}
                      onChange={(e) => setDigestGroupId(e.target.value)}
                      className="col-span-2"
                    >
                      <option value="">Select group</option>
                      {(groups || []).map((g) => (
                        <option key={g.id} value={g.id}>
                          {g.name}
                        </option>
                      ))}
                    </Select>
                  )}

                  {digestSendTo === "specific" && (
                    <Select
                      value={digestFilterGroupId}
                      onChange={(e) =>
                        handleDigestFilterGroupChange(e.target.value)
                      }
                      className="col-span-2"
                    >
                      <option value="">Select group first</option>
                      {(groups || []).map((g) => (
                        <option key={g.id} value={g.id}>
                          {g.name}
                        </option>
                      ))}
                    </Select>
                  )}
                </div>

                {digestSendTo === "specific" && digestFilterGroupId && (
                  <Select
                    value={digestStudentId}
                    onChange={(e) => setDigestStudentId(e.target.value)}
                    className="mb-2"
                  >
                    <option value="">Select student</option>
                    {digestGroupStudents.map((s) => (
                      <option key={s.id} value={s.id}>
                        {s.fullName}
                      </option>
                    ))}
                  </Select>
                )}

                <div className="flex items-center justify-between mt-2">
                  <p className="text-xs text-gray-500">
                    {digest.lastRunAt
                      ? `Last full run: ${new Date(digest.lastRunAt).toLocaleString()}`
                      : "Never sent yet."}
                  </p>
                  <div className="flex gap-2">
                    <Button
                      type="button"
                      icon={Mail}
                      disabled={digestSending !== null}
                      onClick={() => handleSendDigestsNow("email")}
                    >
                      {digestSending === "email"
                        ? "Sending…"
                        : "Send digests (Email)"}
                    </Button>
                    <Button
                      type="button"
                      icon={MessageCircle}
                      disabled={digestSending !== null}
                      onClick={() => handleSendDigestsNow("whatsapp")}
                    >
                      {digestSending === "whatsapp"
                        ? "Sending…"
                        : "Send digests (WhatsApp)"}
                    </Button>
                  </div>
                </div>
              </div>
            </Card>
          </PermissionGate>
        )}
      </div>

      <div className="glass-panel p-2">
        <DataTable
          columns={columns}
          rows={logs}
          loading={logsLoading}
          emptyLabel="No notifications sent yet."
        />

        <div className="flex items-center justify-between px-3 py-2 text-sm text-gray-500">
          <span>
            Page {logsPage} of {totalPages} · {logsTotal} total
          </span>
          <div className="flex gap-2">
            <Button
              type="button"
              icon={ChevronLeft}
              disabled={logsPage <= 1 || logsLoading}
              onClick={() => loadLogs(logsPage - 1)}
            >
              Prev
            </Button>
            <Button
              type="button"
              icon={ChevronRight}
              disabled={logsPage >= totalPages || logsLoading}
              onClick={() => loadLogs(logsPage + 1)}
            >
              Next
            </Button>
          </div>
        </div>
      </div>
    </div>
  );
}
