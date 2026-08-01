import { useEffect, useState } from "react";
import { Plus, Send, Mail, MessageCircle } from "lucide-react";
import { paymentsApi, groupsApi } from "../../api/endpoints";
import { apiErrorMessage } from "../../api/client";
import DataTable from "../../components/ui/DataTable";
import Modal from "../../components/ui/Modal";
import PageHeader from "../../components/ui/PageHeader";
import Button from "../../components/ui/Button";
import { Input, Select } from "../../components/ui/primitives";
import PermissionGate from "../../components/ui/PermissionGate";
import { PERMISSIONS } from "../../lib/permissions";

const MONTHS = Array.from({ length: 12 }, (_, i) => i + 1);
const currentYear = new Date().getFullYear();
const YEARS = Array.from({ length: 6 }, (_, i) => currentYear - 2 + i);

export default function PaymentsPage() {
  const [year, setYear] = useState(currentYear);
  const [groups, setGroups] = useState([]);
  const [selectedGroup, setSelectedGroup] = useState("");
  const [groupStudents, setGroupStudents] = useState([]);
  const [selectedStudent, setSelectedStudent] = useState("");
  const [payments, setPayments] = useState([]);
  const [loading, setLoading] = useState(false);
  const [modalOpen, setModalOpen] = useState(false);
  const [month, setMonth] = useState(new Date().getMonth() + 1);
  const [dueInfo, setDueInfo] = useState(null);
  const [form, setForm] = useState({ amount: "", comment: "" });
  const [error, setError] = useState("");
  const [notifying, setNotifying] = useState(null); // `${paymentId}-${channel}` while in flight

  useEffect(() => {
    setSelectedGroup("");
    setSelectedStudent("");
    setGroupStudents([]);
    setPayments([]);
    groupsApi.list({ isActive: true, year }).then(setGroups);
  }, [year]);

  useEffect(() => {
    setSelectedStudent("");
    setPayments([]);
    if (!selectedGroup) {
      setGroupStudents([]);
      return;
    }
    groupsApi.students(selectedGroup).then(setGroupStudents);
  }, [selectedGroup]);

  function loadPayments(studentId) {
    if (!studentId) {
      setPayments([]);
      return;
    }
    setLoading(true);
    paymentsApi
      .byStudent(studentId)
      .then((rows) =>
        setPayments(rows.filter((r) => r.group?.id === Number(selectedGroup))),
      )
      .finally(() => setLoading(false));
  }

  useEffect(() => loadPayments(selectedStudent), [selectedStudent]);

  async function openModal() {
    setError("");
    setForm({ amount: "", comment: "" });
    setDueInfo(null);
    setModalOpen(true);
    try {
      const info = await paymentsApi.due(
        selectedStudent,
        selectedGroup,
        year,
        month,
      );
      setDueInfo(info);
      setForm({
        amount: String(info.balance > 0 ? info.balance : ""),
        comment: "",
      });
    } catch (err) {
      setError(apiErrorMessage(err));
    }
  }

  async function handleSubmit(e) {
    e.preventDefault();
    setError("");
    try {
      const amountNum = Number(form.amount);
      const differsFromDue = dueInfo && amountNum !== dueInfo.balance;
      const created = await paymentsApi.create({
        studentId: Number(selectedStudent),
        groupId: Number(selectedGroup),
        amount: amountNum,
        year,
        month,
        comment: differsFromDue ? form.comment || null : null,
      });
      await paymentsApi.notify(created.id, {
        sendEmail: true,
        sendWhatsApp: true,
      });
      setModalOpen(false);
      loadPayments(selectedStudent);
    } catch (err) {
      setError(apiErrorMessage(err));
    }
  }

  async function handleRowNotify(paymentId, channel) {
    const key = `${paymentId}-${channel}`;
    setNotifying(key);
    try {
      await paymentsApi.notify(paymentId, {
        sendEmail: channel === "email",
        sendWhatsApp: channel === "whatsapp",
      });
    } catch (err) {
      alert(apiErrorMessage(err));
    } finally {
      setNotifying(null);
    }
  }

  const columns = [
    {
      key: "amount",
      header: "Amount",
      render: (r) =>
        new Intl.NumberFormat(undefined, {
          style: "currency",
          currency: "USD",
        }).format(r.amount),
    },
    { key: "year", header: "Year" },
    { key: "month", header: "Month" },
    { key: "comment", header: "Comment", render: (r) => r.comment || "—" },
    {
      key: "dateTime",
      header: "Recorded on",
      render: (r) => new Date(r.dateTime).toLocaleString(),
    },
    {
      key: "actions",
      header: "Notify",
      render: (r) => (
        <div className="flex gap-1.5">
          <Button
            type="button"
            variant="ghost"
            icon={Mail}
            disabled={notifying === `${r.id}-email`}
            onClick={() => handleRowNotify(r.id, "email")}
            title="Send via Email"
          >
            {notifying === `${r.id}-email` ? "…" : ""}
          </Button>
          <Button
            type="button"
            variant="ghost"
            icon={MessageCircle}
            disabled={notifying === `${r.id}-whatsapp`}
            onClick={() => handleRowNotify(r.id, "whatsapp")}
            title="Send via WhatsApp"
          >
            {notifying === `${r.id}-whatsapp` ? "…" : ""}
          </Button>
        </div>
      ),
    },
  ];

  return (
    <div>
      <PageHeader
        title="Payments"
        subtitle="Record and review student payments for active groups."
        actions={
          <PermissionGate permission={PERMISSIONS.ManagePayments}>
            <Button icon={Plus} onClick={openModal} disabled={!selectedStudent}>
              Record payment
            </Button>
          </PermissionGate>
        }
      />

      <div className="glass-panel p-5 mb-4 grid grid-cols-1 md:grid-cols-4 gap-3">
        <Select
          label="Year"
          value={year}
          onChange={(e) => setYear(Number(e.target.value))}
        >
          {YEARS.map((y) => (
            <option key={y} value={y}>
              {y}
            </option>
          ))}
        </Select>
        <Select
          label="Group (active)"
          value={selectedGroup}
          onChange={(e) => setSelectedGroup(e.target.value)}
        >
          <option value="">Select a group</option>
          {groups.map((g) => (
            <option key={g.id} value={g.id}>
              {g.name}
            </option>
          ))}
        </Select>
        <Select
          label="Student"
          value={selectedStudent}
          onChange={(e) => setSelectedStudent(e.target.value)}
          disabled={!selectedGroup}
        >
          <option value="">Select a student</option>
          {groupStudents.map((link) => (
            <option key={link.studentId} value={link.studentId}>
              {link.student?.fullName || `Student #${link.studentId}`}
            </option>
          ))}
        </Select>
        <Select
          label="Month"
          value={month}
          onChange={(e) => setMonth(Number(e.target.value))}
        >
          {MONTHS.map((m) => (
            <option key={m} value={m}>
              {m}
            </option>
          ))}
        </Select>
      </div>

      <div className="glass-panel p-2">
        <DataTable
          columns={columns}
          rows={payments}
          loading={loading}
          emptyLabel="Select a group and student to see payment history."
        />
      </div>

      <Modal
        open={modalOpen}
        onClose={() => setModalOpen(false)}
        title="Record payment"
      >
        <form onSubmit={handleSubmit} className="flex flex-col gap-3">
          {dueInfo && (
            <div className="glass rounded-xl p-3 text-sm flex flex-col gap-1">
              <div className="flex justify-between">
                <span>Session fee</span>
                <span>{dueInfo.sessionFees}</span>
              </div>
              {dueInfo.isScholarship && (
                <div className="text-green-600">Scholarship — fully waived</div>
              )}
              {!dueInfo.isScholarship && dueInfo.discountPct > 0 && (
                <div>Discount: {dueInfo.discountPct}%</div>
              )}
              <div className="flex justify-between font-medium">
                <span>Due this month</span>
                <span>{dueInfo.dueAmount}</span>
              </div>
              <div className="flex justify-between">
                <span>Already paid</span>
                <span>{dueInfo.paidAmount}</span>
              </div>
              <div className="flex justify-between font-semibold">
                <span>Balance</span>
                <span>{dueInfo.balance}</span>
              </div>
            </div>
          )}
          <Input
            label="Amount"
            type="number"
            min={0.01}
            step="0.01"
            value={form.amount}
            onChange={(e) => setForm({ ...form, amount: e.target.value })}
            required
          />
          {dueInfo && Number(form.amount) !== dueInfo.balance && (
            <Input
              label="Reason for adjustment"
              placeholder="Why this differs from the due balance"
              value={form.comment}
              onChange={(e) => setForm({ ...form, comment: e.target.value })}
            />
          )}
          {error && <p className="text-sm text-red-500">{error}</p>}
          <p className="text-xs text-[color:var(--text-muted)]">
            The student will be notified by e-mail/WhatsApp once saved.
          </p>
          <div className="flex justify-end gap-2 mt-2">
            <Button
              type="button"
              variant="ghost"
              onClick={() => setModalOpen(false)}
            >
              Cancel
            </Button>
            <Button type="submit" icon={Send}>
              Record & notify
            </Button>
          </div>
        </form>
      </Modal>
    </div>
  );
}
