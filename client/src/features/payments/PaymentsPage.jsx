import { useEffect, useMemo, useState } from "react";
import { Plus, Send, Mail, MessageCircle, ChevronRight } from "lucide-react";
import { paymentsApi, groupsApi, lookupsApi } from "../../api/endpoints";
import { apiErrorMessage } from "../../api/client";
import { money } from "../../lib/money";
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
  // Main page state
  const [year, setYear] = useState(currentYear);
  const [grades, setGrades] = useState([]);
  const [subjects, setSubjects] = useState([]);
  const [groups, setGroups] = useState([]);

  // Pending filter state (UI input, not yet applied)
  const [filterGradeId, setFilterGradeId] = useState("");
  const [filterSubjectId, setFilterSubjectId] = useState("");
  const [filterGroupSearch, setFilterGroupSearch] = useState("");
  const [filterSelectedGroup, setFilterSelectedGroup] = useState("");
  const [filterSelectedStudent, setFilterSelectedStudent] = useState("");

  // Applied filter state (used for data fetching)
  const [appliedFilters, setAppliedFilters] = useState({
    gradeId: "",
    subjectId: "",
    groupId: "",
    studentId: "",
  });

  // Data state
  const [groupStudents, setGroupStudents] = useState([]);
  const [payments, setPayments] = useState([]);
  const [loading, setLoading] = useState(false);

  // Modal state - new sequential flow
  const [modalOpen, setModalOpen] = useState(false);
  const [modalStep, setModalStep] = useState(1); // 1: group selection, 2: student selection, 3: month selection
  const [modalGroupSearch, setModalGroupSearch] = useState("");
  const [modalSelectedGroup, setModalSelectedGroup] = useState("");
  const [modalGroupStudents, setModalGroupStudents] = useState("");
  const [modalSelectedStudent, setModalSelectedStudent] = useState("");
  const [modalStudentSearch, setModalStudentSearch] = useState("");
  const [modalMonth, setModalMonth] = useState(new Date().getMonth() + 1);

  const [dueInfo, setDueInfo] = useState(null);
  const [form, setForm] = useState({ amount: "", comment: "" });
  const [paymentMethodId, setPaymentMethodId] = useState("");
  const [methods, setMethods] = useState([]);
  const [settleRow, setSettleRow] = useState(null);
  const [settleAmount, setSettleAmount] = useState("");
  const [settleMethodId, setSettleMethodId] = useState("");
  const [settleComment, setSettleComment] = useState("");
  const [settleError, setSettleError] = useState("");
  const [settleBusy, setSettleBusy] = useState(false);
  const [error, setError] = useState("");
  const [notifying, setNotifying] = useState(null); // `${paymentId}-${channel}` while in flight

  // Load grades and subjects
  useEffect(() => {
    Promise.all([
      lookupsApi.grades(),
      lookupsApi.subjects(),
    ]).then(([g, s]) => {
      setGrades(g);
      setSubjects(s);
    });
  }, []);

  useEffect(() => {
    lookupsApi
      .paymentMethods(true)
      .then(setMethods)
      .catch(() => setMethods([]));
  }, []);

  // Load groups with grade/subject filters
  useEffect(() => {
    const params = {
      isActive: true,
      year,
    };
    if (filterGradeId) params.gradeId = filterGradeId;
    if (filterSubjectId) params.subjectId = filterSubjectId;
    groupsApi.list(params).then(setGroups);
  }, [year, filterGradeId, filterSubjectId]);

  // Load students when a group is selected via filter
  useEffect(() => {
    if (!filterSelectedGroup) {
      setGroupStudents([]);
      return;
    }
    groupsApi.students(filterSelectedGroup).then(setGroupStudents);
  }, [filterSelectedGroup]);

  // Filtered groups for main view with search
  const filteredMainGroups = useMemo(() => {
    const q = filterGroupSearch.trim().toLowerCase();
    if (!q) return groups;
    return groups.filter((g) =>
      [g.name, g.subjectGrade?.subject?.name, g.subjectGrade?.grade?.name]
        .filter(Boolean)
        .some((v) => v.toLowerCase().includes(q))
    );
  }, [groups, filterGroupSearch]);

  // Filtered groups for modal with search
  const filteredModalGroups = useMemo(() => {
    const q = modalGroupSearch.trim().toLowerCase();
    if (!q) return groups;
    return groups.filter((g) =>
      [g.name, g.subjectGrade?.subject?.name, g.subjectGrade?.grade?.name]
        .filter(Boolean)
        .some((v) => v.toLowerCase().includes(q))
    );
  }, [groups, modalGroupSearch]);

  // Filtered students for modal with search
  const filteredModalStudents = useMemo(() => {
    if (!modalGroupStudents || !Array.isArray(modalGroupStudents)) return [];
    const q = modalStudentSearch.trim().toLowerCase();
    if (!q) return modalGroupStudents;
    return modalGroupStudents.filter((link) =>
      (link.student?.fullName || `Student #${link.studentId}`)
        .toLowerCase()
        .includes(q)
    );
  }, [modalGroupStudents, modalStudentSearch]);

  // Load payments with applied filters
  function loadPaymentsWithFilters() {
    setLoading(true);
    paymentsApi
      .getAll() // Fetch all payments
      .then((allPayments) => {
        let filtered = allPayments;

        // Filter by applied group ID if selected
        if (appliedFilters.groupId) {
          filtered = filtered.filter(
            (r) => r.group?.id === Number(appliedFilters.groupId)
          );
        }

        // Further filter by student if applied
        if (appliedFilters.studentId) {
          filtered = filtered.filter(
            (r) => r.student?.id === Number(appliedFilters.studentId)
          );
        }

        setPayments(filtered);
      })
      .catch(() => setPayments([]))
      .finally(() => setLoading(false));
  }

  // Reload payments when applied filters change
  useEffect(() => {
    loadPaymentsWithFilters();
  }, [appliedFilters]);

  // Apply filters and fetch payments
  function handleApplyFilter() {
    setAppliedFilters({
      gradeId: filterGradeId,
      subjectId: filterSubjectId,
      groupId: filterSelectedGroup,
      studentId: filterSelectedStudent,
    });
  }

  // Open modal - new sequential flow
  function openModalForPayment() {
    setError("");
    setForm({ amount: "", comment: "" });
    setPaymentMethodId("");
    setDueInfo(null);
    setModalStep(1);
    setModalGroupSearch("");
    setModalSelectedGroup("");
    setModalGroupStudents("");
    setModalSelectedStudent("");
    setModalStudentSearch("");
    setModalMonth(new Date().getMonth() + 1);
    setModalOpen(true);
  }

  // Handle group selection in modal
  async function handleSelectModalGroup(groupId) {
    setModalSelectedGroup(groupId);
    setModalSelectedStudent("");
    setModalStudentSearch("");
    try {
      const students = await groupsApi.students(groupId);
      setModalGroupStudents(students);
      setModalStep(2); // Move to student selection
    } catch (err) {
      setError(apiErrorMessage(err));
    }
  }

  // Handle student selection in modal
  function handleSelectModalStudent(studentId) {
    setModalSelectedStudent(studentId);
    setModalStep(3); // Move to month selection
  }

  // Handle month selection in modal - load due info
  async function handleSelectModalMonth(monthValue) {
    setModalMonth(monthValue);
    setError("");
    setDueInfo(null);
    try {
      const info = await paymentsApi.due(
        modalSelectedStudent,
        modalSelectedGroup,
        year,
        monthValue
      );
      setDueInfo(info);
      // If scholarship, due amount is 0, otherwise use dueAmount
      const dueAmount = info.isScholarship ? 0 : info.dueAmount;
      setForm({
        amount: String(dueAmount > 0 ? dueAmount : ""),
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
      // Calculate the actual due amount (considering scholarship)
      const actualDue = dueInfo ? (dueInfo.isScholarship ? 0 : dueInfo.dueAmount) : 0;
      const differsFromDue = amountNum !== actualDue;
      const created = await paymentsApi.create({
        studentId: Number(modalSelectedStudent),
        groupId: Number(modalSelectedGroup),
        amount: amountNum,
        year,
        month: modalMonth,
        comment: differsFromDue ? form.comment || null : null,
        paymentMethodId: paymentMethodId ? Number(paymentMethodId) : null,
      });
      await paymentsApi.notify(created.id, {
        sendEmail: true,
        sendWhatsApp: true,
      });
      setModalOpen(false);
      // Reload payments via applied filters
      loadPaymentsWithFilters();
    } catch (err) {
      setError(apiErrorMessage(err));
    }
  }

  function openSettle(row) {
    setSettleRow(row);
    setSettleAmount("");
    setSettleMethodId("");
    setSettleComment("");
    setSettleError("");
  }

  async function handleSettle(e) {
    e.preventDefault();
    if (!settleRow) return;
    setSettleBusy(true);
    setSettleError("");
    try {
      await paymentsApi.settle(settleRow.id, {
        amount: Number(settleAmount),
        paymentMethodId: settleMethodId ? Number(settleMethodId) : null,
        comment: settleComment || null,
      });
      setSettleRow(null);
      loadPaymentsWithFilters();
    } catch (err) {
      setSettleError(apiErrorMessage(err));
    } finally {
      setSettleBusy(false);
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
      key: "settle",
      header: "سداد",
      render: (r) => (
        <PermissionGate permission={PERMISSIONS.ManagePayments}>
          <Button type="button" variant="ghost" onClick={() => openSettle(r)}>
            سداد متبقٍّ
          </Button>
        </PermissionGate>
      ),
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
            <Button icon={Plus} onClick={openModalForPayment}>
              Record payment
            </Button>
          </PermissionGate>
        }
      />

      <div className="glass-panel p-5 mb-4">
        <div className="grid grid-cols-1 md:grid-cols-5 gap-3 mb-3">
          <Select
            label="Year"
            value={year}
            onChange={(e) => setYear(Number(e.target.value))}
            className="bg-transparent"
          >
            {YEARS.map((y) => (
              <option key={y} value={y}>
                {y}
              </option>
            ))}
          </Select>
          <Select
            label="Grade"
            value={filterGradeId}
            onChange={(e) => setFilterGradeId(e.target.value)}
            className="bg-transparent"
          >
            <option value="">Any grade</option>
            {(grades || []).map((g) => (
              <option key={g.id} value={g.id}>
                {g.name}
              </option>
            ))}
          </Select>
          <Select
            label="Subject"
            value={filterSubjectId}
            onChange={(e) => setFilterSubjectId(e.target.value)}
            className="bg-transparent"
          >
            <option value="">Any subject</option>
            {(subjects || []).map((s) => (
              <option key={s.id} value={s.id}>
                {s.name}
              </option>
            ))}
          </Select>
          <div>
            <Input
              label="Group search"
              type="text"
              placeholder="Search by group name..."
              value={filterGroupSearch}
              onChange={(e) => setFilterGroupSearch(e.target.value)}
            />
          </div>
          <Select
            label="Group"
            value={filterSelectedGroup}
            onChange={(e) => setFilterSelectedGroup(e.target.value)}
            className="bg-transparent"
          >
            <option value="">Select a group</option>
            {filteredMainGroups.map((g) => (
              <option key={g.id} value={g.id}>
                {g.name}
              </option>
            ))}
          </Select>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
          <Select
            label="Student (optional)"
            value={filterSelectedStudent}
            onChange={(e) => setFilterSelectedStudent(e.target.value)}
            disabled={!filterSelectedGroup}
            className="bg-transparent"
          >
            <option value="">Any student in group</option>
            {(groupStudents || []).map((link) => (
              <option key={link.studentId} value={link.studentId}>
                {link.student?.fullName || `Student #${link.studentId}`}
              </option>
            ))}
          </Select>
          <div className="flex items-end gap-2">
            <Button
              onClick={handleApplyFilter}
              className="flex-1"
            >
              Apply Filter
            </Button>
          </div>
        </div>
      </div>

      <div className="glass-panel p-2">
        <DataTable
          columns={columns}
          rows={payments}
          loading={loading}
          emptyLabel="No payments found. Use filters to narrow down results or record new payments."
        />
      </div>

      <Modal
        open={modalOpen}
        onClose={() => setModalOpen(false)}
        title={
          modalStep === 1
            ? "Record payment - Select group"
            : modalStep === 2
              ? "Record payment - Select student"
              : "Record payment - Confirm details"
        }
      >
        {/* Step 1: Group Selection */}
        {modalStep === 1 && (
          <div className="flex flex-col gap-4">
            <Input
              label="Search group"
              type="text"
              placeholder="Search by group name, subject, or grade..."
              value={modalGroupSearch}
              onChange={(e) => setModalGroupSearch(e.target.value)}
            />
            <div className="flex flex-col gap-2 max-h-96 overflow-y-auto">
              {filteredModalGroups.length === 0 && (
                <p className="text-sm text-[color:var(--text-muted)] text-center py-4">
                  No groups found
                </p>
              )}
              {filteredModalGroups.map((g) => (
                <button
                  key={g.id}
                  type="button"
                  onClick={() => handleSelectModalGroup(g.id)}
                  className="glass rounded-xl p-3 text-left hover:bg-black/5 dark:hover:bg-white/10 transition-colors flex items-center justify-between"
                >
                  <div>
                    <p className="font-medium">{g.name}</p>
                    <p className="text-xs text-[color:var(--text-muted)]">
                      {g.subjectGrade?.subject?.name} • {g.subjectGrade?.grade?.name}
                    </p>
                  </div>
                  <ChevronRight size={16} />
                </button>
              ))}
            </div>
            {error && <p className="text-sm text-red-500">{error}</p>}
          </div>
        )}

        {/* Step 2: Student Selection */}
        {modalStep === 2 && (
          <div className="flex flex-col gap-4">
            <div className="glass rounded-xl p-3 bg-blue-50 dark:bg-blue-950/30 border border-blue-200 dark:border-blue-800">
              <p className="text-xs text-[color:var(--text-muted)]">Selected group:</p>
              <p className="font-medium">
                {groups.find((g) => g.id === Number(modalSelectedGroup))?.name}
              </p>
            </div>
            <Input
              label="Search student"
              type="text"
              placeholder="Search by student name..."
              value={modalStudentSearch}
              onChange={(e) => setModalStudentSearch(e.target.value)}
            />
            <div className="flex flex-col gap-2 max-h-96 overflow-y-auto">
              {filteredModalStudents.length === 0 && (
                <p className="text-sm text-[color:var(--text-muted)] text-center py-4">
                  No students found
                </p>
              )}
              {filteredModalStudents.map((link) => (
                <button
                  key={link.studentId}
                  type="button"
                  onClick={() => handleSelectModalStudent(link.studentId)}
                  className="glass rounded-xl p-3 text-left hover:bg-black/5 dark:hover:bg-white/10 transition-colors flex items-center justify-between"
                >
                  <p className="font-medium">
                    {link.student?.fullName || `Student #${link.studentId}`}
                  </p>
                  <ChevronRight size={16} />
                </button>
              ))}
            </div>
            <div className="flex gap-2">
              <Button
                type="button"
                variant="ghost"
                onClick={() => setModalStep(1)}
              >
                Back
              </Button>
            </div>
            {error && <p className="text-sm text-red-500">{error}</p>}
          </div>
        )}

        {/* Step 3: Month and Amount Confirmation */}
        {modalStep === 3 && (
          <form onSubmit={handleSubmit} className="flex flex-col gap-4">
            <div className="glass rounded-xl p-3 bg-blue-50 dark:bg-blue-950/30 border border-blue-200 dark:border-blue-800 flex flex-col gap-2 text-sm">
              <div>
                <p className="text-xs text-[color:var(--text-muted)]">Selected group:</p>
                <p className="font-medium">
                  {groups.find((g) => g.id === Number(modalSelectedGroup))?.name}
                </p>
              </div>
              <div>
                <p className="text-xs text-[color:var(--text-muted)]">Selected student:</p>
                <p className="font-medium">
                  {modalGroupStudents.find(
                    (s) => s.studentId === Number(modalSelectedStudent)
                  )?.student?.fullName ||
                    `Student #${modalSelectedStudent}`}
                </p>
              </div>
            </div>

            <Select
              label="Month"
              value={modalMonth}
              onChange={(e) => handleSelectModalMonth(Number(e.target.value))}
            >
              {MONTHS.map((m) => (
                <option key={m} value={m}>
                  {m}
                </option>
              ))}
            </Select>

            {dueInfo && (
              <div className="glass rounded-xl p-3 text-sm flex flex-col gap-2">
                <div className="flex justify-between">
                  <span>Session fee</span>
                  <span>${dueInfo.sessionFees}</span>
                </div>
                {dueInfo.isScholarship && (
                  <div className="text-green-600 font-medium">
                    Scholarship — fully waived (Due: $0)
                  </div>
                )}
                {!dueInfo.isScholarship && dueInfo.discountPct > 0 && (
                  <div>Discount: {dueInfo.discountPct}%</div>
                )}
                {!dueInfo.isScholarship && (
                  <>
                    <div className="flex justify-between font-medium">
                      <span>Due amount</span>
                      <span>${dueInfo.dueAmount}</span>
                    </div>
                    <div className="flex justify-between">
                      <span>Already paid</span>
                      <span>${dueInfo.paidAmount}</span>
                    </div>
                  </>
                )}
              </div>
            )}

            <div className="grid grid-cols-1 gap-3">
              <Input
                label="Due Amount (Read-only)"
                type="text"
                value={dueInfo ? `$${dueInfo.isScholarship ? 0 : dueInfo.dueAmount}` : "$0"}
                disabled
              />
              <Input
                label="Actual Amount"
                type="number"
                min={0.01}
                step="0.01"
                value={form.amount}
                onChange={(e) => setForm({ ...form, amount: e.target.value })}
                placeholder="Enter amount paid"
                required
              />
              {dueInfo && (
                <Input
                  label="Outstanding"
                  type="text"
                  value={`$${Math.max(0, (dueInfo.isScholarship ? 0 : dueInfo.dueAmount) - (Number(form.amount) || 0)).toFixed(2)}`}
                  disabled
                />
              )}
            </div>

            <Select
              label="طريقة الدفع"
              value={paymentMethodId}
              onChange={(e) => setPaymentMethodId(e.target.value)}
            >
              <option value="">الافتراضي (نقد)</option>
              {methods.map((m) => (
                <option key={m.id} value={m.id}>
                  {m.name}
                </option>
              ))}
            </Select>
            {form.amount && dueInfo && Number(form.amount) !== (dueInfo.isScholarship ? 0 : dueInfo.dueAmount) && (
              <Input
                label="Reason for adjustment"
                placeholder="Why this differs from the due amount"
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
                onClick={() => setModalStep(2)}
              >
                Back
              </Button>
              <Button type="submit" icon={Send}>
                Record & notify
              </Button>
            </div>
          </form>
        )}
      </Modal>

      <Modal
        open={!!settleRow}
        onClose={() => setSettleRow(null)}
        title="سداد المتبقي على دفعة قائمة"
      >
        {settleRow && (
          <form onSubmit={handleSettle} className="flex flex-col gap-3">
            <p className="text-sm text-[color:var(--text-muted)]">
              الدفعة #{settleRow.id} — شهر {settleRow.month}/{settleRow.year} — المسجّل حالياً{" "}
              <b>{money(settleRow.amount)}</b>
            </p>
            <Input
              label="المبلغ المُحصّل الآن"
              type="number"
              min={0.01}
              step="0.01"
              value={settleAmount}
              onChange={(e) => setSettleAmount(e.target.value)}
              required
            />
            <Select
              label="طريقة الدفع"
              value={settleMethodId}
              onChange={(e) => setSettleMethodId(e.target.value)}
            >
              <option value="">الافتراضي (نقد)</option>
              {methods.map((m) => (
                <option key={m.id} value={m.id}>
                  {m.name}
                </option>
              ))}
            </Select>
            <Input
              label="ملاحظة (اختياري)"
              value={settleComment}
              onChange={(e) => setSettleComment(e.target.value)}
            />
            {settleError && <p className="text-sm text-red-500">{settleError}</p>}
            <div className="flex justify-end gap-2 mt-2">
              <Button type="button" variant="ghost" onClick={() => setSettleRow(null)}>
                إلغاء
              </Button>
              <Button type="submit" disabled={settleBusy}>
                تسجيل السداد
              </Button>
            </div>
          </form>
        )}
      </Modal>
    </div>
  );
}
