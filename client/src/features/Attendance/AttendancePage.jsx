import { useEffect, useState } from "react";
import { useParams, useNavigate } from "react-router-dom";
import {
  CheckCircle2,
  XCircle,
  Mail,
  MessageCircle,
  ArrowLeft,
} from "lucide-react";
import { attendanceApi } from "../../api/endpoints";
import { apiErrorMessage } from "../../api/client";
import PageHeader from "../../components/ui/PageHeader";
import Button from "../../components/ui/Button";
import { Badge } from "../../components/ui/primitives";
import PermissionGate from "../../components/ui/PermissionGate";
import { PERMISSIONS } from "../../lib/permissions";

export default function AttendancePage() {
  const { sessionId } = useParams();
  const navigate = useNavigate();
  const [data, setData] = useState(null);
  const [loading, setLoading] = useState(true);
  const [busyId, setBusyId] = useState(null);
  const [notifying, setNotifying] = useState(null); // e.g. "absent-email", "present-whatsapp"

  function load() {
    setLoading(true);
    attendanceApi
      .bySession(sessionId)
      .then(setData)
      .catch((err) => alert(apiErrorMessage(err)))
      .finally(() => setLoading(false));
  }
  useEffect(load, [sessionId]);

  async function toggleAttendance(studentId, isPresent) {
    setBusyId(studentId);
    try {
      if (isPresent) await attendanceApi.markAbsent(sessionId, studentId);
      else await attendanceApi.markPresent(sessionId, studentId);
      load();
    } catch (err) {
      alert(apiErrorMessage(err));
    } finally {
      setBusyId(null);
    }
  }

  async function handleNotify(kind, channel) {
    const isAbsent = kind === "absent";
    const channelLabel = channel === "sendEmail" ? "email" : "WhatsApp";
    const audienceLabel = isAbsent ? "absent" : "present";

    if (
      !confirm(
        `Send a${isAbsent ? "n absence" : "n attendance confirmation"} message via ${channelLabel} to the parents of every ${audienceLabel} student?`,
      )
    )
      return;

    const busyKey = `${kind}-${channel === "sendEmail" ? "email" : "whatsapp"}`;
    setNotifying(busyKey);
    try {
      const opts = {
        sendEmail: channel === "sendEmail",
        sendWhatsApp: channel === "sendWhatsApp",
      };
      const res = isAbsent
        ? await attendanceApi.notifyAbsent(sessionId, opts)
        : await attendanceApi.notifyPresent(sessionId, opts);
      alert(
        `Sent: ${res.sent}, skipped: ${res.skipped}, failed: ${res.failed}`,
      );
      load();
    } catch (err) {
      alert(apiErrorMessage(err));
    } finally {
      setNotifying(null);
    }
  }

  if (loading || !data)
    return <div className="p-6 text-sm opacity-60">Loading attendance…</div>;

  return (
    <div>
      <PageHeader
        title={`Attendance — ${data.groupName}`}
        subtitle={`Session #${data.sessionNumber} · ${new Date(data.sessionDateTime).toLocaleString()}`}
        actions={
          <div className="flex items-center gap-2">
            <Button
              variant="ghost"
              icon={ArrowLeft}
              onClick={() => navigate("/sessions")}
            >
              Back
            </Button>
          </div>
        }
      />

      <PermissionGate permission={PERMISSIONS.ManageAttendance}>
        <div className="glass-panel p-3 mb-3 flex flex-wrap items-center gap-4">
          <div className="flex flex-col gap-1">
            <span className="text-xs font-medium opacity-60">
              Absent parents
            </span>
            <div className="flex gap-2">
              <Button
                variant="outline"
                icon={Mail}
                loading={notifying === "absent-email"}
                onClick={() => handleNotify("absent", "sendEmail")}
              >
                Email
              </Button>
              <Button
                variant="outline"
                icon={MessageCircle}
                loading={notifying === "absent-whatsapp"}
                onClick={() => handleNotify("absent", "sendWhatsApp")}
              >
                WhatsApp
              </Button>
            </div>
          </div>

          <div className="w-px self-stretch bg-black/10 dark:bg-white/10" />

          <div className="flex flex-col gap-1">
            <span className="text-xs font-medium opacity-60">
              Present parents
            </span>
            <div className="flex gap-2">
              <Button
                icon={Mail}
                loading={notifying === "present-email"}
                onClick={() => handleNotify("present", "sendEmail")}
              >
                Email
              </Button>
              <Button
                icon={MessageCircle}
                loading={notifying === "present-whatsapp"}
                onClick={() => handleNotify("present", "sendWhatsApp")}
              >
                WhatsApp
              </Button>
            </div>
          </div>
        </div>
      </PermissionGate>

      <div className="glass-panel p-2 flex items-center gap-4 mb-3 text-sm">
        <Badge tone="success">{data.presentCount} present</Badge>
        <Badge tone="danger">{data.absentCount} absent</Badge>
      </div>

      <div className="glass-panel divide-y divide-black/5 dark:divide-white/10">
        {data.records.map((r) => {
          const isPresent = r.status === "Present";
          return (
            <div
              key={r.id}
              className={`flex items-center justify-between px-4 py-3 border-l-4 transition-colors ${
                isPresent
                  ? "border-l-emerald-500 bg-emerald-50 dark:bg-emerald-500/10"
                  : "border-l-red-500 bg-red-50 dark:bg-red-500/10"
              }`}
            >
              <div className="flex items-center gap-3">
                {isPresent ? (
                  <CheckCircle2
                    size={18}
                    className="text-emerald-600 dark:text-emerald-400 shrink-0"
                  />
                ) : (
                  <XCircle
                    size={18}
                    className="text-red-600 dark:text-red-400 shrink-0"
                  />
                )}
                <div>
                  <p className="font-medium">{r.studentName}</p>
                  <p
                    className={`text-xs ${
                      isPresent
                        ? "text-emerald-700 dark:text-emerald-400"
                        : "text-red-700 dark:text-red-400"
                    }`}
                  >
                    {isPresent && r.markedAt
                      ? `Checked in ${new Date(r.markedAt).toLocaleString()}`
                      : "Not attended yet"}
                    {r.notificationSent ? " · parent notified" : ""}
                  </p>
                </div>
              </div>
              <PermissionGate permission={PERMISSIONS.ManageAttendance}>
                <Button
                  variant={isPresent ? "outline" : "solid"}
                  icon={isPresent ? XCircle : CheckCircle2}
                  loading={busyId === r.studentId}
                  onClick={() => toggleAttendance(r.studentId, isPresent)}
                >
                  {isPresent ? "Revert to absent" : "Mark attended"}
                </Button>
              </PermissionGate>
            </div>
          );
        })}
      </div>
    </div>
  );
}
