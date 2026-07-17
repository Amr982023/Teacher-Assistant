import { useEffect, useState } from "react";
import { AlertTriangle, Send } from "lucide-react";
import { paymentsApi, groupsApi } from "../../api/endpoints";
import { apiErrorMessage } from "../../api/client";
import DataTable from "../../components/ui/DataTable";
import Modal from "../../components/ui/Modal";
import PageHeader from "../../components/ui/PageHeader";
import Button from "../../components/ui/Button";
import { Input, Select, Badge } from "../../components/ui/primitives";
import PermissionGate from "../../components/ui/PermissionGate";
import { PERMISSIONS } from "../../lib/permissions";

const MONTHS = Array.from({ length: 12 }, (_, i) => i + 1);
const currentYear = new Date().getFullYear();
const YEARS = Array.from({ length: 6 }, (_, i) => currentYear - 2 + i);

export default function OutstandingPaymentsPage() {
  const [groups, setGroups] = useState([]);
  const [filters, setFilters] = useState({ year: "", month: "", groupId: "" });
  const [rows, setRows] = useState([]);
  const [loading, setLoading] = useState(true);
  const [settleRow, setSettleRow] = useState(null);
  const [form, setForm] = useState({ amount: "", comment: "" });
  const [error, setError] = useState("");

  useEffect(() => {
    groupsApi.list({ isActive: true }).then(setGroups);
  }, []);

  function load() {
    setLoading(true);
    const params = { onlyActiveGroups: true };
    if (filters.year) params.year = filters.year;
    if (filters.month) params.month = filters.month;
    if (filters.groupId) params.groupId = filters.groupId;
    paymentsApi
      .outstanding(params)
      .then(setRows)
      .finally(() => setLoading(false));
  }
  useEffect(load, [filters.year, filters.month, filters.groupId]);

  function openSettle(row) {
    setSettleRow(row);
    setForm({ amount: String(row.balance), comment: "" });
    setError("");
  }

  async function handleSettle(e) {
    e.preventDefault();
    setError("");
    try {
      const amountNum = Number(form.amount);
      const isPartial = amountNum < settleRow.balance;
      const created = await paymentsApi.create({
        studentId: settleRow.studentId,
        groupId: settleRow.groupId,
        amount: amountNum,
        year: settleRow.year,
        month: settleRow.month,
        comment: isPartial
          ? form.comment || "Partial settlement of outstanding balance"
          : form.comment || null,
      });
      await paymentsApi.notify(created.id, {
        sendEmail: true,
        sendWhatsApp: true,
      });
      setSettleRow(null);
      load();
    } catch (err) {
      setError(apiErrorMessage(err));
    }
  }

  const columns = [
    { key: "studentName", header: "Student" },
    { key: "groupName", header: "Group" },
    { key: "subjectName", header: "Subject" },
    { key: "gradeName", header: "Grade" },
    {
      key: "period",
      header: "Month",
      render: (r) => `${r.year}-${String(r.month).padStart(2, "0")}`,
    },
    { key: "dueAmount", header: "Due" },
    { key: "paidAmount", header: "Paid" },
    {
      key: "balance",
      header: "Balance",
      render: (r) => <span className="font-semibold">{r.balance}</span>,
    },
    {
      key: "isLate",
      header: "Status",
      render: (r) =>
        r.isLate ? (
          <Badge tone="danger">
            <AlertTriangle size={12} className="inline mr-1" />
            Late
          </Badge>
        ) : (
          <Badge tone="muted">Within grace period</Badge>
        ),
    },
  ];

  return (
    <div>
      <PageHeader
        title="Outstanding payments"
        subtitle="Unpaid balances for active groups, tracked from each group's first session onward."
      />

      <div className="glass-panel p-4 mb-4 grid grid-cols-1 md:grid-cols-3 gap-2">
        <Select
          label="Year"
          value={filters.year}
          onChange={(e) => setFilters({ ...filters, year: e.target.value })}
        >
          <option value="">Any year</option>
          {YEARS.map((y) => (
            <option key={y} value={y}>
              {y}
            </option>
          ))}
        </Select>
        <Select
          label="Month"
          value={filters.month}
          onChange={(e) => setFilters({ ...filters, month: e.target.value })}
        >
          <option value="">Any month</option>
          {MONTHS.map((m) => (
            <option key={m} value={m}>
              {m}
            </option>
          ))}
        </Select>
        <Select
          label="Group (active)"
          value={filters.groupId}
          onChange={(e) => setFilters({ ...filters, groupId: e.target.value })}
        >
          <option value="">All active groups</option>
          {groups.map((g) => (
            <option key={g.id} value={g.id}>
              {g.name}
            </option>
          ))}
        </Select>
      </div>

      <div className="glass-panel p-2">
        <DataTable
          columns={columns}
          rows={rows}
          loading={loading}
          emptyLabel="No outstanding balances for these filters."
          actions={(row) => (
            <PermissionGate permission={PERMISSIONS.ManagePayments}>
              <Button variant="ghost" onClick={() => openSettle(row)}>
                Settle
              </Button>
            </PermissionGate>
          )}
        />
      </div>

      <Modal
        open={!!settleRow}
        onClose={() => setSettleRow(null)}
        title="Settle outstanding balance"
      >
        {settleRow && (
          <form onSubmit={handleSettle} className="flex flex-col gap-3">
            <div className="glass rounded-xl p-3 text-sm flex flex-col gap-1">
              <div className="flex justify-between">
                <span>Student</span>
                <span>{settleRow.studentName}</span>
              </div>
              <div className="flex justify-between">
                <span>Group</span>
                <span>{settleRow.groupName}</span>
              </div>
              <div className="flex justify-between">
                <span>Month</span>
                <span>
                  {settleRow.year}-{String(settleRow.month).padStart(2, "0")}
                </span>
              </div>
              <div className="flex justify-between font-semibold">
                <span>Outstanding balance</span>
                <span>{settleRow.balance}</span>
              </div>
            </div>
            <Input
              label="Amount to pay now"
              type="number"
              min={0.01}
              step="0.01"
              value={form.amount}
              onChange={(e) => setForm({ ...form, amount: e.target.value })}
              required
            />
            <Input
              label="Comment (reason, if partial or adjusted)"
              value={form.comment}
              onChange={(e) => setForm({ ...form, comment: e.target.value })}
            />
            {error && <p className="text-sm text-red-500">{error}</p>}
            <div className="flex justify-end gap-2 mt-2">
              <Button
                type="button"
                variant="ghost"
                onClick={() => setSettleRow(null)}
              >
                Cancel
              </Button>
              <Button type="submit" icon={Send}>
                Record & notify
              </Button>
            </div>
          </form>
        )}
      </Modal>
    </div>
  );
}
