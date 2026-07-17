import { useEffect, useMemo, useState } from "react";
import { Plus, Trash2, Users, Power, PowerOff, Search } from "lucide-react";
import { groupsApi, lookupsApi, studentsApi } from "../../api/endpoints";
import { apiErrorMessage } from "../../api/client";
import DataTable from "../../components/ui/DataTable";
import Modal from "../../components/ui/Modal";
import PageHeader from "../../components/ui/PageHeader";
import Button from "../../components/ui/Button";
import { Input, Select, Badge } from "../../components/ui/primitives";
import PermissionGate from "../../components/ui/PermissionGate";
import { PERMISSIONS } from "../../lib/permissions";

const currentYear = new Date().getFullYear();
const YEARS = Array.from({ length: 6 }, (_, i) => currentYear - 2 + i);

export default function GroupsPage() {
  const [groups, setGroups] = useState([]);
  const [handlers, setHandlers] = useState([]);
  const [grades, setGrades] = useState([]);
  const [subjects, setSubjects] = useState([]);
  const [loading, setLoading] = useState(true);
  const [modalOpen, setModalOpen] = useState(false);
  const [enrollOpen, setEnrollOpen] = useState(null); // group row
  const [form, setForm] = useState({
    name: "",
    subjectGradeHandlerId: "",
    firstSessionDate: "",
  });

  // Enrollment modal state
  const [enrollableStudents, setEnrollableStudents] = useState([]);
  const [enrollStudentId, setEnrollStudentId] = useState("");
  const [enrollSearch, setEnrollSearch] = useState("");
  const [enrollDropdownOpen, setEnrollDropdownOpen] = useState(false);
  const [enrollDiscount, setEnrollDiscount] = useState("0");
  const [enrollScholarship, setEnrollScholarship] = useState(false);
  const [enrollScholarshipReason, setEnrollScholarshipReason] = useState("");
  const [groupStudents, setGroupStudents] = useState([]);
  const [error, setError] = useState("");

  const [filters, setFilters] = useState({
    status: "active",
    year: "",
    gradeId: "",
    subjectId: "",
  });

  function load() {
    setLoading(true);
    const params = {};
    if (filters.status !== "all") params.isActive = filters.status === "active";
    if (filters.year) params.year = filters.year;
    if (filters.gradeId) params.gradeId = filters.gradeId;
    if (filters.subjectId) params.subjectId = filters.subjectId;

    Promise.all([
      groupsApi.list(params),
      lookupsApi.subjectGradeHandlers(),
      lookupsApi.grades(),
      lookupsApi.subjects(),
    ])
      .then(([g, h, gr, sub]) => {
        setGroups(g);
        setHandlers(h);
        setGrades(gr);
        setSubjects(sub);
      })
      .finally(() => setLoading(false));
  }
  useEffect(load, [
    filters.status,
    filters.year,
    filters.gradeId,
    filters.subjectId,
  ]);

  async function handleSubmit(e) {
    e.preventDefault();
    setError("");
    try {
      await groupsApi.create({
        name: form.name,
        subjectGradeHandlerId: Number(form.subjectGradeHandlerId),
        firstSessionDate: new Date(form.firstSessionDate).toISOString(),
      });
      setModalOpen(false);
      setForm({ name: "", subjectGradeHandlerId: "", firstSessionDate: "" });
      load();
    } catch (err) {
      setError(apiErrorMessage(err));
    }
  }

  async function handleDelete(id) {
    if (!confirm("Delete this group?")) return;
    try {
      await groupsApi.remove(id);
      load();
    } catch (err) {
      alert(apiErrorMessage(err));
    }
  }

  async function handleToggleActive(row) {
    try {
      if (row.isActive) await groupsApi.deactivate(row.id);
      else await groupsApi.activate(row.id);
      load();
    } catch (err) {
      alert(apiErrorMessage(err));
    }
  }

  async function openEnroll(row) {
    setEnrollOpen(row);
    setEnrollStudentId("");
    setEnrollSearch("");
    setEnrollDropdownOpen(false);
    setEnrollDiscount("0");
    setEnrollScholarship(false);
    setEnrollScholarshipReason("");

    // NOTE: adjust this to whichever field actually holds the grade id
    // on your Group DTO (subjectGrade.gradeId vs subjectGrade.grade.id)
    const gradeId =
      row.subjectGrade?.gradeId ?? row.subjectGrade?.grade?.id ?? undefined;

    const [list, gradeStudents] = await Promise.all([
      groupsApi.students(row.id),
      studentsApi.list(gradeId),
    ]);
    setGroupStudents(list);
    setEnrollableStudents(gradeStudents);
  }

  async function handleEnroll() {
    if (!enrollStudentId) return;
    try {
      await groupsApi.enroll(enrollOpen.id, Number(enrollStudentId), {
        discountPct: Number(enrollDiscount) || 0,
        isScholarship: enrollScholarship,
        scholarshipReason: enrollScholarship ? enrollScholarshipReason : null,
      });
      const list = await groupsApi.students(enrollOpen.id);
      setGroupStudents(list);
      setEnrollStudentId("");
      setEnrollSearch("");
      setEnrollDiscount("0");
      setEnrollScholarship(false);
      setEnrollScholarshipReason("");
    } catch (err) {
      alert(apiErrorMessage(err));
    }
  }

  async function handleUnenroll(studentId) {
    try {
      await groupsApi.unenroll(enrollOpen.id, studentId);
      const list = await groupsApi.students(enrollOpen.id);
      setGroupStudents(list);
    } catch (err) {
      alert(apiErrorMessage(err));
    }
  }

  function selectEnrollStudent(s) {
    setEnrollStudentId(String(s.id));
    setEnrollSearch(`${s.fullName} (${s.code})`);
    setEnrollDropdownOpen(false);
  }

  const filteredHandlers = useMemo(() => handlers, [handlers]);

  const enrolledIds = useMemo(
    () => new Set(groupStudents.map((l) => l.studentId)),
    [groupStudents],
  );

  const filteredEnrollStudents = useMemo(() => {
    const q = enrollSearch.trim().toLowerCase();
    return enrollableStudents.filter((s) => {
      if (enrolledIds.has(s.id)) return false; // already enrolled in this group
      if (!q) return true;
      return (
        s.fullName?.toLowerCase().includes(q) ||
        s.phone?.toLowerCase().includes(q)
      );
    });
  }, [enrollableStudents, enrollSearch, enrolledIds]);

  const columns = [
    { key: "name", header: "Group name" },
    {
      key: "subject",
      header: "Subject",
      render: (r) => r.subjectGrade?.subject?.name || "—",
    },
    {
      key: "grade",
      header: "Grade",
      render: (r) => r.subjectGrade?.grade?.name || "—",
    },
    {
      key: "firstSessionDate",
      header: "First session",
      render: (r) =>
        r.firstSessionDate
          ? new Date(r.firstSessionDate).toLocaleDateString()
          : "—",
    },
    {
      key: "isActive",
      header: "Status",
      render: (r) => (
        <Badge tone={r.isActive ? "success" : "muted"}>
          {r.isActive ? "Active" : "Inactive"}
        </Badge>
      ),
    },
  ];

  return (
    <div>
      <PageHeader
        title="Groups"
        subtitle="Class groups grouped by subject and grade."
        actions={
          <PermissionGate permission={PERMISSIONS.ManageGroups}>
            <Button icon={Plus} onClick={() => setModalOpen(true)}>
              Add group
            </Button>
          </PermissionGate>
        }
      />

      <div className="glass-panel p-4 mb-4 grid grid-cols-2 md:grid-cols-4 gap-2">
        <Select
          label="Status"
          value={filters.status}
          onChange={(e) => setFilters({ ...filters, status: e.target.value })}
        >
          <option value="active">Active</option>
          <option value="inactive">Inactive</option>
          <option value="all">All</option>
        </Select>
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
          label="Grade"
          value={filters.gradeId}
          onChange={(e) => setFilters({ ...filters, gradeId: e.target.value })}
        >
          <option value="">Any grade</option>
          {grades.map((g) => (
            <option key={g.id} value={g.id}>
              {g.name}
            </option>
          ))}
        </Select>
        <Select
          label="Subject"
          value={filters.subjectId}
          onChange={(e) =>
            setFilters({ ...filters, subjectId: e.target.value })
          }
        >
          <option value="">Any subject</option>
          {subjects.map((s) => (
            <option key={s.id} value={s.id}>
              {s.name}
            </option>
          ))}
        </Select>
      </div>

      <div className="glass-panel p-2">
        <DataTable
          columns={columns}
          rows={groups}
          loading={loading}
          emptyLabel="No groups match these filters."
          actions={(row) => (
            <div className="flex items-center justify-end gap-1">
              <button
                onClick={() => openEnroll(row)}
                className="p-2 rounded-lg hover:bg-black/5 dark:hover:bg-white/10"
                title="Manage students"
              >
                <Users size={15} />
              </button>
              <PermissionGate permission={PERMISSIONS.ManageGroups}>
                <button
                  onClick={() => handleToggleActive(row)}
                  className="p-2 rounded-lg hover:bg-black/5 dark:hover:bg-white/10"
                  title={row.isActive ? "Deactivate group" : "Activate group"}
                >
                  {row.isActive ? <PowerOff size={15} /> : <Power size={15} />}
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
        title="Add group"
      >
        <form onSubmit={handleSubmit} className="flex flex-col gap-3">
          <Input
            label="Group name"
            value={form.name}
            onChange={(e) => setForm({ ...form, name: e.target.value })}
            required
          />
          <Select
            label="Subject / Grade"
            value={form.subjectGradeHandlerId}
            onChange={(e) =>
              setForm({ ...form, subjectGradeHandlerId: e.target.value })
            }
            required
          >
            <option value="" disabled>
              Select subject & grade
            </option>
            {filteredHandlers.map((h) => (
              <option key={h.id} value={h.id}>
                {h.subject?.name} — {h.grade?.name} ({h.sessionFees})
              </option>
            ))}
          </Select>
          <Input
            label="First session date"
            type="date"
            value={form.firstSessionDate}
            onChange={(e) =>
              setForm({ ...form, firstSessionDate: e.target.value })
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
            <Button type="submit">Add group</Button>
          </div>
        </form>
      </Modal>

      <Modal
        open={!!enrollOpen}
        onClose={() => setEnrollOpen(null)}
        title={`Students in "${enrollOpen?.name}"`}
      >
        <div className="flex flex-col gap-3">
          <div className="relative">
            <div className="relative">
              <Search
                size={14}
                className="absolute left-3 top-1/2 -translate-y-1/2 text-[color:var(--text-muted)]"
              />
              <Input
                className="pl-8"
                placeholder="Search by name or phone..."
                value={enrollSearch}
                onChange={(e) => {
                  setEnrollSearch(e.target.value);
                  setEnrollStudentId("");
                  setEnrollDropdownOpen(true);
                }}
                onFocus={() => setEnrollDropdownOpen(true)}
                onBlur={() =>
                  setTimeout(() => setEnrollDropdownOpen(false), 150)
                }
              />
            </div>
            {enrollDropdownOpen && (
              <div className="absolute z-10 mt-1 w-full max-h-48 overflow-y-auto glass-panel rounded-xl shadow-lg">
                {filteredEnrollStudents.length === 0 ? (
                  <p className="text-sm text-[color:var(--text-muted)] px-3 py-2">
                    No matching students in this grade.
                  </p>
                ) : (
                  filteredEnrollStudents.map((s) => (
                    <button
                      type="button"
                      key={s.id}
                      onMouseDown={(e) => e.preventDefault()}
                      onClick={() => selectEnrollStudent(s)}
                      className="w-full text-left px-3 py-2 text-sm hover:bg-black/5 dark:hover:bg-white/10"
                    >
                      {s.fullName} — {s.phone} ({s.code})
                    </button>
                  ))
                )}
              </div>
            )}
          </div>

          <div className="grid grid-cols-2 gap-2 items-end">
            <Input
              label="Discount %"
              type="number"
              min={0}
              max={100}
              step="1"
              value={enrollDiscount}
              onChange={(e) => setEnrollDiscount(e.target.value)}
              disabled={enrollScholarship}
            />
            <label className="flex items-center gap-2 text-sm pb-2">
              <input
                type="checkbox"
                checked={enrollScholarship}
                onChange={(e) => setEnrollScholarship(e.target.checked)}
              />
              Scholarship (fully waived)
            </label>
          </div>
          {enrollScholarship && (
            <Input
              label="Scholarship reason (optional)"
              value={enrollScholarshipReason}
              onChange={(e) => setEnrollScholarshipReason(e.target.value)}
            />
          )}
          <Button onClick={handleEnroll} disabled={!enrollStudentId}>
            Enroll
          </Button>

          <div className="flex flex-col gap-1.5 max-h-64 overflow-y-auto mt-2">
            {groupStudents.length === 0 && (
              <p className="text-sm text-[color:var(--text-muted)]">
                No students enrolled yet.
              </p>
            )}
            {groupStudents.map((link) => (
              <div
                key={link.studentId}
                className="flex items-center justify-between glass rounded-xl px-3 py-2"
              >
                <div className="flex flex-col">
                  <Badge tone="accent">
                    {link.student?.fullName || `Student #${link.studentId}`}
                  </Badge>
                  {(link.isScholarship || link.discountPct > 0) && (
                    <span className="text-xs text-[color:var(--text-muted)] mt-1">
                      {link.isScholarship
                        ? "Scholarship (fully waived)"
                        : `${link.discountPct}% discount`}
                    </span>
                  )}
                </div>
                <button
                  onClick={() => handleUnenroll(link.studentId)}
                  className="p-1.5 rounded-lg hover:bg-red-500/10 text-red-500"
                >
                  <Trash2 size={14} />
                </button>
              </div>
            ))}
          </div>
        </div>
      </Modal>
    </div>
  );
}
