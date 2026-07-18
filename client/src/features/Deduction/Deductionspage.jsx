import { useEffect, useState } from "react";
import { Plus, Trash2, MinusCircle } from "lucide-react";
import { deductionsApi, groupsApi, studentsApi } from "../../api/endpoints";
import { apiErrorMessage } from "../../api/client";
import DataTable from "../../components/ui/DataTable";
import Modal from "../../components/ui/Modal";
import PageHeader from "../../components/ui/PageHeader";
import Button from "../../components/ui/Button";
import { Input, Select } from "../../components/ui/primitives";
import PermissionGate from "../../components/ui/PermissionGate";
import { PERMISSIONS } from "../../lib/permissions";

const EMPTY_FORM = {
  name: "",
  description: "",
  amount: "",
  studentId: "",
  groupId: "",
};
const PAGE_SIZE = 20;

export default function DeductionsPage() {
  const [deductions, setDeductions] = useState([]);
  const [totalCount, setTotalCount] = useState(0);
  const [page, setPage] = useState(1);
  const [loading, setLoading] = useState(true);

  const [groups, setGroups] = useState([]);
  const [students, setStudents] = useState([]);

  const [fromDate, setFromDate] = useState("");
  const [toDate, setToDate] = useState("");

  const [modalOpen, setModalOpen] = useState(false);
  const [form, setForm] = useState(EMPTY_FORM);
  const [error, setError] = useState("");

  function loadStaticData() {
    Promise.all([groupsApi.list(), studentsApi.list()]).then(([g, s]) => {
      setGroups(g);
      setStudents(s);
    });
  }

  function loadDeductions(targetPage = page) {
    setLoading(true);
    deductionsApi
      .list({
        from: fromDate || undefined,
        to: toDate || undefined,
        page: targetPage,
        pageSize: PAGE_SIZE,
      })
      .then((res) => {
        setDeductions(res.items);
        setTotalCount(res.totalCount);
        setPage(targetPage);
      })
      .finally(() => setLoading(false));
  }

  useEffect(() => {
    loadStaticData();
  }, []);
  useEffect(() => {
    loadDeductions(1);
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [fromDate, toDate]);

  function resetFilters() {
    setFromDate("");
    setToDate("");
  }

  async function handleSubmit(e) {
    e.preventDefault();
    setError("");
    try {
      await deductionsApi.create({
        name: form.name,
        description: form.description || null,
        amount: Number(form.amount),
        studentId: form.studentId ? Number(form.studentId) : null,
        groupId: form.groupId ? Number(form.groupId) : null,
      });
      setModalOpen(false);
      setForm(EMPTY_FORM);
      loadDeductions(1);
    } catch (err) {
      setError(apiErrorMessage(err));
    }
  }

  async function handleDelete(id) {
    if (
      !confirm(
        "Delete this deduction? This will reverse it in the cash drawer.",
      )
    )
      return;
    try {
      await deductionsApi.remove(id);
      loadDeductions(page);
    } catch (err) {
      alert(apiErrorMessage(err));
    }
  }

  const totalPages = Math.max(1, Math.ceil(totalCount / PAGE_SIZE));

  const columns = [
    { key: "name", header: "Name" },
    {
      key: "description",
      header: "Description",
      render: (r) => r.description || "—",
    },
    {
      key: "amount",
      header: "Amount",
      render: (r) =>
        new Intl.NumberFormat(undefined, {
          style: "currency",
          currency: "USD",
        }).format(r.amount),
    },
    {
      key: "target",
      header: "Applies to",
      render: (r) =>
        r.studentName || r.groupName
          ? [r.studentName, r.groupName].filter(Boolean).join(" · ")
          : "General",
    },
    {
      key: "dateTime",
      header: "Date",
      render: (r) => new Date(r.dateTime).toLocaleDateString(),
    },
  ];

  return (
    <div>
      <PageHeader
        title="Deductions"
        subtitle="Track expenses and refunds deducted from the cash drawer."
        actions={
          <PermissionGate permission={PERMISSIONS.ManageDeductions}>
            <Button icon={Plus} onClick={() => setModalOpen(true)}>
              Add deduction
            </Button>
          </PermissionGate>
        }
      />

      <div className="glass-panel p-3 mb-3 flex flex-wrap items-end gap-3">
        <Input
          label="From"
          type="date"
          value={fromDate}
          onChange={(e) => setFromDate(e.target.value)}
        />
        <Input
          label="To"
          type="date"
          value={toDate}
          onChange={(e) => setToDate(e.target.value)}
        />
        <Button variant="ghost" onClick={resetFilters}>
          Reset filters
        </Button>
      </div>

      <div className="glass-panel p-2">
        <DataTable
          columns={columns}
          rows={deductions}
          loading={loading}
          emptyLabel="No deductions recorded yet."
          actions={(row) => (
            <PermissionGate permission={PERMISSIONS.ManageDeductions}>
              <button
                onClick={() => handleDelete(row.id)}
                className="p-2 rounded-lg hover:bg-red-500/10 text-red-500"
              >
                <Trash2 size={15} />
              </button>
            </PermissionGate>
          )}
        />
      </div>

      {totalPages > 1 && (
        <div className="flex items-center justify-center gap-3 mt-3 text-sm">
          <Button
            variant="ghost"
            disabled={page <= 1}
            onClick={() => loadDeductions(page - 1)}
          >
            Previous
          </Button>
          <span>
            Page {page} of {totalPages}
          </span>
          <Button
            variant="ghost"
            disabled={page >= totalPages}
            onClick={() => loadDeductions(page + 1)}
          >
            Next
          </Button>
        </div>
      )}

      <Modal
        open={modalOpen}
        onClose={() => setModalOpen(false)}
        title="Add deduction"
      >
        <form onSubmit={handleSubmit} className="flex flex-col gap-3">
          <Input
            label="Name"
            value={form.name}
            onChange={(e) => setForm({ ...form, name: e.target.value })}
            required
          />
          <Input
            label="Description"
            value={form.description}
            onChange={(e) => setForm({ ...form, description: e.target.value })}
          />
          <Input
            label="Amount"
            type="number"
            min={0.01}
            step="0.01"
            value={form.amount}
            onChange={(e) => setForm({ ...form, amount: e.target.value })}
            required
          />
          <div className="grid grid-cols-2 gap-3">
            <Select
              label="Student (optional)"
              value={form.studentId}
              onChange={(e) => setForm({ ...form, studentId: e.target.value })}
            >
              <option value="">None</option>
              {students.map((s) => (
                <option key={s.id} value={s.id}>
                  {s.fullName}
                </option>
              ))}
            </Select>
            <Select
              label="Group (optional)"
              value={form.groupId}
              onChange={(e) => setForm({ ...form, groupId: e.target.value })}
            >
              <option value="">None</option>
              {groups.map((g) => (
                <option key={g.id} value={g.id}>
                  {g.name}
                </option>
              ))}
            </Select>
          </div>
          {error && <p className="text-sm text-red-500">{error}</p>}
          <div className="flex justify-end gap-2 mt-2">
            <Button
              type="button"
              variant="ghost"
              onClick={() => setModalOpen(false)}
            >
              Cancel
            </Button>
            <Button type="submit" icon={MinusCircle}>
              Add deduction
            </Button>
          </div>
        </form>
      </Modal>
    </div>
  );
}
